import axios from "axios";

const API_URL = "https://localhost:7194/api/Comment"; // change if your API port differs

// Add Comment
export const addComment = async (commentData, token) => {
  const res = await axios.post(API_URL, commentData, {
    headers: {
      Authorization: `Bearer ${token}`,
      "Content-Type": "application/json",
    },
  });
  return res.data;
};

// Get all comments for a ticket
export const getComments = async (ticketId, token) => {
  const res = await axios.get(`${API_URL}/${ticketId}`, {
    headers: {
      Authorization: `Bearer ${token}`,
    },
  });
  return res.data;
};

// Update Comment
export const updateComment = async (commentId, updateData, token) => {
  const res = await axios.put(`${API_URL}/${commentId}`, updateData, {
    headers: {
      Authorization: `Bearer ${token}`,
      "Content-Type": "application/json",
    },
  });
  return res.data;
};

// Delete Comment
export const deleteComment = async (commentId, token) => {
  const res = await axios.delete(`${API_URL}/${commentId}`, {
    headers: {
      Authorization: `Bearer ${token}`,
    },
  });
  return res.data;
};

const commentService = {
  addComment,
  getComments,
  updateComment,
  deleteComment,
};

export default commentService;
