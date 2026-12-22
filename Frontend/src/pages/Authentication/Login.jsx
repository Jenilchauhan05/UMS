import React, { useState, useEffect } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { FaEnvelope, FaLock, FaSignInAlt, FaInfoCircle } from 'react-icons/fa';
import AuthLayout from '../../layouts/AuthLayout/AuthLayout';
import { useAuth } from '../../AuthContext';
import { dashboardFor } from '../../services/session';
import './Login.css';

const Login = () => {
  const navigate = useNavigate();
  const { login } = useAuth();
  const [role, setRole] = useState('Student');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [rememberMe, setRememberMe] = useState(false);
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  // Remember only the email and role, never credentials.
  useEffect(() => {
    const savedEmail = localStorage.getItem('ums_remember');
    const savedRole = localStorage.getItem('ums_remember_role');
    if (savedEmail) {
      setEmail(savedEmail);
      setRememberMe(true);
    }
    if (savedRole) {
      setRole(savedRole);
    }
  }, []);

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    
    if (!role) {
      setError('Please select a role.');
      return;
    }
    if (!email) {
      setError('Email address is required.');
      return;
    }
    if (!password) {
      setError('Password is required.');
      return;
    }

    setLoading(true);

    try {
      const user = await login(role, email, password, rememberMe);
      navigate(dashboardFor(user.role), { replace: true });
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <AuthLayout>
      <div className="login-card p-4 shadow rounded-lg border-0">
        <div className="mb-4">
          <h2 className="fw-bold mb-1 text-primary-text">Welcome Back</h2>
          <p className="text-secondary">Sign in to access your dashboard</p>
        </div>

        {error && (
          <div className="alert alert-danger d-flex align-items-center gap-2 py-2 px-3 rounded-md mb-4" role="alert">
            <FaInfoCircle className="flex-shrink-0" />
            <div className="small">{error}</div>
          </div>
        )}

        <form onSubmit={handleSubmit} noValidate>
          {/* Role Selection Option Group */}
          <div className="mb-4">
            <label className="form-label required">Role</label>
            <div className="row g-2 mt-0.5">
              {['Admin', 'Faculty', 'Student'].map((r) => (
                <div key={r} className="col-4">
                  <div 
                    className={`form-check p-2 px-3 rounded border text-center d-flex align-items-center justify-content-center gap-1.5 ${role === r ? 'border-primary bg-primary-light' : 'border-light-subtle'}`} 
                    style={{ cursor: 'pointer', transition: 'all 0.2s ease-in-out' }} 
                    onClick={() => !loading && setRole(r)}
                  >
                    <input
                      className="form-check-input m-0"
                      type="radio"
                      name="loginRole"
                      id={`role-${r}`}
                      value={r}
                      checked={role === r}
                      onChange={(e) => {
                        e.stopPropagation();
                        setRole(e.target.value);
                      }}
                      disabled={loading}
                      style={{ cursor: 'pointer' }}
                    />
                    <label 
                      className={`form-check-label select-none small ${role === r ? 'text-primary fw-bold' : 'text-secondary fw-semibold'}`} 
                      htmlFor={`role-${r}`} 
                      style={{ cursor: 'pointer' }}
                    >
                      {r}
                    </label>
                  </div>
                </div>
              ))}
            </div>
          </div>

          {/* Email Address */}
          <div className="mb-3">
            <label className="form-label required" htmlFor="login-email">Email Address</label>
            <div className="input-group-custom">
              <FaEnvelope className="input-group-icon text-muted" />
              <input
                id="login-email"
                type="email"
                className="form-control rounded-md input-with-icon"
                placeholder="name@university.edu"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                disabled={loading}
                required
              />
            </div>
          </div>

          {/* Password */}
          <div className="mb-4">
            <div className="d-flex justify-content-between align-items-center mb-1">
              <label className="form-label required mb-0" htmlFor="login-password">Password</label>
              <Link to="/forgot-password" className="forgot-password-link small">Forgot password?</Link>
            </div>
            <div className="input-group-custom">
              <FaLock className="input-group-icon text-muted" />
              <input
                id="login-password"
                type="password"
                className="form-control rounded-md input-with-icon"
                placeholder="Enter password"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                disabled={loading}
                required
              />
            </div>
          </div>

          {/* Remember Me */}
          <div className="d-flex justify-content-between align-items-center mb-4">
            <div className="form-check d-flex align-items-center gap-2">
              <input
                id="remember-me"
                type="checkbox"
                className="form-check-input mt-0"
                checked={rememberMe}
                onChange={(e) => setRememberMe(e.target.checked)}
                disabled={loading}
              />
              <label className="form-check-label text-secondary small select-none" htmlFor="remember-me">
                Remember my login
              </label>
            </div>
          </div>

          <button
            type="submit"
            className="btn btn-primary w-100 py-2.5 rounded-md d-flex align-items-center justify-content-center gap-2 font-md shadow-sm btn-hover-effect"
            disabled={loading}
          >
            {loading ? (
              <span className="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span>
            ) : (
              <>
                <FaSignInAlt />
                <span>Log In</span>
              </>
            )}
          </button>
        </form>

        <div className="text-center mt-4 pt-3 border-top">
          <span className="text-secondary small">Don't have an account? </span>
          <Link to="/signup" className="forgot-password-link small fw-semibold text-primary">Sign Up</Link>
        </div>

      </div>
    </AuthLayout>
  );
};

export default Login;
