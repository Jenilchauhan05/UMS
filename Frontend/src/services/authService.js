import apiClient from './apiClient';
import { roles, setSession } from './session';

export async function loadUser(token) {
  const { userId, email, role, student, faculty } = await apiClient('Me/profile', { token });
  if (!roles.includes(role)) throw new Error('This account does not have a supported role.');
  const profile = student ?? faculty;
  return {
    id: userId, email, role, username: student?.studentName || faculty?.facultyName || email,
    phone: profile?.phone, photo: profile?.photo, student, faculty
  };
}

export async function login(role, email, password, remember) {
  const data = await apiClient('Auth/login', {
    method: 'POST', anonymous: true, body: { email: email.trim(), password }
  });
  if (!data?.token || !(Date.parse(data.expiresAt) > Date.now())) throw new Error('Invalid or expired session.');
  if (data.role !== role) throw new Error('Choose the role assigned to your account.');
  const user = await loadUser(data.token);
  if (user.role !== data.role) throw new Error('Your role changed. Please log in again.');
  for (const [key, value] of Object.entries({ ums_remember: user.email, ums_remember_role: user.role })) {
    if (remember) localStorage.setItem(key, value);
    else localStorage.removeItem(key);
  }
  setSession({ token: data.token, expiresAt: data.expiresAt, user });
  return user;
}