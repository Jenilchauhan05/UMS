import React, { useState, useEffect } from 'react';
import { NavLink, useLocation, useNavigate } from 'react-router-dom';
import { 
  FaTachometerAlt, FaDatabase, FaBuilding, FaBookOpen, FaCalendarAlt, FaBook, 
  FaUserShield, FaUsers, FaTasks, FaUserGraduate, FaChalkboardTeacher, 
  FaFileSignature, FaUserCheck, FaFileAlt, FaPoll, FaChartBar, FaFileContract, 
  FaCalendarCheck, FaAward, FaUser, FaSignOutAlt, FaChevronDown, FaChevronUp 
} from 'react-icons/fa';
import { useAuth } from '../../AuthContext';
import './Sidebar.css';

const Sidebar = ({ isCollapsed, onLogout }) => {
  const location = useLocation();
  const navigate = useNavigate();
  
  const { user, logout } = useAuth();
  const role = user.role;

  // Track open state for submenus
  const [openMenus, setOpenMenus] = useState({
    masters: false,
    management: false,
    reports: false
  });

  // Automatically open submenus if current path matches child path on initial load
  useEffect(() => {
    const path = location.pathname;
    
    if (['/department', '/course', '/semester', '/subject', '/role', '/user'].some(p => path.startsWith(p))) {
      setOpenMenus(prev => ({ ...prev, masters: true }));
    }
    if (['/student', '/faculty', '/enrollment', '/attendance', '/exam', '/marks'].some(p => path.startsWith(p))) {
      setOpenMenus(prev => ({ ...prev, management: true }));
    }
    if (path.startsWith('/reports/')) {
      setOpenMenus(prev => ({ ...prev, reports: true }));
    }
  }, [location.pathname]);

  const toggleSubmenu = (menu) => {
    if (isCollapsed) return; // Don't expand accordion if sidebar is collapsed
    setOpenMenus(prev => ({
      ...prev,
      [menu]: !prev[menu]
    }));
  };

  const handleLogoutClick = () => {
    logout();
    if (onLogout) onLogout();
    navigate('/login', { replace: true });
  };

  return (
    <aside className={`sidebar-custom ${isCollapsed ? 'collapsed' : ''}`}>
      {/* Brand logo space inside sidebar */}
      <div className="sidebar-brand-section d-flex align-items-center justify-content-center">
        <NavLink to="/dashboard" className="sidebar-brand d-flex align-items-center gap-2">
          <FaUserGraduate className="logo-main text-primary" size={24} />
          {!isCollapsed && <span className="logo-text">UMS SYSTEM</span>}
        </NavLink>
      </div>

      {/* Sidebar navigation list */}
      <div className="sidebar-menu-list">
        <NavLink 
          to="/dashboard" 
          className={({ isActive }) => `menu-item ${isActive ? 'active' : ''}`}
          title="Dashboard"
        >
          <FaTachometerAlt className="menu-icon" />
          {!isCollapsed && <span className="menu-label">Dashboard</span>}
        </NavLink>

        {['Admin', 'Faculty'].includes(role) && (
          <NavLink to="/announcements" title="Announcements" className="menu-item">
            <FaFileAlt className="menu-icon" />
            {!isCollapsed && <span className="menu-label">Announcements</span>}
          </NavLink>
        )}
        {['Admin', 'Faculty', 'Student'].includes(role) && (
          <NavLink to={role === 'Admin' ? '/timetable' : '/my-timetable'} title="Timetable" className="menu-item">
            <FaCalendarAlt className="menu-icon" />
            {!isCollapsed && <span className="menu-label">{role === 'Admin' ? 'Timetable' : 'My Timetable'}</span>}
          </NavLink>
        )}

        {role === 'Admin' && (
          <NavLink to="/semester-registrations" title="Semester Registrations" className="menu-item">
            <FaFileSignature className="menu-icon" />
            {!isCollapsed && <span className="menu-label">Semester Registrations</span>}
          </NavLink>
        )}
        {['Admin', 'Student', 'Faculty'].includes(role) && (
          <NavLink to={role === 'Admin' ? '/feedback' : role === 'Student' ? '/give-feedback' : '/my-feedback'}
            title="Feedback" className="menu-item">
            <FaPoll className="menu-icon" />
            {!isCollapsed && <span className="menu-label">
              {role === 'Admin' ? 'Feedback' : role === 'Student' ? 'Give Feedback' : 'My Feedback'}
            </span>}
          </NavLink>
        )}
        {['Admin', 'Student'].includes(role) && (
          <NavLink to={role === 'Admin' ? '/service-requests' : '/my-requests'}
            title="Service Requests" className="menu-item">
            <FaFileContract className="menu-icon" />
            {!isCollapsed && <span className="menu-label">{role === 'Admin' ? 'Service Requests' : 'My Requests'}</span>}
          </NavLink>
        )}
        {['Admin', 'Student'].includes(role) && (
          <NavLink to={role === 'Admin' ? '/fees' : '/my-fees'} title="Fees" className="menu-item">
            <FaFileAlt className="menu-icon" />
            {!isCollapsed && <span className="menu-label">{role === 'Admin' ? 'Fee Management' : 'My Fees'}</span>}
          </NavLink>
        )}
        {role === 'Student' && (
          <NavLink to="/registration" title="Registration" className="menu-item">
            <FaFileSignature className="menu-icon" />
            {!isCollapsed && <span className="menu-label">Registration</span>}
          </NavLink>
        )}
        {/* --- Masters Section --- */}
        {role === 'Admin' && (
        <div className={`menu-group ${openMenus.masters && !isCollapsed ? 'expanded' : ''}`}>
          <button 
            className="menu-group-header border-0 bg-transparent text-start w-100 d-flex justify-content-between align-items-center"
            onClick={() => toggleSubmenu('masters')}
            title="Masters"
          >
            <span className="d-flex align-items-center gap-3">
              <FaDatabase className="menu-icon" />
              {!isCollapsed && <span className="menu-label">Masters</span>}
            </span>
            {!isCollapsed && (openMenus.masters ? <FaChevronUp className="arrow-icon" /> : <FaChevronDown className="arrow-icon" />)}
          </button>
          
          {(!isCollapsed && openMenus.masters) && (
            <div className="submenu-items">
              <NavLink to="/department" className={({ isActive }) => `submenu-item ${isActive ? 'active' : ''}`}>
                <FaBuilding className="submenu-icon" />
                <span>Department</span>
              </NavLink>
              <NavLink to="/course" className={({ isActive }) => `submenu-item ${isActive ? 'active' : ''}`}>
                <FaBookOpen className="submenu-icon" />
                <span>Course</span>
              </NavLink>
              <NavLink to="/semester" className={({ isActive }) => `submenu-item ${isActive ? 'active' : ''}`}>
                <FaCalendarAlt className="submenu-icon" />
                <span>Semester</span>
              </NavLink>
              <NavLink to="/subject" className={({ isActive }) => `submenu-item ${isActive ? 'active' : ''}`}>
                <FaBook className="submenu-icon" />
                <span>Subject</span>
              </NavLink>
              {role === 'Admin' && (
                <>
                  <NavLink to="/role" className={({ isActive }) => `submenu-item ${isActive ? 'active' : ''}`}>
                    <FaUserShield className="submenu-icon" />
                    <span>Role</span>
                  </NavLink>
                  <NavLink to="/user" className={({ isActive }) => `submenu-item ${isActive ? 'active' : ''}`}>
                    <FaUsers className="submenu-icon" />
                    <span>User</span>
                  </NavLink>
                </>
              )}
            </div>
          )}
        </div>
        )}

        {/* --- Management Section --- */}
        <div className={`menu-group ${openMenus.management && !isCollapsed ? 'expanded' : ''}`}>
          <button 
            className="menu-group-header border-0 bg-transparent text-start w-100 d-flex justify-content-between align-items-center"
            onClick={() => toggleSubmenu('management')}
            title="Management"
          >
            <span className="d-flex align-items-center gap-3">
              <FaTasks className="menu-icon" />
              {!isCollapsed && <span className="menu-label">Management</span>}
            </span>
            {!isCollapsed && (openMenus.management ? <FaChevronUp className="arrow-icon" /> : <FaChevronDown className="arrow-icon" />)}
          </button>
          
          {(!isCollapsed && openMenus.management) && (
            <div className="submenu-items">

              {role === 'Admin' && (
                <NavLink to="/student" className={({ isActive }) => `submenu-item ${isActive ? 'active' : ''}`}>
                  <FaUserGraduate className="submenu-icon" />
                  <span>Student</span>
                </NavLink>
              )}

              {role === 'Admin' && (
                <NavLink to="/faculty" className={({ isActive }) => `submenu-item ${isActive ? 'active' : ''}`}>
                  <FaChalkboardTeacher className="submenu-icon" />
                  <span>Faculty</span>
                </NavLink>
              )}

              {role === 'Admin' && (
                <NavLink to="/enrollment" className={({ isActive }) => `submenu-item ${isActive ? 'active' : ''}`}>
                  <FaFileSignature className="submenu-icon" />
                  <span>Enrollment</span>
                </NavLink>
              )}
              {/* Attendance: Admin, Faculty, and Student */}
              <NavLink to="/attendance" className={({ isActive }) => `submenu-item ${isActive ? 'active' : ''}`}>
                <FaUserCheck className="submenu-icon" />
                <span>Attendance</span>
              </NavLink>
              {/* Exam: Admin and Faculty */}
              {(role === 'Admin' || role === 'Faculty') && (
                <NavLink to="/exam" className={({ isActive }) => `submenu-item ${isActive ? 'active' : ''}`}>
                  <FaFileAlt className="submenu-icon" />
                  <span>Exam</span>
                </NavLink>
              )}
              {/* Marks: Admin, Faculty, and Student */}
              <NavLink to="/marks" className={({ isActive }) => `submenu-item ${isActive ? 'active' : ''}`}>
                <FaPoll className="submenu-icon" />
                <span>Marks</span>
              </NavLink>
            </div>
          )}
        </div>

        {/* --- Reports Section --- */}
        {role !== 'Student' && (
        <div className={`menu-group ${openMenus.reports && !isCollapsed ? 'expanded' : ''}`}>
          <button 
            className="menu-group-header border-0 bg-transparent text-start w-100 d-flex justify-content-between align-items-center"
            onClick={() => toggleSubmenu('reports')}
            title="Reports"
          >
            <span className="d-flex align-items-center gap-3">
              <FaChartBar className="menu-icon" />
              {!isCollapsed && <span className="menu-label">Reports</span>}
            </span>
            {!isCollapsed && (openMenus.reports ? <FaChevronUp className="arrow-icon" /> : <FaChevronDown className="arrow-icon" />)}
          </button>
          
          {(!isCollapsed && openMenus.reports) && (
            <div className="submenu-items">
              {/* Student Report: Admin and Faculty */}
              {(role === 'Admin' || role === 'Faculty') && (
                <NavLink to="/reports/student" className={({ isActive }) => `submenu-item ${isActive ? 'active' : ''}`}>
                  <FaFileContract className="submenu-icon" />
                  <span>Student Report</span>
                </NavLink>
              )}
              {/* Attendance Report: Admin and Faculty */}
              {(role === 'Admin' || role === 'Faculty') && (
                <NavLink to="/reports/attendance" className={({ isActive }) => `submenu-item ${isActive ? 'active' : ''}`}>
                  <FaCalendarCheck className="submenu-icon" />
                  <span>Attendance Report</span>
                </NavLink>
              )}

              {(role === 'Admin' || role === 'Faculty') && (
                <NavLink to="/reports/result" className={({ isActive }) => `submenu-item ${isActive ? 'active' : ''}`}>
                  <FaAward className="submenu-icon" />
                  <span>Result Report</span>
                </NavLink>
              )}
            </div>
          )}
        </div>
        )}

        <div className="menu-divider my-2"></div>

        {/* --- Common Footer Items --- */}
        <NavLink 
          to="/profile" 
          className={({ isActive }) => `menu-item ${isActive ? 'active' : ''}`}
          title="Profile"
        >
          <FaUser className="menu-icon" />
          {!isCollapsed && <span className="menu-label">Profile</span>}
        </NavLink>

        <button 
          onClick={handleLogoutClick} 
          className="menu-item border-0 bg-transparent text-start w-100 logout-btn-sidebar"
          title="Logout"
        >
          <FaSignOutAlt className="menu-icon text-danger" />
          {!isCollapsed && <span className="menu-label text-danger">Logout</span>}
        </button>
      </div>
    </aside>
  );
};

export default Sidebar;
