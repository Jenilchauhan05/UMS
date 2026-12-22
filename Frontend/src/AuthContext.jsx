import { createContext, useContext, useEffect, useState } from 'react';
import { login, loadUser } from './services/authService';
import { logout, readSession, setSession } from './services/session';
import Spinner from './components/Spinner';

export const AuthContext = createContext(null);
export const useAuth = () => useContext(AuthContext);

export function AuthProvider({ children }) {
  const [session, setCurrent] = useState(null);
  const [checking, setChecking] = useState(true);
  useEffect(() => {
    let active = true;
    const sync = () => {
      setCurrent(readSession());
      setChecking(false);
    };
    window.addEventListener('ums-session', sync);
    const saved = readSession();
    if (!saved) sync();
    else {
      const stillCurrent = () => active && saved.token === readSession()?.token;
      loadUser(saved.token).then(user => {
        if (stillCurrent()) setSession({ ...saved, user });
      }).catch(() => { if (stillCurrent()) logout(); })
        .finally(() => { if (active) setChecking(false); });
    }
    return () => {
      active = false;
      window.removeEventListener('ums-session', sync);
    };
  }, []);

  useEffect(() => {
    if (!session) return;
    const check = () => { if (!readSession()) logout(); };
    const timer = setTimeout(check, Math.max(0, Date.parse(session.expiresAt) - Date.now() + 1));
    window.addEventListener('focus', check);
    return () => { clearTimeout(timer); window.removeEventListener('focus', check); };
  }, [session]);

  if (checking) return <Spinner />;
  return <AuthContext.Provider value={{ user: session?.user, login, logout }}>{children}</AuthContext.Provider>;
}
