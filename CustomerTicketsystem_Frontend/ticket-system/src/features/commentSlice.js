import { createSlice, createAsyncThunk } from "@reduxjs/toolkit";
import commentService from "../Services/commentService";

// 🔹 Add new comment
export const addCommentThunk = createAsyncThunk(
  "comments/addComment",
  async ({ commentData, token }, thunkAPI) => {
    try {
      return await commentService.addComment(commentData, token);
    } catch (error) {
      return thunkAPI.rejectWithValue(
        error.response?.data?.message || "Failed to add comment"
      );
    }
  }
);

// 🔹 Get comments for a ticket
export const fetchCommentsThunk = createAsyncThunk(
  "comments/fetchComments",
  async ({ ticketId, token }, thunkAPI) => {
    try {
      return await commentService.getComments(ticketId, token);
    } catch (error) {
      return thunkAPI.rejectWithValue(
        error.response?.data?.message || "Failed to fetch comments"
      );
    }
  }
);

// 🔹 Update a comment
export const updateCommentThunk = createAsyncThunk(
  "comments/updateComment",
  async ({ commentId, updateData, token }, thunkAPI) => {
    try {
      return await commentService.updateComment(commentId, updateData, token);
    } catch (error) {
      return thunkAPI.rejectWithValue(
        error.response?.data?.message || "Failed to update comment"
      );
    }
  }
);

// 🔹 Delete a comment
export const deleteCommentThunk = createAsyncThunk(
  "comments/deleteComment",
  async ({ commentId, token }, thunkAPI) => {
    try {
      return await commentService.deleteComment(commentId, token);
    } catch (error) {
      return thunkAPI.rejectWithValue(
        error.response?.data?.message || "Failed to delete comment"
      );
    }
  }
);

const commentSlice = createSlice({
  name: "comments",
  initialState: {
    list: [],
    loading: false,
    error: null,
  },
  reducers: {
    clearComments: (state) => {
      state.list = [];
    },
  },
  extraReducers: (builder) => {
    builder
      // Fetch comments
      .addCase(fetchCommentsThunk.pending, (state) => {
        state.loading = true;
      })
      .addCase(fetchCommentsThunk.fulfilled, (state, action) => {
        state.loading = false;
        state.list = action.payload;
      })
      .addCase(fetchCommentsThunk.rejected, (state, action) => {
        state.loading = false;
        state.error = action.payload;
      })

      // Add comment
      .addCase(addCommentThunk.fulfilled, (state, action) => {
        state.list.push(action.payload);
      })
      .addCase(addCommentThunk.rejected, (state, action) => {
        state.error = action.payload;
      })

      // Update comment
      .addCase(updateCommentThunk.fulfilled, (state, action) => {
        const index = state.list.findIndex(
          (c) => c.commentId === action.meta.arg.commentId
        );
        if (index !== -1) {
          state.list[index] = { ...state.list[index], ...action.payload };
        }
      })
      .addCase(updateCommentThunk.rejected, (state, action) => {
        state.error = action.payload;
      })

      // Delete comment
      .addCase(deleteCommentThunk.fulfilled, (state, action) => {
        state.list = state.list.filter(
          (c) => c.commentId !== action.meta.arg.commentId
        );
      })
      .addCase(deleteCommentThunk.rejected, (state, action) => {
        state.error = action.payload;
      });
  },
});

export const { clearComments } = commentSlice.actions;
export default commentSlice.reducer;
