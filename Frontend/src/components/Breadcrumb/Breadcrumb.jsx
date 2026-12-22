import React from 'react';
import { Link } from 'react-router-dom';
import { FaHome, FaChevronRight } from 'react-icons/fa';

const Breadcrumb = ({ items }) => {
  return (
    <nav className="breadcrumb-nav" aria-label="breadcrumb">
      <ol className="breadcrumb align-items-center mb-0 gap-1 font-sm">
        <li className="breadcrumb-item d-flex align-items-center">
          <Link to="/dashboard" className="text-secondary d-flex align-items-center gap-1">
            <FaHome size={14} />
            <span className="d-none d-sm-inline">Home</span>
          </Link>
        </li>
        
        {items && items.map((item, index) => {
          const isLast = index === items.length - 1;
          return (
            <React.Fragment key={index}>
              <li className="d-flex align-items-center text-muted">
                <FaChevronRight size={10} className="mx-1" />
              </li>
              <li className={`breadcrumb-item d-flex align-items-center ${isLast ? 'active' : ''}`} aria-current={isLast ? 'page' : undefined}>
                {isLast ? (
                  <span>{item.label}</span>
                ) : (
                  <Link to={item.link}>{item.label}</Link>
                )}
              </li>
            </React.Fragment>
          );
        })}
      </ol>
    </nav>
  );
};

export default Breadcrumb;
