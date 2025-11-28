import React, { useEffect, useState } from "react";
import { useDispatch, useSelector } from "react-redux";
import {
  fetchCommentsThunk,
  addCommentThunk,
  updateCommentThunk,
  deleteCommentThunk,
} from "../features/commentSlice";
import "./CommentSection.css";

export default function CommentSection({ ticketId, onClose }) {
  const dispatch = useDispatch();
  const { list: comments, loading } = useSelector((state) => state.comments);
  const token = localStorage.getItem("token");

  const [newComment, setNewComment] = useState("");
  const [editingId, setEditingId] = useState(null);
  const [editedText, setEditedText] = useState("");

  // ✅ Fetch only when ticketId changes
  useEffect(() => {
    if (ticketId) {
      dispatch(fetchCommentsThunk({ ticketId, token }));
    }
  }, [dispatch, ticketId, token]);

  // ✅ Filter comments specific to this ticket
  const ticketComments = comments?.filter((c) => c.ticketId === ticketId) || [];

  const refreshComments = () => dispatch(fetchCommentsThunk({ ticketId, token }));

  const handleAddComment = async () => {
    if (!newComment.trim()) return alert("Please enter a comment.");
    await dispatch(addCommentThunk({ commentData: { ticketId, message: newComment }, token }));
    setNewComment("");
    refreshComments();
  };

  const handleEditClick = (comment) => {
    setEditingId(comment.commentId);
    setEditedText(comment.message);
  };

  const handleUpdateComment = async (commentId) => {
    if (!editedText.trim()) return alert("Comment cannot be empty.");
    await dispatch(updateCommentThunk({ commentId, updateData: { message: editedText }, token }));
    setEditingId(null);
    refreshComments();
  };

  const handleDelete = async (commentId) => {
    if (!window.confirm("Delete this comment?")) return;
    await dispatch(deleteCommentThunk({ commentId, token }));
    refreshComments();
  };

  return (
    <div className="comment-modal-overlay">
      <div className="comment-modal">
        <div className="comment-modal-header">
          <h2>💬 Comments for Ticket #{ticketId}</h2>
          <button className="close-btn" onClick={onClose}>✖</button>
        </div>

        {loading ? (
          <p className="loading-text">Loading comments...</p>
        ) : ticketComments && ticketComments.length > 0 ? (
          <table className="comment-table">
            <thead>
              <tr>
                <th>User ID</th>
                <th>Role</th>
                <th>Message</th>
                <th>Created At</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              {ticketComments.map((c) => (
                <tr key={c.commentId}>
                  <td>{c.userId}</td>
                  <td>{c.addedBy || "User"}</td>
                  <td>
                    {editingId === c.commentId ? (
                      <textarea
                        className="edit-textarea"
                        value={editedText}
                        onChange={(e) => setEditedText(e.target.value)}
                      />
                    ) : (
                      c.message
                    )}
                  </td>
                  <td>{new Date(c.createdDate).toLocaleString()}</td>
                  <td>
                    {editingId === c.commentId ? (
                      <>
                        <button
                          className="btn btn-save"
                          onClick={() => handleUpdateComment(c.commentId)}
                        >
                          💾 Save
                        </button>
                        <button
                          className="btn btn-cancel"
                          onClick={() => setEditingId(null)}
                        >
                          ❌ Cancel
                        </button>
                      </>
                    ) : (
                      <>
                        <button
                          className="btn btn-edit"
                          onClick={() => handleEditClick(c)}
                        >
                          ✏️ Edit
                        </button>
                        <button
                          className="btn btn-delete"
                          onClick={() => handleDelete(c.commentId)}
                        >
                          🗑 Delete
                        </button>
                      </>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        ) : (
          <p className="no-comments">No comments found for this ticket.</p>
        )}

        <div className="add-comment-box">
          <textarea
            placeholder="Write your comment..."
            value={newComment}
            onChange={(e) => setNewComment(e.target.value)}
          />
          <button onClick={handleAddComment} className="btn btn-add-comment">
            ➕ Add Comment
          </button>
        </div>
      </div>
    </div>
  );
}
