import { useEffect, useState } from 'react';
import DataTable from '../components/DataTable';
import FormModal from '../components/FormModal';
import RegistrationBadge from '../components/RegistrationBadge';
import { useToast } from '../components/ToastProvider';
import semesters from '../services/semesterService';
import registration from '../services/semesterRegistrationService';

export default function SemesterRegistrations() {
  const toast = useToast();
  const [terms, setTerms] = useState([]);
  const [review, setReview] = useState(null);
  const [refresh, reload] = useState(0);
  const [termError, setTermError] = useState(null);
  useEffect(() => {
    const controller = new AbortController();
    const { signal } = controller;
    semesters.options(signal).then(rows => {
      if (!signal.aborted) setTerms(rows);
    }).catch(err => { if (!signal.aborted) setTermError(err.message); });
    return () => controller.abort();
  }, []);

  const approving = review?.status === 'Approved';
  async function save(form) {
    const { row, status } = review;
    await registration.review(row.registrationId, {
      status, division: form.get('division'), remarks: form.get('remarks')
    });
    toast('Registration ' + status.toLowerCase() + '.');
    reload(n => n + 1);
  }

  const columns = [
    { key: 'studentName', label: 'Student', render: r => <>{r.studentName}<small className="d-block">Request #{r.registrationId}</small></> },
    { key: 'semesterName', label: 'Semester', render: r => <>{r.semesterName} ({r.semesterId})</> },
    { key: 'academicYear', label: 'Academic year' },
    { key: 'requestedAt', label: 'Requested', render: r => new Date(r.requestedAt).toLocaleDateString() },
    { key: 'status', label: 'Status', render: r => <RegistrationBadge status={r.status} /> },
    { key: 'review', label: 'Review', sortable: false, render: row => row.status === 'Pending' ?
      <div className="d-flex gap-2">
        <button className="btn btn-sm btn-outline-success" onClick={() => setReview({ row, status: 'Approved' })}>Approve</button>
        <button className="btn btn-sm btn-outline-danger" onClick={() => setReview({ row, status: 'Rejected' })}>Reject</button>
      </div> : <div className="text-break small">{new Date(row.reviewedAt).toLocaleDateString()}
        {row.remarks && <div>{row.remarks}</div>}</div> }
  ];

  return <>
    <h3 className="fw-bold mb-4">Semester Registrations</h3>
    {termError && <div className="alert alert-danger">{termError}</div>}
    <DataTable columns={columns} rowKey="registrationId" load={registration.list} refresh={refresh}
      empty="No matching registrations." toolbar={(q, update) => <>
        <select className="form-select w-auto" aria-label="Status" value={q.status || ''}
          onChange={e => update({ status: e.target.value })}>
          <option value="">All statuses</option>
          {['Pending', 'Approved', 'Rejected'].map(s => <option key={s}>{s}</option>)}
        </select>
        <select className="form-select w-auto" aria-label="Semester" value={q.semesterId || ''}
          onChange={e => update({ semesterId: e.target.value })}>
          <option value="">All semesters</option>
          {terms.map(t => <option key={t.semesterId} value={t.semesterId}>{t.semesterName} ({t.semesterId})</option>)}
        </select>
        <input className="form-control w-auto" aria-label="Academic year" placeholder="Academic year"
          maxLength={9} value={q.academicYear || ''} onChange={e => update({ academicYear: e.target.value })} />
      </>} />
    {review && <FormModal show title={approving ? 'Approve registration' : 'Reject registration'}
      saveLabel={approving ? 'Approve' : 'Reject'} onClose={() => setReview(null)} onSave={save}>
      {errors => <>
        <p>{review.row.studentName} · {review.row.semesterName} · {review.row.academicYear}</p>
        {approving && <div className="mb-3">
          <label htmlFor="division" className="form-label">Division</label>
          <input id="division" name="division" required maxLength={5} className="form-control" />
          <div className="small text-danger">{errors.division}</div>
          <small>New enrollments receive the next roll number. Existing enrollments stay unchanged.</small>
        </div>}
        <label htmlFor="remarks" className="form-label">{approving ? 'Remarks (optional)' : 'Reason for rejection'}</label>
        <textarea className="form-control" id="remarks" name="remarks" required={!approving} maxLength={1000} />
        <div className="small text-danger">{errors.remarks}</div>
      </>}
    </FormModal>}
  </>;
}
