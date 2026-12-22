import Modal from './Modal/Modal';
import { fieldErrors } from '../services/apiClient';
import { useState } from 'react';

export default function FormModal({ show, title, onClose, onSave, children, size, saveLabel = 'Save' }) {
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState(null);
  const close = () => { if (!saving) { setError(null); onClose(); } };
  async function submit(event) {
    event.preventDefault();
    if (saving) return;
    setError(null);
    setSaving(true);
    try {
      await onSave(new FormData(event.currentTarget));
      onClose();
    } catch (err) {
      setError(err);
    } finally {
      setSaving(false);
    }
  }
  return <Modal show={show} title={title} onClose={close} size={size}>
    <form onSubmit={submit}>
      {error && <div className="alert alert-danger" role="alert">{error.message}</div>}
      <fieldset disabled={saving}>{typeof children === 'function' ? children(fieldErrors(error?.errors)) : children}</fieldset>
      <div className="d-flex justify-content-end gap-2 mt-3">
        <button type="button" className="btn btn-outline-secondary" disabled={saving} onClick={close}>Cancel</button>
        <button type="submit" className="btn btn-primary" disabled={saving}>{saving ? 'Saving…' : saveLabel}</button>
      </div>
    </form>
  </Modal>;
}