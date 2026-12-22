import React, { useEffect } from 'react';
import { FaTimes } from 'react-icons/fa';
import './Modal.css';

const Modal = ({ show, onClose, title, children, size = "md" }) => {
  useEffect(() => {
    if (show) {
      document.body.style.overflow = 'hidden';
    } else {
      document.body.style.overflow = 'unset';
    }
    return () => {
      document.body.style.overflow = 'unset';
    };
  }, [show]);

  if (!show) return null;

  return (
    <div className="modal-overlay-custom d-flex align-items-center justify-content-center p-3" onClick={onClose}>
      <div 
        className={`modal-dialog-custom modal-size-${size} bg-secondary shadow rounded-lg fade-in-up`} 
        onClick={(e) => e.stopPropagation()}
      >
        <div className="modal-header-custom border-bottom p-3 d-flex justify-content-between align-items-center">
          <h5 className="modal-title-custom m-0 fw-bold">{title}</h5>
          <button className="btn btn-link p-0 text-secondary close-btn-modal" onClick={onClose}>
            <FaTimes size={18} />
          </button>
        </div>
        <div className="modal-body-custom p-4">
          {children}
        </div>
      </div>
    </div>
  );
};

export default Modal;
