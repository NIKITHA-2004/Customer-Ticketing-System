import React, { useEffect, useState } from "react";
import { useDispatch, useSelector } from "react-redux";
import {
  fetchAllTickets,
  assignTicketThunk,
  updateStatusThunk,
  closeTicketThunk,
  deleteTicketThunk,
} from "../../features/ticketSlice";
import "../Dashboard/TicketTable.css";
import StatsCard from "../StatsCard";
import AlertModal from "../AlertModel";
import StatusInputModal from "../StatusInputModel";
import CommentSection from "../CommentSection";

export default function AdminDashboard() {
  const dispatch = useDispatch();
  const { list: tickets, loading, error } = useSelector((state) => state.tickets);
  const [assignInputs, setAssignInputs] = useState({});
  const [activeTicket, setActiveTicket] = useState(null);
  const [alertData, setAlertData] = useState({ message: "", type: "info", showConfirm: false, onConfirm: null });
  const [showStatusModal, setShowStatusModal] = useState(false); 
  const [selectedTicketId, setSelectedTicketId] = useState(null); 
  const username = localStorage.getItem("username") || "Admin";

  const [stats, setStats] = useState({
    total: 0,
    new: 0,
    progress: 0,
    resolved: 0,
    closed: 0,
  });

  useEffect(() => {
    dispatch(fetchAllTickets());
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

  const handleInputChange = (ticketId, value) => {
    setAssignInputs((prev) => ({ ...prev, [ticketId]: value }));
  };

  const refreshTickets = () => dispatch(fetchAllTickets());

  const showAlert = (message, type = "info", autoClose = true) => {
    setAlertData({ message, type, showConfirm: false });
    if (autoClose) setTimeout(() => setAlertData({ message: "", type: "info" }), 2500);
  };

  const showConfirm = (message, onConfirm) => {
    setAlertData({ message, type: "info", showConfirm: true, onConfirm });
  };

  const closeAlert = () => setAlertData({ message: "", type: "info", showConfirm: false });

  const handleAssign = async (ticketId) => {
    const userId = assignInputs[ticketId];
    if (!userId) return showAlert("Please enter an Agent User ID to assign this ticket.", "error");
    try {
      await dispatch(assignTicketThunk({ ticketId, userId })).unwrap();
      showAlert(`Ticket assigned successfully to Agent ID ${userId}`, "success");
      setAssignInputs((prev) => ({ ...prev, [ticketId]: "" }));
      refreshTickets();
    } catch {
      showAlert("Failed to assign ticket.", "error");
    }
  };


  const handleStatusUpdate = (ticketId) => {
    setSelectedTicketId(ticketId);
    setShowStatusModal(true);
  };

  const submitStatusUpdate = async (newStatus) => {
    try {
      await dispatch(updateStatusThunk({ ticketId: selectedTicketId, status: newStatus })).unwrap();
      showAlert(`Ticket status updated to ${newStatus}`, "success");
      refreshTickets();
    } catch {
      showAlert("Failed to update ticket status.", "error");
    }
  };

  const handleClose = (ticketId) => {
    showConfirm("Close this ticket?", async () => {
      try {
        await dispatch(closeTicketThunk(ticketId)).unwrap();
        showAlert("Ticket closed successfully", "success");
        refreshTickets();
      } catch {
        showAlert("Failed to close ticket.", "error");
      }
    });
  };

  const handleDelete = (ticketId) => {
    showConfirm("Are you sure you want to delete this ticket?", async () => {
      try {
        await dispatch(deleteTicketThunk(ticketId)).unwrap();
        showAlert("Ticket deleted successfully", "success");
        refreshTickets();
      } catch {
        showAlert("Failed to delete ticket.", "error");
      }
    });
  };

  if (loading) return <p>Loading tickets...</p>;
  if (error) return <p className="error">{error}</p>;
  if (!tickets?.length) return <p>No tickets found.</p>;

  const getStatusClass = (status) => {
    switch (status.toLowerCase()) {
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

  return (
    <div className="tickets-container">
      <h1 style={{ textTransform: "capitalize" }}>
        Welcome {username} agent!
      </h1>
      <div className="stats-grid" style={{ display: "flex", gap: "1rem", margin: "20px 0", flexWrap: "wrap" }}>
        <StatsCard color="blue" count={stats.total} label="Total Tickets" />
        <StatsCard color="green" count={stats.new} label="New Tickets" />
        <StatsCard color="yellow" count={stats.progress} label="In Progress" />
        <StatsCard color="purple" count={stats.resolved} label="Resolved Tickets" />
        <StatsCard color="red" count={stats.closed} label="Closed Tickets" />
      </div>

      <h2 className="title">🎫 All Tickets</h2>

      <table className="tickets-table">
        <thead>
          <tr>
            <th>Ticket ID</th>
            <th>Title</th>
            <th>Description</th>
            <th>Priority</th>
            <th>Status</th>
            <th>Created By</th>
            <th>Assigned To</th>
            <th>Created Date</th>
            <th>Assign Agent</th>
            <th>Actions</th>
            <th>View comments</th>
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
              <td>{ticket.createdBy}</td>
              <td>{ticket.assignedTo || "—"}</td>
              <td>{new Date(ticket.createdDate).toLocaleString()}</td>
              <td>
                <input
                  type="number"
                  placeholder="Agent ID"
                  value={assignInputs[ticket.ticketId] || ""}
                  onChange={(e) => handleInputChange(ticket.ticketId, e.target.value)}
                  className="assign-input"
                />
                <button onClick={() => handleAssign(ticket.ticketId)} className="btn btn-assign">
                  Assign
                </button>
              </td>
              <td>
                <div className="action-buttons">
                  <button onClick={() => handleStatusUpdate(ticket.ticketId)} className="btn btn-update">
                    🔄 Update
                  </button>
                  <button onClick={() => handleClose(ticket.ticketId)} className="close">
                    ✅ Close
                  </button>
                  <button onClick={() => handleDelete(ticket.ticketId)} className="btn btn-danger">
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

      {/* ✅ Modals */}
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

      {showStatusModal && (
        <StatusInputModal
          onClose={() => setShowStatusModal(false)}
          onSubmit={(newStatus) => submitStatusUpdate(newStatus)}
        />
      )}

      {activeTicket && (
        <CommentSection
            ticketId={activeTicket}
            onClose={() => setActiveTicket(null)}
        />
        )}
    </div>
  );
}
