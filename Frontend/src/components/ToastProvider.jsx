import { createContext, useContext, useEffect, useState } from 'react';

const ToastContext = createContext(null);
export const useToast = () => useContext(ToastContext);

export default function ToastProvider({ children }) {
  const [notice, setNotice] = useState(null);
  useEffect(() => {
    if (!notice) return;
    const timer = setTimeout(() => setNotice(null), 4500);
    return () => clearTimeout(timer);
  }, [notice]);
  return <ToastContext.Provider value={(message, type = 'success') => setNotice({ message, type })}>
    {children}
    <div className="toast-container position-fixed top-0 end-0 p-3" aria-live="polite">
      {notice && <div role="alert" className={'alert shadow alert-dismissible alert-' + notice.type}>
        {notice.message}
        <button type="button" className="btn-close" aria-label="Dismiss" onClick={() => setNotice(null)} />
      </div>}
    </div>
  </ToastContext.Provider>;
}