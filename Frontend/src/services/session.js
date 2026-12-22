let activeUser = null;
const key = 'ums_session_v1';
export const roles = ['Admin', 'Faculty', 'Student'];
export const dashboardFor = role => roles.includes(role) ? '/dashboard/' + role.toLowerCase() : '/login';

export function readSession() {
  try {
    const auth = JSON.parse(sessionStorage.getItem(key));
    if (auth?.token && Date.parse(auth.expiresAt) > Date.now()) return { ...auth, user: activeUser };
  } catch { /* A corrupt session requires a fresh login. */ }
  sessionStorage.removeItem(key);
  return null;
}

export function setSession(auth) {
  activeUser = auth?.user ?? null;
  if (auth) sessionStorage.setItem(key, JSON.stringify({ token: auth.token, expiresAt: auth.expiresAt }));
  else sessionStorage.removeItem(key);
  window.dispatchEvent(new Event('ums-session'));
}
export const currentUser = () => readSession()?.user ?? null;
export const logout = () => setSession(null);
