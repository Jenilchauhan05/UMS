import React from 'react';
import './AuthLayout.css';
import { FaGraduationCap } from 'react-icons/fa';

const AuthLayout = ({ children }) => {
  return (
    <div className="auth-container">
      <div className="auth-left d-none d-lg-flex flex-column justify-content-between p-5">
        <div className="auth-brand d-flex align-items-center">
          <FaGraduationCap className="auth-logo me-2" />
          <span className="brand-name">University Management System</span>
        </div>
        <div className="auth-illustration-section my-auto text-center text-white">
          <h1 className="display-4 fw-bold mb-3">Enterprise Portal</h1>
          <p className="lead opacity-80 max-width-md mx-auto">
            Manage admissions, course enrollments, faculty profiles, grading, and reports through an integrated dashboard.
          </p>
          <div className="illustration-graphic my-5">
            {/* Styled vector illustration */}
            <div className="orbit-container mx-auto">
              <div className="orbit-center"><FaGraduationCap size={40} /></div>
              <div className="orbit-ring ring-1"></div>
              <div className="orbit-ring ring-2"></div>
              <div className="orbit-item item-1">📚</div>
              <div className="orbit-item item-2">🎓</div>
              <div className="orbit-item item-3">💼</div>
            </div>
          </div>
        </div>
        <div className="auth-footer text-white-50 small">
          © {new Date().getFullYear()} University Management System. All rights reserved.
        </div>
      </div>
      <div className="auth-right d-flex align-items-center justify-content-center p-4 p-md-5">
        <div className="auth-form-wrapper w-100">
          <div className="d-flex d-lg-none align-items-center justify-content-center mb-4 text-primary">
            <FaGraduationCap size={36} className="me-2" />
            <h2 className="fw-bold mb-0">University Management System</h2>
          </div>
          {children}
        </div>
      </div>
    </div>
  );
};

export default AuthLayout;
