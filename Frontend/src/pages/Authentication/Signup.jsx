import { Link } from 'react-router-dom';
import AuthLayout from '../../layouts/AuthLayout/AuthLayout';
import './Login.css';
import { useState } from 'react';
import apiClient, { fieldErrors } from '../../services/apiClient';

export default function Signup() {
  const [busy, setBusy] = useState(false);
  const [success, setSuccess] = useState(false);
  const [error, setError] = useState(null);
  const errors = fieldErrors(error?.errors);
  async function submit(event) {
    event.preventDefault();
    if (busy) return;
    const form = new FormData(event.currentTarget);
    const password = form.get('password');
    if (password !== form.get('confirm')) {
      setError(new Error('Passwords do not match.'));
      return;
    }
    setBusy(true);
    setError(null);
    try {
      const { roleId } = await apiClient('Auth/student-role', { anonymous: true });
      await apiClient('Auth/register', { method: 'POST', anonymous: true, body: {
        email: form.get('email').trim(), password, roleId
      } });
      setSuccess(true);
    } catch (err) {
      setError(err);
    } finally {
      setBusy(false);
    }
  }
  return <AuthLayout>
    <div className="login-card p-4 shadow rounded-lg border-0 my-3">
      <h2 className="fw-bold mb-1 text-primary-text">Create Student Account</h2>
      <p className="text-secondary">An administrator links academic records to your account.</p>
      {success ? <p role="status" className="alert alert-success">Account created. Select Student when signing in.</p> :
        <form onSubmit={submit}>
          {error && <div className="alert alert-danger" role="alert">{error.message}</div>}
          {['email', 'password', 'confirm'].map(key => <div key={key} className="mb-3">
            <label className="form-label" htmlFor={key}>{key === 'email' ? 'Email' : key === 'confirm' ? 'Confirm password' : 'Password (minimum 8 characters)'}</label>
            <input required name={key} id={key} type={key === 'email' ? 'email' : 'password'}
              autoComplete={key === 'email' ? 'email' : 'new-password'} minLength={key === 'email' ? undefined : 8}
              maxLength={100} className={'form-control rounded-md' + (errors[key] ? ' is-invalid' : '')} />
            {errors[key] && <div className="invalid-feedback">{errors[key]}</div>}
          </div>)}
          <label className="form-check mb-3"><input type="checkbox" required className="form-check-input" /> I accept the university terms and conditions.</label>
          <button className="btn btn-primary w-100" disabled={busy}>{busy ? 'Creating...' : 'Create Account'}</button>
        </form>}
      <div className="text-center mt-4 pt-3 border-top"><Link to="/login">Back to login</Link></div>
    </div>
  </AuthLayout>;
}
