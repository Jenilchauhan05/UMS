import React from 'react';
import { FaChevronLeft, FaChevronRight } from 'react-icons/fa';

const Pagination = ({ currentPage, totalPages, onPageChange }) => {
  if (totalPages <= 1) return null;

  const pages = [];
  for (let i = 1; i <= totalPages; i++) {
    pages.push(i);
  }

  return (
    <nav className="d-flex justify-content-between align-items-center mt-3 flex-wrap gap-2">
      <div className="text-secondary small">
        Showing Page <span className="fw-semibold text-primary">{currentPage}</span> of <span className="fw-semibold">{totalPages}</span>
      </div>
      <ul className="pagination pagination-sm mb-0 align-items-center">
        <li className={`page-item ${currentPage === 1 ? 'disabled' : ''}`}>
          <button 
            className="page-link d-flex align-items-center justify-content-center p-2" 
            onClick={() => onPageChange(currentPage - 1)}
            disabled={currentPage === 1}
          >
            <FaChevronLeft size={10} />
          </button>
        </li>
        {pages.map((p) => (
          <li key={p} className={`page-item ${currentPage === p ? 'active' : ''}`}>
            <button className="page-link px-3" onClick={() => onPageChange(p)}>
              {p}
            </button>
          </li>
        ))}
        <li className={`page-item ${currentPage === totalPages ? 'disabled' : ''}`}>
          <button 
            className="page-link d-flex align-items-center justify-content-center p-2" 
            onClick={() => onPageChange(currentPage + 1)}
            disabled={currentPage === totalPages}
          >
            <FaChevronRight size={10} />
          </button>
        </li>
      </ul>
    </nav>
  );
};

export default Pagination;
