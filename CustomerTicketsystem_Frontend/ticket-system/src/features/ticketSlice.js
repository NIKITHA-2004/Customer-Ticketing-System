import { createAsyncThunk, createSlice } from "@reduxjs/toolkit";
import {
  createTicket,
  getAllTickets,
  getTicketById,
  getTicketsByUserId,
  assignTicket,
  updateTicketStatus,
  closeTicket,
  deleteTicket,
} from "../Services/ticketService";

// 🎯 Create a ticket (Customer)
export const createTicketThunk = createAsyncThunk(
  "tickets/createTicket",
  async (ticketData) => {
    return await createTicket(ticketData);
  }
);

// 🎯 Fetch all tickets (Admin, Agent)
export const fetchAllTickets = createAsyncThunk("tickets/fetchAll", async () => {
  return await getAllTickets();
});

// 🎯 Fetch tickets raised by the logged-in customer
export const fetchTicketsByUser = createAsyncThunk(
  "tickets/fetchByUser",
  async () => {
    return await getTicketsByUserId();
  }
);

// 🎯 Get single ticket by ID
export const fetchTicketById = createAsyncThunk("tickets/fetchById", async (ticketId) => {
  return await getTicketById(ticketId);
});

// 🎯 Assign ticket to agent (Admin)
export const assignTicketThunk = createAsyncThunk(
  "tickets/assign",
  async ({ ticketId, userId }) => {
    return await assignTicket(ticketId, userId);
  }
);

// 🎯 Update ticket status (Agent/Admin)
export const updateStatusThunk = createAsyncThunk(
  "tickets/updateStatus",
  async ({ ticketId, status }) => {
    return await updateTicketStatus(ticketId, status);
  }
);

// 🎯 Close ticket (Customer)
export const closeTicketThunk = createAsyncThunk("tickets/close", async (ticketId) => {
  return await closeTicket(ticketId);
});

// 🎯 Delete ticket (Admin)
export const deleteTicketThunk = createAsyncThunk("tickets/delete", async (ticketId) => {
  await deleteTicket(ticketId);
  return ticketId;
});

const ticketSlice = createSlice({
  name: "tickets",
  initialState: {
    list: [],
    selectedTicket: null,
    loading: false,
    error: null,
  },
  reducers: {},
  extraReducers: (builder) => {
    builder
      // Create Ticket
      .addCase(createTicketThunk.pending, (state) => {
        state.loading = true;
      })
      .addCase(createTicketThunk.fulfilled, (state) => {
        state.loading = false;
      })
      .addCase(createTicketThunk.rejected, (state, action) => {
        state.loading = false;
        state.error = action.error.message;
      })

      // Fetch All
      .addCase(fetchAllTickets.pending, (state) => {
        state.loading = true;
      })
      .addCase(fetchAllTickets.fulfilled, (state, action) => {
        state.loading = false;
        state.list = action.payload;
      })
      .addCase(fetchAllTickets.rejected, (state, action) => {
        state.loading = false;
        state.error = action.error.message;
      })

      // Fetch by User
      .addCase(fetchTicketsByUser.pending, (state) => {
        state.loading = true;
      })
      .addCase(fetchTicketsByUser.fulfilled, (state, action) => {
        state.loading = false;
        state.list = action.payload;
      })
      .addCase(fetchTicketsByUser.rejected, (state, action) => {
        state.loading = false;
        state.error = action.error.message;
      })

      // Fetch by ID
      .addCase(fetchTicketById.fulfilled, (state, action) => {
        state.selectedTicket = action.payload;
      })

      // Assign Ticket
      .addCase(assignTicketThunk.fulfilled, (state, action) => {
        const updated = action.payload;
        const index = state.list.findIndex((t) => t.ticketId === updated.ticketId);
        if (index !== -1) state.list[index] = updated;
      })

      // Update Status
      .addCase(updateStatusThunk.fulfilled, (state, action) => {
        const updated = action.payload;
        const index = state.list.findIndex((t) => t.ticketId === updated.ticketId);
        if (index !== -1) state.list[index] = updated;
      })

      // Close Ticket
      .addCase(closeTicketThunk.fulfilled, (state, action) => {
        const ticketId = action.meta.arg;
        const ticket = state.list.find((t) => t.ticketId === ticketId);
        if (ticket) ticket.status = "Closed";
      })

      // Delete Ticket
      .addCase(deleteTicketThunk.fulfilled, (state, action) => {
        state.list = state.list.filter((t) => t.ticketId !== action.payload);
      });
  },
});

export default ticketSlice.reducer;
