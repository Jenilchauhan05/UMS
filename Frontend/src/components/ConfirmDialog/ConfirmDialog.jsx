import React from 'react';
import Modal from '../Modal/Modal';
import { FaExclamationTriangle } from 'react-icons/fa';

const ConfirmDialog = ({ show, onClose, onConfirm, busy = false, title = "Confirm Deletion", message = "Are you sure you want to delete this record? This action cannot be undone." }) => {
  return (
    <Modal show={show} onClose={onClose} title={title} size="sm">
      <div className="text-center py-2">
        <div className="text-warning mb-3">
          <FaExclamationTriangle size={48} />
        </div>
        <p className="mb-4 text-secondary">{message}</p>
        <div className="d-flex justify-content-center gap-3">
          <button disabled={busy} className="btn btn-outline-secondary btn-sm px-4 rounded-md" onClick={onClose}>
            Cancel
          </button>
          <button disabled={busy} className="btn btn-danger btn-sm px-4 rounded-md shadow-sm" onClick={onConfirm}>
            Delete
          </button>
        </div>
      </div>
    </Modal>
  );
};

export default ConfirmDialog;
