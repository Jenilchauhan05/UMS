import React from 'react';
import './Loader.css';

const Loader = ({ fullScreen = false }) => {
  if (fullScreen) {
    return (
      <div className="loader-overlay d-flex align-items-center justify-content-center">
        <div className="spinner-container text-center">
          <div className="custom-spinner"></div>
          <p className="mt-3 text-white fw-bold tracking-wide">Loading UMS...</p>
        </div>
      </div>
    );
  }

  return (
    <div className="d-flex justify-content-center align-items-center p-5 w-100">
      <div className="custom-spinner spinner-primary"></div>
    </div>
  );
};

export default Loader;
