import { useEffect, useState } from 'react';
import FormModal from './FormModal';
import RegistrationBadge from './RegistrationBadge';
import { useToast } from './ToastProvider';
import registration from '../services/semesterRegistrationService';

export default function TermRegistration() {
  const toast = useToast();
  const [year, setYear] = useState('');
  const [result, setResult] = useState(null);
  const [show, setShow] = useState(false);
  const [refresh, reload] = useState(0);
  useEffect(() => {
    const controller = new AbortController();
    const { signal } = controller;
    const timer = setTimeout(async () => {
      try {
        const data = await registration.status(year.trim(), signal);
        if (!signal.aborted) setResult({ data, year, refresh });
      } catch (err) {
        if (!signal.aborted) setResult({ error: err.message, year, refresh });
      }
    }, year ? 300 : 0);
    return () => { clearTimeout(timer); controller.abort(); };
  }, [year, refresh]);

  const data = result?.data;
  const next = data?.nextSemester;
  const target = year.trim() || data?.currentAcademicYear || '';
  const ready = result?.year === year && result?.refresh === refresh;
  const request = next && data.registrations.find(r => r.semesterId === next.semesterId && r.academicYear === target);
  const latest = data?.registrations[0];

  async function save() {
    await registration.create(next.semesterId, target);
    toast('Registration request submitted.');
    reload(n => n + 1);
  }

  return <section className="card border-0 shadow-sm rounded-lg p-4 bg-secondary mb-4">
    <div className="d-flex flex-wrap align-items-center gap-2 mb-2">
      <h5 className="fw-bold m-0 text-primary-text">Term Registration{next && ' for Semester ' + next.semesterNumber}</h5>
      {ready && next && <RegistrationBadge status={request?.status} />}
    </div>
    {result?.error ? <div role="alert">{result.error}
      <button className="btn btn-link" onClick={() => reload(n => n + 1)}>Retry</button></div> :
      !data ? <span>Checking registration…</span> : <>
        {!next ? <p className="mb-0">{data.currentSemester ? 'No next semester is currently available.' :
          'An active enrollment is required to register.'}</p> :
          <div className="d-flex flex-wrap gap-3 align-items-end">
            <div>
              <label className="form-label" htmlFor="term-year">Academic year</label>
              <input id="term-year" className="form-control" maxLength={9} placeholder={data.currentAcademicYear}
                value={year} onChange={e => setYear(e.target.value)} />
            </div>
            <button className="btn btn-primary" disabled={!ready || !data.canRegister}
              onClick={() => setShow(true)}>Click to Register</button>
            {ready && !data.canRegister && !request && <span>Already enrolled for this year.</span>}
          </div>}
        {request?.remarks && <p className="mt-2 mb-0 text-break">{request.remarks}</p>}
        {latest && latest !== request && <div className="mt-3 small">
          Latest request · {latest.semesterName} · {latest.academicYear} <RegistrationBadge status={latest.status} />
          {latest.remarks && <div className="text-break">{latest.remarks}</div>}
        </div>}
      </>}
    {show && next && <FormModal show size="sm" title="Confirm registration" saveLabel="Submit request"
      onClose={() => setShow(false)} onSave={save}>
      {errors => <>
        <p>Request registration for <strong>{next.semesterName}</strong>?</p>
        <label className="form-label" htmlFor="confirm-year">Academic year</label>
        <input className="form-control" id="confirm-year" value={target} readOnly />
        <div className="text-danger small">{errors.academicYear || errors.semesterId}</div>
      </>}
    </FormModal>}
  </section>;
}
