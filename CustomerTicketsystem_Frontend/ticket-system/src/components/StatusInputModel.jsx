import React, { useState } from "react";
import "../components/AlertModel.css"; // reuse same styling

export default function StatusInputModal({ onClose, onSubmit }) {
  const [status, setStatus] = useState("");

  return (
    <div className="alert-overlay">
      <div className="alert-box info">
        <h3 style={{ marginBottom: "10px" }}>Update Ticket Status</h3>
        <input
          type="text"
          placeholder="Enter status (In Progress / Resolved)"
          value={status}
          onChange={(e) => setStatus(e.target.value)}
          className="status-input-box"
        />
        <div className="alert-actions">
          <button
            className="alert-btn confirm"
            onClick={() => {
              if (status.trim() === "") return;
              onSubmit(status);
              onClose();
            }}
          >
            Update
          </button>
          <button className="alert-btn cancel" onClick={onClose}>
            Cancel
          </button>
        </div>
      </div>
    </div>
  );
}
