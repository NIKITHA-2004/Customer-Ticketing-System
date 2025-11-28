import React, { useEffect, useState } from "react";
import { useDispatch, useSelector } from "react-redux";
import {
  fetchTicketsByUser,
  closeTicketThunk,
  deleteTicketThunk,
} from "../../features/ticketSlice";
import "../Dashboard/TicketTable.css";
import StatsCard from "../StatsCard";
import AlertModal from "../AlertModel";
import CommentSection from "../CommentSection";
import { createTicket } from "../../Services/ticketService";

export default function CustomerDashboard() {
  const dispatch = useDispatch();
  const { list: tickets, loading, error } = useSelector((state) => state.tickets);
  const [activeTicket, setActiveTicket] = useState(null);
  const [showNewTicketModal, setShowNewTicketModal] = useState(false);
  const username = localStorage.getItem("username") || "Customer";
  const [newTicket, setNewTicket] = useState({
    title: "",
    description: "",
    priority: "Low",
  });

  const [alertData, setAlertData] = useState({
    message: "",
    type: "info",
    showConfirm: false,
    onConfirm: null,
  });

  const [stats, setStats] = useState({
    total: 0,
    new: 0,
    progress: 0,
    resolved: 0,
    closed: 0,
  });

  useEffect(() => {
    dispatch(fetchTicketsByUser())
      .unwrap()
      .then((data) => console.log("✅ Tickets fetched:", data))
      .catch((err) => console.error("❌ Error fetching tickets:", err));
  }, [dispatch]);

  useEffect(() => {
    if (tickets?.length) {
      const total = tickets.length;
      const newCount = tickets.filter((t) => t.status?.toLowerCase() === "new").length;
      const inProgress = tickets.filter((t) => t.status?.toLowerCase() === "in progress").length;
      const resolved = tickets.filter((t) => t.status?.toLowerCase() === "resolved").length;
      const closed = tickets.filter((t) => t.status?.toLowerCase() === "closed").length;
      setStats({ total, new: newCount, progress: inProgress, resolved, closed });
    } else {
      setStats({ total: 0, new: 0, progress: 0, resolved: 0, closed: 0 });
    }
  }, [tickets]);

  const showAlert = (message, type = "info", autoClose = true) => {
    setAlertData({ message, type, showConfirm: false });
    if (autoClose) setTimeout(() => setAlertData({ message: "", type: "info" }), 2500);
  };

  const showConfirm = (message, onConfirm) => {
    setAlertData({ message, type: "info", showConfirm: true, onConfirm });
  };

  const handleClose = (ticketId) => {
    showConfirm("Close this ticket?", async () => {
      try {
        await dispatch(closeTicketThunk(ticketId)).unwrap();
        showAlert("Ticket closed successfully", "success");
        dispatch(fetchTicketsByUser());
      } catch {
        showAlert("Failed to close ticket.", "error");
      }
    });
  };

  const handleDelete = (ticketId) => {
    showConfirm("Delete this ticket?", async () => {
      try {
        await dispatch(deleteTicketThunk(ticketId)).unwrap();
        showAlert("Ticket deleted successfully", "success");
        dispatch(fetchTicketsByUser());
      } catch {
        showAlert("Failed to delete ticket.", "error");
      }
    });
  };

  const handleNewTicketSubmit = async (e) => {
    e.preventDefault();
    try {
      await createTicket(newTicket);
      showAlert("✅ New ticket created successfully!", "success");
      setShowNewTicketModal(false);
      setNewTicket({ title: "", description: "", priority: "Low" });
      dispatch(fetchTicketsByUser());
    } catch (error) {
      showAlert("❌ Failed to create ticket.", "error");
    }
  };

  const getStatusClass = (status) => {
    switch (status?.toLowerCase()) {
      case "new":
        return "status-new";
      case "assigned":
        return "status-assigned";
      case "in progress":
        return "status-progress";
      case "resolved":
        return "status-resolved";
      case "closed":
        return "status-closed";
      default:
        return "";
    }
  };

  if (loading) return <p>Loading your tickets...</p>;
  if (error) return <p className="error">{error}</p>;

  return (
    <div className="tickets-container">
      <div
        style={{
          display: "flex",
          justifyContent: "space-between",
          alignItems: "center",
        }}
      >
        <h1 style={{ textTransform: "capitalize" }}>
        Welcome {username}!
        </h1>
        <button
          className="btn btn-new"
          style={{
            padding: "10px 20px",
            backgroundColor: "#007bff",
            color: "white",
            border: "none",
            borderRadius: "6px",
            cursor: "pointer",
          }}
          onClick={() => setShowNewTicketModal(true)}
        >
          ➕ New Ticket
        </button>
      </div>

      {/* Stats cards */}
      <div
        className="stats-grid"
        style={{
          display: "flex",
          gap: "1rem",
          margin: "20px 0",
          flexWrap: "wrap",
        }}
      >
        <StatsCard color="blue" count={stats.total} label="Total Tickets" />
        <StatsCard color="green" count={stats.new} label="New Tickets" />
        <StatsCard color="yellow" count={stats.progress} label="In Progress" />
        <StatsCard color="purple" count={stats.resolved} label="Resolved" />
        <StatsCard color="red" count={stats.closed} label="Closed" />
      </div>

      <h2 className="title">My Tickets</h2>

      {!tickets?.length ? (
        <p style={{ textAlign: "center", color: "#666" }}>No tickets found.</p>
      ) : (
        <table className="tickets-table">
          <thead>
            <tr>
              <th>Ticket ID</th>
              <th>Title</th>
              <th>Description</th>
              <th>Priority</th>
              <th>Status</th>
              <th>Assigned To</th>
              <th>Created Date</th>
              <th>Actions</th>
              <th>Comments</th>
            </tr>
          </thead>
          <tbody>
            {tickets.map((ticket) => (
              <tr key={ticket.ticketId}>
                <td>{ticket.ticketId}</td>
                <td>{ticket.title}</td>
                <td>{ticket.description}</td>
                <td>{ticket.priority}</td>
                <td className={getStatusClass(ticket.status)}>{ticket.status}</td>
                <td>{ticket.assignedTo || "—"}</td>
                <td>{new Date(ticket.createdDate).toLocaleString()}</td>
                <td>
                  <div className="action-buttons">
                    {ticket.status !== "Closed" && (
                      <button
                        onClick={() => handleClose(ticket.ticketId)}
                        className="close"
                      >
                        ✅ Close
                      </button>
                    )}
                    <button
                      onClick={() => handleDelete(ticket.ticketId)}
                      className="btn btn-danger"
                    >
                      🗑 Delete
                    </button>
                  </div>
                </td>
                <td>
                  <button
                    className="btn btn-view-comments"
                    onClick={() => setActiveTicket(ticket.ticketId)}
                  >
                    💬 View Comments
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}

      {/* 🧾 Modal for new ticket */}
      {showNewTicketModal && (
        <div className="modal-overlay">
          <div className="modal-content">
            <button
              className="modal-close"
              onClick={() => setShowNewTicketModal(false)}
            >
              ✖
            </button>
            <h3>Create New Ticket</h3>
            <form onSubmit={handleNewTicketSubmit}>
              <label>Title:</label>
              <input
                type="text"
                value={newTicket.title}
                onChange={(e) => setNewTicket({ ...newTicket, title: e.target.value })}
                required
              />
              <label>Description:</label>
              <textarea
                value={newTicket.description}
                onChange={(e) =>
                  setNewTicket({ ...newTicket, description: e.target.value })
                }
                required
              />
              <label>Priority:</label>
              <select
                value={newTicket.priority}
                onChange={(e) =>
                  setNewTicket({ ...newTicket, priority: e.target.value })
                }
              >
                <option value="Low">Low</option>
                <option value="Medium">Medium</option>
                <option value="High">High</option>
              </select>
              <div style={{ marginTop: "15px", display: "flex", gap: "10px" }}>
                <button type="submit" className="btn btn-success">
                  Submit
                </button>
                <button
                  type="button"
                  className="btn btn-cancel"
                  onClick={() => setShowNewTicketModal(false)}
                >
                  Cancel
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      <AlertModal
        type={alertData.type}
        message={alertData.message}
        showConfirm={alertData.showConfirm}
        onClose={() => setAlertData({ message: "", type: "info", showConfirm: false })}
        onConfirm={() => {
          if (alertData.onConfirm) alertData.onConfirm();
          setAlertData({ message: "", type: "info", showConfirm: false });
        }}
      />

      {activeTicket && (
        <CommentSection ticketId={activeTicket} onClose={() => setActiveTicket(null)} />
      )}
    </div>
  );
}
