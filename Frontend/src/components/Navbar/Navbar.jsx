import React, { useState, useEffect } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { FaGraduationCap, FaSearch, FaBell, FaUser, FaMoon, FaSun, FaSignOutAlt, FaBars } from 'react-icons/fa';
import { useAuth } from '../../AuthContext';
import './Navbar.css';

const Navbar = ({ onToggleSidebar, isSidebarCollapsed }) => {
  const navigate = useNavigate();
  const { user, logout } = useAuth();
  const [darkMode, setDarkMode] = useState(false);
  const [showProfileDropdown, setShowProfileDropdown] = useState(false);
  const [showNotifications, setShowNotifications] = useState(false);

  useEffect(() => {
    const isDark = document.body.classList.contains('dark-theme');
    setDarkMode(isDark);
  }, []);

  const toggleDarkMode = () => {
    const nextDark = !darkMode;
    setDarkMode(nextDark);
    if (nextDark) {
      document.body.classList.add('dark-theme');
      localStorage.setItem('ums_theme', 'dark');
    } else {
      document.body.classList.remove('dark-theme');
      localStorage.setItem('ums_theme', 'light');
    }
  };

  const handleLogout = () => {
    logout();
    navigate('/login', { replace: true });
  };

  const notifications = [
    { id: 1, text: "Semester grades for CSE have been published.", time: "10 mins ago", unread: true },
    { id: 2, text: "New enrollment request received from John Doe.", time: "2 hours ago", unread: true },
    { id: 3, text: "Exam schedule updated for Subject: Web Tech.", time: "1 day ago", unread: false }
  ];

  return (
    <nav className="navbar navbar-expand-lg px-4 navbar-custom">
      <div className="container-fluid p-0 d-flex justify-content-between align-items-center">
        {/* Left: Hamburger & Brand */}
        <div className="d-flex align-items-center gap-3">
          <button 
            className="btn btn-link toggle-btn text-primary p-0 d-flex align-items-center justify-content-center"
            onClick={onToggleSidebar}
            aria-label="Toggle Sidebar"
          >
            <FaBars size={20} />
          </button>
          
          <Link to="/dashboard" className="navbar-brand d-flex align-items-center gap-2 m-0">
            <FaGraduationCap className="logo-icon" />
            <span className="brand-title d-none d-sm-block">University Management System</span>
          </Link>
        </div>

        {/* Center: Search Box */}
        <div className="navbar-search d-none d-md-flex align-items-center">
          <FaSearch className="search-icon text-muted" />
          <input 
            type="text" 
            placeholder="Search students, courses, subjects..." 
            className="search-input"
          />
        </div>

        {/* Right: Actions */}
        <div className="navbar-actions d-flex align-items-center gap-3">
          {/* Dark Mode Toggle */}
          <button 
            className="action-btn d-flex align-items-center justify-content-center" 
            onClick={toggleDarkMode}
            title={darkMode ? "Switch to Light Mode" : "Switch to Dark Mode"}
          >
            {darkMode ? <FaSun className="theme-icon text-warning" /> : <FaMoon className="theme-icon text-muted" />}
          </button>

          {/* Notifications Dropdown */}
          <div className="position-relative">
            <button 
              className="action-btn d-flex align-items-center justify-content-center"
              onClick={() => {
                setShowNotifications(!showNotifications);
                setShowProfileDropdown(false);
              }}
              title="Notifications"
            >
              <FaBell className="text-muted" />
              {notifications.some(n => n.unread) && (
                <span className="notification-badge bg-danger rounded-circle"></span>
              )}
            </button>

            {showNotifications && (
              <div className="notifications-dropdown shadow border rounded p-2 fade-in-up">
                <div className="d-flex justify-content-between align-items-center border-bottom pb-2 mb-2 px-2">
                  <h6 className="m-0 fw-bold">Notifications</h6>
                  <span className="badge bg-primary-light text-primary font-xs">New</span>
                </div>
                <div className="notification-list">
                  {notifications.map((notif) => (
                    <div 
                      key={notif.id} 
                      className={`notification-item p-2 rounded mb-1 ${notif.unread ? 'unread-bg' : ''}`}
                    >
                      <p className="mb-0 text-primary-text font-sm">{notif.text}</p>
                      <small className="text-muted font-xs">{notif.time}</small>
                    </div>
                  ))}
                </div>
              </div>
            )}
          </div>

          {/* Divider */}
          <div className="vertical-divider d-none d-sm-block"></div>

          {/* Profile Dropdown */}
          <div className="position-relative">
            <button 
              className="profile-trigger border-0 bg-transparent d-flex align-items-center gap-2"
              onClick={() => {
                setShowProfileDropdown(!showProfileDropdown);
                setShowNotifications(false);
              }}
            >
              <div className="avatar-placeholder rounded-circle d-flex align-items-center justify-content-center bg-primary-light text-primary">
                {user ? user.username.charAt(0).toUpperCase() : <FaUser />}
              </div>
              <div className="profile-info text-start d-none d-sm-block">
                <span className="profile-name d-block">{user ? user.username : 'User'}</span>
                <span className="profile-role d-block">{user ? user.role : 'Guest'}</span>
              </div>
            </button>

            {showProfileDropdown && (
              <div className="profile-dropdown shadow border rounded p-2 fade-in-up">
                <Link 
                  to="/profile" 
                  className="dropdown-item d-flex align-items-center gap-2 p-2 rounded"
                  onClick={() => setShowProfileDropdown(false)}
                >
                  <FaUser className="text-muted" />
                  <span>My Profile</span>
                </Link>
                <div className="dropdown-divider my-2"></div>
                <button 
                  onClick={handleLogout} 
                  className="dropdown-item text-danger d-flex align-items-center gap-2 p-2 rounded border-0 bg-transparent text-start"
                >
                  <FaSignOutAlt />
                  <span>Logout</span>
                </button>
              </div>
            )}
          </div>
        </div>
      </div>
    </nav>
  );
};

export default Navbar;
