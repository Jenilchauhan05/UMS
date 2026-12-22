import React from 'react';
import { FaSearch } from 'react-icons/fa';
import './SearchBox.css';

const SearchBox = ({ value, onChange, placeholder = "Search here..." }) => {
  return (
    <div className="search-box-custom d-flex align-items-center">
      <FaSearch className="search-box-icon text-muted" />
      <input 
        type="text" 
        value={value} 
        onChange={onChange} 
        placeholder={placeholder} 
        className="search-box-input"
      />
    </div>
  );
};

export default SearchBox;
