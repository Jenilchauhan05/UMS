import { Link } from 'react-router-dom';
import AuthLayout from '../../layouts/AuthLayout/AuthLayout';
import './Login.css';

export default function ForgotPassword() {
  return <AuthLayout>
    <div className="login-card p-4 shadow rounded-lg border-0">
      <h2 className="fw-bold mb-3 text-primary-text">Reset Password</h2>
      <p className="text-secondary">Contact your university administrator with your registered email address. They can verify your identity and reset your password.</p>
      <Link to="/login" className="btn btn-primary w-100">Back to login</Link>
    </div>
  </AuthLayout>;
}
