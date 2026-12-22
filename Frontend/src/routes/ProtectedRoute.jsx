import { Navigate, Outlet } from 'react-router-dom';
import { useAuth } from '../AuthContext';
import { dashboardFor, roles } from '../services/session';
import AdminLayout from '../layouts/AdminLayout/AdminLayout';

export default function ProtectedRoute({ allowedRoles = roles }) {
  const { user } = useAuth();
  if (!user) return <Navigate to="/login" replace />;
  if (!allowedRoles.includes(user.role)) return <Navigate to={dashboardFor(user.role)} replace />;
  return <AdminLayout><Outlet /></AdminLayout>;
}