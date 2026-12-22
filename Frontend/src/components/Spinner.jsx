export default function Spinner({ label = 'Loading…' }) {
  return <div className="d-flex align-items-center justify-content-center gap-2 p-4" role="status">
    <span className="spinner-border spinner-border-sm text-primary" aria-hidden="true" />{label}
  </div>;
}
