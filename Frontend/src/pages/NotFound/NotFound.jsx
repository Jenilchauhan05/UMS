import React from 'react';
import { Link } from 'react-router-dom';
import { FaHome, FaQuestionCircle } from 'react-icons/fa';
import './NotFound.css';

const NotFound = () => {
  return (
    <div className="notfound-container d-flex flex-column align-items-center justify-content-center text-center p-5">
      <div className="icon-wrapper-notfound text-danger mb-4">
        <FaQuestionCircle size={80} />
      </div>
      <h1 className="display-3 fw-bold text-primary-text mb-2">404</h1>
      <h3 className="fw-bold mb-3">Page Not Found</h3>
      <p className="text-secondary mb-4 max-width-sm">
        Oops! The page you are looking for does not exist, has been removed, or is temporarily unavailable.
      </p>
      <Link 
        to="/dashboard" 
        className="btn btn-primary rounded-md px-4 py-2.5 d-flex align-items-center gap-2 btn-hover-effect shadow-sm"
      >
        <FaHome />
        <span>Return to Dashboard</span>
      </Link>
    </div>
  );
};

export default NotFound;
