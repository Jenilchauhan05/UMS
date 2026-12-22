import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { pendingActions } from '../services/adminInsightsService';
import fees from '../services/feeService';

function Cards({ load, children }) {
  const [state, setState] = useState({});
  const [attempt, retry] = useState(0);
  useEffect(() => {
    const controller = new AbortController();
    const { signal } = controller;
    load(signal).then(data => {
      if (!signal.aborted) setState({ data });
    }).catch(error => {
      if (!signal.aborted) setState({ error: error.message });
    });
    return () => controller.abort();
  }, [load, attempt]);

  if (state.error) return <div role="alert" className="alert alert-warning">
    {state.error} <button className="btn btn-link" onClick={() => { setState({}); retry(n => n + 1); }}>Retry</button>
  </div>;
  if (!state.data) return <div role="status" className="mb-3 text-secondary">Loading summary...</div>;
  return children(state.data);
}

function Card({ to, title, value, hint }) {
  return <Link to={to} className="card border-0 shadow-sm rounded-lg bg-secondary text-decoration-none h-100 p-3">
    <div className="d-flex justify-content-between align-items-center gap-2 flex-wrap">
      <span className="fw-semibold text-primary-text">{title}</span>
      <strong className="fs-4 text-primary">{value}</strong>
    </div>
    <span className="small text-secondary">{hint} &rarr;</span>
  </Link>;
}

export function PendingActions() {
  return <Cards load={pendingActions}>{data =>
    <section aria-label="Pending actions" className="row g-3 mb-4">
      <div className="col-md-6"><Card title="Pending registrations" value={data.pendingRegistrations}
        to="/semester-registrations" hint="Review registrations" /></div>
      <div className="col-md-6"><Card title="Pending service requests" value={data.pendingServiceRequests}
        to="/service-requests" hint="Review requests" /></div>
    </section>}
  </Cards>;
}

export function FeeDue() {
  return <Cards load={fees.mine}>{({ fees: rows }) => {
    const open = rows.filter(f => f.due > 0);
    const total = open.reduce((sum, f) => sum + Math.round(f.due * 100), 0) / 100;
    const late = open.filter(f => f.status === 'Overdue').length;
    const hint = late ? late + ' overdue' : open.length ? 'Next due ' + open.map(f => f.dueDate).sort()[0] : 'No outstanding fees';
    return <section className="mb-4">
      <Card to="/my-fees" title="Fees due" hint={hint + ' / View fees'}
        value={total.toLocaleString('en-IN', { style: 'currency', currency: 'INR' })} />
    </section>;
  }}</Cards>;
}
