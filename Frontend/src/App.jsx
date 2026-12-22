import React, { useEffect } from 'react';
import { HashRouter as Router } from 'react-router-dom';
import { AuthProvider } from './AuthContext';
import ToastProvider from './components/ToastProvider';
import AppRoutes from './routes/AppRoutes';

function App() {
  // Restore the theme without initializing a mock login session.
  useEffect(() => {
    localStorage.removeItem('ums_auth');
    const savedTheme = localStorage.getItem('ums_theme');
    if (savedTheme === 'dark') {
      document.body.classList.add('dark-theme');
    }
  }, []);

  return (
    <Router>
      <AuthProvider>
        <ToastProvider><AppRoutes /></ToastProvider>
      </AuthProvider>
    </Router>
  );
}

export default App;
