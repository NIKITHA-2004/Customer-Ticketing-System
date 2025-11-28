// import { useState } from 'react'
import './App.css'
import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";
import { ToastContainer } from "react-toastify";
import "react-toastify/dist/ReactToastify.css"; 
import { useEffect, useState } from "react";
import NavBar from './components/NavBar';
import Login from './Login';
import Home from './components/Home';
import Register from './Register';
import ScrollToTop from './Scrolltop';
import AdminDashboard from './components/Dashboard/AdminDashboard';
import AgentDashboard from './components/Dashboard/AgentDashboard';
import CustomerDashboard from './components/Dashboard/CustomerDashboard';

function App() {

  const [token, setToken] = useState(localStorage.getItem("token"));
  const [roles, setRoles] = useState([]);
  useEffect(() => {
    const storedRoles = localStorage.getItem("roles");
    if (storedRoles) {
      setRoles(JSON.parse(storedRoles));
    }
  }, [token]);

  const handleLogout = () => {
    localStorage.clear();
    setToken(null);
    setRoles([]);
  };

  // const navigate = useNavigate();

  return (
    <BrowserRouter>
      <ScrollToTop />
      <NavBar />
      {/* <Navbar isAuthenticated={!!token} onLogoutClick={handleLogout} /> */}
      <Routes>
        {/* <Route
          path="/"
          element={<Home/>}
          // element={token ?<Home /> : <Navigate to="/login" />}
        /> */}
         <Route path="/" element={<Home />} />
        <Route path="/login" element={<Login />} />
        <Route path="/register" element={<Register />} />
        <Route path="/admin-dashboard" element={<AdminDashboard />} />
        <Route path="/agent-dashboard" element={<AgentDashboard />} />
        <Route path="/user-dashboard" element={<CustomerDashboard />} />

        <Route path="*" element={<Navigate to="/" />} />
      </Routes>
      {/* <Footer /> */}
      <ToastContainer position="top-right" autoClose={3000} />
    </BrowserRouter>
  );
}

export default App
