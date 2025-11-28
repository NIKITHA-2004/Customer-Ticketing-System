// src/store.js
import { configureStore } from "@reduxjs/toolkit";
import authReducer from "./features/auth/authSlice";
import ticketReducer from "./features/ticketSlice";
import commentReducer from "./features/commentSlice"

export const store = configureStore({
  reducer: {
    auth: authReducer,
    tickets: ticketReducer,
    comments: commentReducer,
  },
});

export default store;
