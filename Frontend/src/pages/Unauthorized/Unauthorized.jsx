import React from 'react';
import { Link } from 'react-router-dom';
import { FaLock, FaArrowLeft } from 'react-icons/fa';
import './Unauthorized.css';

const Unauthorized = () => {
  return (
    <div className="unauthorized-container d-flex flex-column align-items-center justify-content-center text-center p-5">
      <div className="icon-wrapper text-danger mb-4">
        <FaLock size={80} />
      </div>
      <h1 className="display-3 fw-bold text-primary-text mb-2">403</h1>
      <h3 className="fw-bold mb-3">Access Denied</h3>
      <p className="text-secondary mb-4 max-width-sm">
        You don't have permission to access this page. Please contact your system administrator if you believe this is a mistake.
      </p>
      <Link 
        to="/dashboard" 
        className="btn btn-primary rounded-md px-4 py-2.5 d-flex align-items-center gap-2 btn-hover-effect shadow-sm"
      >
        <FaArrowLeft />
        <span>Back to Dashboard</span>
      </Link>
    </div>
  );
};

export default Unauthorized;
