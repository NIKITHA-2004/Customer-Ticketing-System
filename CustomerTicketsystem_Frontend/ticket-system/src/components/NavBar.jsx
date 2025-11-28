import { Link, useNavigate } from "react-router-dom";
import logo from "../assets/logo.png"; // You can replace this with your project logo
import userIcon from "../assets/user.png";
import "../index.css";
import { useState, useRef, useEffect } from "react";
import { useSelector, useDispatch } from "react-redux";
import { logout } from "../features/auth/authSlice";

export default function NavBar() {
  const [isUserDropdownOpen, setUserDropdownOpen] = useState(false);
  const [menuOpen, setMenuOpen] = useState(false);
  const userRef = useRef(null);
  const navigate = useNavigate();
  const dispatch = useDispatch();

  const { token, username, roles } = useSelector((state) => state.auth);
  const isLoggedIn = Boolean(token);

  // Toggle user dropdown
  const toggleUserDropdown = () => {
    setUserDropdownOpen(!isUserDropdownOpen);
  };

  // Close dropdown when clicking outside
  useEffect(() => {
    const handleClickOutside = (event) => {
      if (userRef.current && !userRef.current.contains(event.target)) {
        setUserDropdownOpen(false);
      }
    };
    document.addEventListener("mousedown", handleClickOutside);
    return () => document.removeEventListener("mousedown", handleClickOutside);
  }, []);

  const handleLogout = () => {
    dispatch(logout());
    navigate("/login");
  };

  const handleViewProfile = () => {
    if (roles?.includes("Admin")) navigate("/admin-dashboard");
    else if (roles?.includes("Agent")) navigate("/agent-dashboard");
    else navigate("/user-dashboard");
  };

  return (
    <nav className="navbar-wrapper">
      <div className="navbar">
        <div className="navbar-content">
          {/* Brand */}
          <div className="brand">
            <img src={logo} alt="Customer Ticketing System Logo" className="brand-logo" />
            <span className="brand-name">Customer Ticketing System</span>
          </div>

          {/* Hamburger for small screens */}
          <div className="hamburger" onClick={() => setMenuOpen(!menuOpen)}>
            ☰
          </div>

          {/* Links */}
          <div className={`nav-links ${menuOpen ? "open" : ""}`}>
            <Link to="/home" onClick={() => setMenuOpen(false)}>Home</Link>
          </div>

          {/* User icon & dropdown */}
         {/* User icon & dropdown */}
          <div className="nav-actions" ref={userRef}>
            {isLoggedIn ? (
              <div className="user-menu">
                <img
                  src={userIcon}
                  alt="User"
                  className="user-icon"
                  onClick={toggleUserDropdown}
                />
                {isUserDropdownOpen && (
                  <div className="user-dropdown">
                    <button onClick={handleViewProfile}>View Profile</button>
                    <button onClick={handleLogout}>Logout</button>
                    
                  </div>
                )}
              </div>
            ) : (
              <Link to="/login" className="login-btn">
                Login
              </Link>
            )}
          </div>
        </div>
      </div>
    </nav>
  );
}
