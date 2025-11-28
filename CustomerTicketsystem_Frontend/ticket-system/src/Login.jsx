import { useState } from "react";
import axios from "axios";
import { useNavigate } from "react-router-dom";
import { useDispatch } from "react-redux";
import { login } from "./features/auth/authSlice";

export default function Login() {
  const [credentials, setCredentials] = useState({ email: "", password: "" });
  const [errors, setErrors] = useState({});
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();
  const dispatch = useDispatch();

  const handleChange = (e) => {
    setCredentials({ ...credentials, [e.target.name]: e.target.value });
    setErrors({ ...errors, [e.target.name]: "" }); // Clear field error on change
  };

  const validate = () => {
    const newErrors = {};
     if (!credentials.email.trim()) newErrors.email = "Email is required.";
    if (!credentials.password.trim()) newErrors.password = "Password is required.";
    return newErrors;
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    const validationErrors = validate();
    if (Object.keys(validationErrors).length > 0) {
      setErrors(validationErrors);
      return;
    }

    setLoading(true);
    try {
      const res = await axios.post(
        "https://localhost:7194/api/Auth/login",
        credentials
      );

      const { token, refreshToken, username, roles, expiration, userId } = res.data;

      // Store in localStorage
      localStorage.setItem("token", token);
      localStorage.setItem("refreshToken", refreshToken);
      localStorage.setItem("username", username);
      localStorage.setItem("roles", JSON.stringify(roles));
      localStorage.setItem("expiration", expiration);
      localStorage.setItem("userId", userId);

      // Update Redux
      dispatch(login({ token, roles, username, userId }));

      // Redirect
      navigate("/home");
    } catch (err) {
      console.error(err);
      let message = "Login failed!";
      if (err.response) {
        if (err.response.status === 401) {
          message = "Invalid username or password.";
        } else if (err.response.data?.message) {
          message = err.response.data.message;
        }
      } else if (err.request) {
        message = "No response from server. Please try again later.";
      }
      alert(message);
    } finally {
      setLoading(false);
    }
  };

  return (
   <div className="auth-page">
      <div className="auth-card single-card">
        <div className="auth-form">
          <h2 className="auth-title">Welcome Back!</h2>
          <p className="auth-subtitle">Please login to continue</p>

          <form onSubmit={handleSubmit} className="auth-form-fields">
            <label className="form-label">Email</label>
            <input
              type="email"
              name="email"
              placeholder="Enter your email"
              className={`input ${errors.email ? "input-error" : ""}`}
              value={credentials.email}
              onChange={handleChange}
            />
            {errors.email && <p className="error-text">{errors.email}</p>}

            <label className="form-label">Password</label>
            <input
              type="password"
              name="password"
              placeholder="Enter your password"
              className={`input ${errors.password ? "input-error" : ""}`}
              value={credentials.password}
              onChange={handleChange}
            />
            {errors.password && <p className="error-text">{errors.password}</p>}

            <div className="auth-row">
              <label className="checkbox">
                <input type="checkbox" /> Remember me
              </label>
              <button type="button" className="link-button">
                Forgot Password?
              </button>
            </div>

            <button type="submit" className="primary-button" disabled={loading}>
              {loading ? "Logging in..." : "Login"}
            </button>
          </form>

          <div className="auth-footer">
            Don’t have an account?{" "}
            <a href="/register" className="link">
              Register here
            </a>
          </div>
        </div>
      </div>
    </div>
  );
}
