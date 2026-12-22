import { useAuth } from '../../AuthContext';
import React from 'react';
import { Link } from 'react-router-dom';
import { FaGithub, FaLinkedin, FaEnvelope, FaMapMarkerAlt, FaPhoneAlt } from 'react-icons/fa';
import './Footer.css';

const Footer = () => {
  const { user } = useAuth();
  return (
    <footer
      className="footer-custom border-top mt-auto py-4 px-4 shadow-sm"
      style={{ backgroundColor: "#1E293B" }}
    >
      <div className="container-fluid">
        <div className="row g-4">
          {/* Left Column */}
          <div className="col-12 col-md-4">
            <h6 className="fw-bold text-white mb-2">University Management System</h6>
            <p className="text-secondary small mb-1">Developed for Academic Project</p>
            <p className="text-secondary small mb-3">© 2026 UMS. All rights reserved.</p>
            <div className="d-flex gap-3 social-icons fs-5">
              <a href="https://github.com" target="_blank" rel="noreferrer" className="text-secondary hover-primary"><FaGithub /></a>
              <a href="https://linkedin.com" target="_blank" rel="noreferrer" className="text-secondary hover-primary"><FaLinkedin /></a>
              <a href="mailto:support@ums.edu" className="text-secondary hover-primary"><FaEnvelope /></a>
            </div>
          </div>

          {/* Center Column */}
          <div className="col-6 col-md-4">
            <h6 className="fw-bold text-white mb-2">Quick Links</h6>
            <ul className="list-unstyled footer-links small d-flex flex-column gap-1.5">
              <li><Link to="/dashboard" className="text-secondary hover-primary">Home</Link></li>
              <li><Link to="/dashboard" className="text-secondary hover-primary">Dashboard</Link></li>
              {user?.role === 'Admin' && <li><Link to="/student" className="text-secondary hover-primary">Students</Link></li>}
              {user?.role === 'Admin' && <li><Link to="/faculty" className="text-secondary hover-primary">Faculty</Link></li>}
              {user?.role !== 'Student' && <li><Link to="/reports/student" className="text-secondary hover-primary">Reports</Link></li>}
            </ul>
          </div>

          {/* Right Column */}
          <div className="col-6 col-md-4">
            <h6 className="fw-bold text-white mb-2">Contact Details</h6>
            <ul className="list-unstyled footer-contact small d-flex flex-column gap-2 text-secondary">
              <li className="d-flex align-items-center gap-2">
                <FaEnvelope className="text-primary" />
                <span>support@ums.edu</span>
              </li>
              <li className="d-flex align-items-center gap-2">
                <FaPhoneAlt className="text-primary" />
                <span>+91 98765 43210</span>
              </li>
              <li className="d-flex align-items-center gap-2">
                <FaMapMarkerAlt className="text-primary" />
                <span>Rajkot, Gujarat</span>
              </li>
            </ul>
          </div>
        </div>
      </div>
    </footer>
  );
};

export default Footer;
