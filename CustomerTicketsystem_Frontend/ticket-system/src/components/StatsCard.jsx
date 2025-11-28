import React from "react";


export default function StatsCard({ color, count, label }) {
  const backgroundColors = {
    blue: "#3B82F6",   // Total
    green: "#22C55E",  // New
    yellow: "#EAB308", // In Progress
    purple: "#8B5CF6", // Resolved
    red: "#EF4444",    // Closed
  };

  const cardStyle = {
    backgroundColor: backgroundColors[color] || "#CBD5E1",
    color: "white",
    padding: "1rem",
    borderRadius: "10px",
    boxShadow: "0 2px 5px rgba(0,0,0,0.15)",
    flex: "1",
    textAlign: "center",
    minWidth: "180px",
    transition: "transform 0.2s ease",
  };

  const handleMouseEnter = (e) => {
    e.currentTarget.style.transform = "scale(1.05)";
  };

  const handleMouseLeave = (e) => {
    e.currentTarget.style.transform = "scale(1)";
  };

  return (
    <div
      style={cardStyle}
      onMouseEnter={handleMouseEnter}
      onMouseLeave={handleMouseLeave}
    >
      <h2 style={{ fontSize: "1.8rem", marginBottom: "0.3rem" }}>{count}</h2>
      <p style={{ fontSize: "1rem", fontWeight: 500 }}>{label}</p>
    </div>
  );
}
