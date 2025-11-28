import React from "react";
import "../components/AlertModel.css";

export default function AlertModal({ type = "info", message, onClose, showConfirm, onConfirm }) {
  if (!message) return null;

  return (
    <div className="alert-overlay">
      <div className={`alert-box ${type}`}>
        <p className="alert-message">{message}</p>
        <div className="alert-actions">
          {showConfirm ? (
            <>
              <button className="alert-btn confirm" onClick={onConfirm}>
                Yes
              </button>
              <button className="alert-btn cancel" onClick={onClose}>
                No
              </button>
            </>
          ) : (
            <button className="alert-btn ok" onClick={onClose}>
              OK
            </button>
          )}
        </div>
      </div>
    </div>
  );
}
