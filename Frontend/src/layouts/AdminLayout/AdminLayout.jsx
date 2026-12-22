import React, { useState, useEffect } from 'react';
import { useLocation } from 'react-router-dom';
import Sidebar from '../../components/Sidebar/Sidebar';
import Navbar from '../../components/Navbar/Navbar';
import Footer from '../../components/Footer/Footer';
import { useAuth } from '../../AuthContext';
import './AdminLayout.css';

const AdminLayout = ({ children }) => {
  const location = useLocation();
  const [isSidebarCollapsed, setIsSidebarCollapsed] = useState(false);
  const { user } = useAuth();

  // Read sidebar state preference from localStorage
  useEffect(() => {
    const savedSidebar = localStorage.getItem('ums_sidebar_collapsed');
    if (savedSidebar === 'true') {
      setIsSidebarCollapsed(true);
    }
  }, []);

  const toggleSidebar = () => {
    const nextState = !isSidebarCollapsed;
    setIsSidebarCollapsed(nextState);
    localStorage.setItem('ums_sidebar_collapsed', String(nextState));
  };

  const pathClass = location.pathname.split('/')[1] || 'dashboard';
  const roleClass = user ? user.role.toLowerCase() : 'student';

  return (
    <div className={`admin-wrapper role-${roleClass} path-${pathClass}`}>
      <Sidebar isCollapsed={isSidebarCollapsed} />
      <div className={`main-content ${isSidebarCollapsed ? 'collapsed' : ''}`}>
        <Navbar onToggleSidebar={toggleSidebar} isSidebarCollapsed={isSidebarCollapsed} />
        <main className="page-body fade-in-up">
          {children}
        </main>
        <Footer />
      </div>
    </div>
  );
};

export default AdminLayout;
