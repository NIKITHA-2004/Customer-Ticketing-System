import axios from "axios";

const backendUrl = "https://localhost:7194/api/Ticket";

// ✅ Helper to include JWT token
const getAuthHeaders = () => {
  const token = localStorage.getItem("token");
  if (!token) throw new Error("User not authenticated");
  return {
    headers: {
      Authorization: `Bearer ${token}`,
    },
  };
};

// 🧾 Create a new ticket (Customer)
export const createTicket = async (ticketData) => {
  try {
    const response = await axios.post(backendUrl, ticketData, getAuthHeaders());
    return response.data;
  } catch (error) {
    throw error.response?.data || error;
  }
};

// 🧾 Get all tickets (Admin, Agent)
export const getAllTickets = async () => {
  try {
    const response = await axios.get(backendUrl, getAuthHeaders());
    return response.data;
  } catch (error) {
    throw error.response?.data || error;
  }
};

// 🧾 Get tickets created by the logged-in Customer
export const getTicketsByUserId = async () => {
  try {
    const response = await axios.get(`${backendUrl}/user`, getAuthHeaders());
    return response.data;
  } catch (error) {
    throw error.response?.data || error;
  }
};




// 🧾 Get a ticket by ID (Admin, Agent, Customer)
export const getTicketById = async (ticketId) => {
  try {
    const response = await axios.get(`${backendUrl}/${ticketId}`, getAuthHeaders());
    return response.data;
  } catch (error) {
    throw error.response?.data || error;
  }
};

// 🧾 Assign ticket (Admin)
export const assignTicket = async (ticketId, userId) => {
  try {
    const response = await axios.put(`${backendUrl}/${ticketId}/assign/${userId}`, {}, getAuthHeaders());
    return response.data;
  } catch (error) {
    throw error.response?.data || error;
  }
};

// 🧾 Update ticket status (Agent, Admin)
export const updateTicketStatus = async (ticketId, status) => {
  try {
    const payload = { status };
    const response = await axios.put(`${backendUrl}/${ticketId}/status`, payload, getAuthHeaders());
    return response.data;
  } catch (error) {
    throw error.response?.data || error;
  }
};

// 🧾 Close ticket (Customer)
export const closeTicket = async (ticketId) => {
  try {
    const response = await axios.put(`${backendUrl}/${ticketId}/close`, {}, getAuthHeaders());
    return response.data;
  } catch (error) {
    throw error.response?.data || error;
  }
};

// 🧾 Delete ticket (Admin)
export const deleteTicket = async (ticketId) => {
  try {
    const response = await axios.delete(`${backendUrl}/${ticketId}`, getAuthHeaders());
    return response.data;
  } catch (error) {
    throw error.response?.data || error;
  }
};
