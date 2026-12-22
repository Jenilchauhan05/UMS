import { useState } from 'react';
import DataTable from '../components/DataTable';
import FormModal from '../components/FormModal';
import { useToast } from '../components/ToastProvider';
import requests from '../services/serviceRequestService';

const types = ['Bonafide Certificate', 'Transcript', 'ID Card Reissue', 'NOC', 'Other'];
const colors = { Pending: 'warning text-dark', Approved: 'primary', Rejected: 'danger', Completed: 'success' };

function Select({ label, options, value, update }) {
  return <select className="form-select w-auto" aria-label={label} value={value || ''}
    onChange={e => update(e.target.value)}>
    <option value="">All {label}</option>
    {options.map(value => <option key={value}>{value}</option>)}
  </select>;
}

export default function ServiceRequests({ admin = false }) {
  const toast = useToast();
  const [editing, edit] = useState(null);
  const [refresh, reload] = useState(0);
  const columns = [
    { key: 'requestId', label: 'ID' },
    ...(admin ? [{ key: 'studentName', label: 'Student', render: row => <>{row.studentName}
      <small className="d-block text-secondary text-break">{row.studentId}</small></> }] : []),
    { key: 'requestType', label: 'Request' },
    { key: 'createdAt', label: 'Submitted', render: row => new Date(row.createdAt).toLocaleDateString() },
    { key: 'reason', label: 'Reason', sortable: false, render: row => <div className="text-break">{row.reason}</div> },
    { key: 'status', label: 'Status', render: row =>
      <span className={'badge rounded-pill bg-' + colors[row.status]}>{row.status}</span> },
    { key: 'remarks', label: 'Remarks', sortable: false, render: row => <div className="text-break">
      {row.remarks || '—'}{row.reviewedAt && <small className="d-block">{new Date(row.reviewedAt).toLocaleDateString()}</small>}
    </div> }
  ];
  if (admin) columns.push({ key: 'action', label: 'Action', sortable: false, render: row =>
    ['Pending', 'Approved'].includes(row.status) ?
      <button className="btn btn-sm btn-outline-primary" onClick={() => edit(row)}>Review</button> : 'Closed' });

  async function save(form) {
    const body = Object.fromEntries(form);
    if (admin) await requests.review(editing.requestId, body);
    else await requests.create(body);
    reload(n => n + 1);
    toast(admin ? 'Review saved.' : 'Request submitted.');
  }

  return <>
    <div className="d-flex justify-content-between align-items-center flex-wrap mb-4">
      <h3 className="fw-bold">{admin ? 'Service Requests' : 'My Requests'}</h3>
      {!admin && <button className="btn btn-primary" onClick={() => edit({})}>New request</button>}
    </div>
    <DataTable columns={columns} rowKey="requestId" load={admin ? requests.list : requests.mine} refresh={refresh}
      toolbar={(q, update) => <>
        <Select label="request types" options={types} value={q.requestType} update={requestType => update({ requestType })} />
        <Select label="statuses" options={Object.keys(colors)} value={q.status} update={status => update({ status })} />
      </>} />
    {editing && <FormModal show title={admin ? 'Review request #' + editing.requestId : 'New service request'}
      onClose={() => edit(null)} onSave={save} saveLabel={admin ? 'Save review' : 'Submit request'}>
      {errors => admin ? <>
        <strong>{editing.studentName} · {editing.requestType}</strong>
        <p className="text-break">{editing.reason}</p>
        <label htmlFor="status" className="form-label">New status</label>
        <select name="status" id="status" className="form-select" required defaultValue="">
          <option value="">Choose status</option>
          {editing.status === 'Pending' && <option>Approved</option>}
          <option>Rejected</option><option>Completed</option>
        </select>
        <div className="text-danger small">{errors.status}</div>
        <label htmlFor="remarks" className="form-label mt-3">Remarks visible to student</label>
        <textarea name="remarks" id="remarks" className="form-control" rows={3} defaultValue={editing.remarks || ''} />
        <div className="text-danger small">{errors.remarks}</div>
      </> : <>
        <label htmlFor="requestType" className="form-label">Request type</label>
        <select name="requestType" id="requestType" className="form-select" required defaultValue="">
          <option value="">Choose a service</option>
          {types.map(t => <option key={t}>{t}</option>)}
        </select>
        <div className="text-danger small">{errors.requestType}</div>
        <label htmlFor="reason" className="form-label mt-3">Reason (up to 500 characters)</label>
        <textarea name="reason" id="reason" className="form-control" rows={4} required maxLength={500} />
        <div className="text-danger small">{errors.reason}</div>
      </>}
    </FormModal>}
  </>;
}
