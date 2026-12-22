import { useEffect, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../../AuthContext';
import { useToast } from '../../components/ToastProvider';
import Spinner from '../../components/Spinner';
import enrollmentService from '../../services/enrollmentService';
import semesterService from '../../services/semesterService';
import subjectService from '../../services/subjectService';
import facultyService from '../../services/facultyService';
import { localDate, markAttendance } from '../../services/attendanceService';
import { optionText } from '../management';
import './Attendance.css';

export default function Take() {
  const { user } = useAuth();
  const toast = useToast();
  const navigate = useNavigate();
  const [data, setData] = useState(null);
  const [semester, setSemester] = useState('');
  const [subject, setSubject] = useState('');
  const [date, setDate] = useState(() => localDate());
  const [present, setPresent] = useState(new Set());
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState('');

  useEffect(() => {
    const controller = new AbortController();
    const { signal } = controller;
    Promise.all([semesterService.options(signal), subjectService.options(signal), enrollmentService.options(signal),
      user.role === 'Faculty' ? facultyService.options(signal) : null])
      .then(([semesters, subjects, enrollments, faculty]) => {
        if (!signal.aborted) setData({
          semesters: semesters.filter(s => !faculty || faculty.some(f => f.semesterId === s.semesterId)),
          subjects, enrollments
        });
      }).catch(err => { if (!signal.aborted) setError(err.message); });
    return () => controller.abort();
  }, [user.role]);

  if (!data) return error ? <div role="alert" className="alert alert-danger">{error}</div> : <Spinner />;
  const students = data.enrollments.filter(r => r.semesterId === semester && r.status)
    .sort((a, b) => a.division.localeCompare(b.division) || a.rollNo - b.rollNo);
  const subjects = data.subjects.filter(s => s.semesterId === semester);
  function reset() {
    setPresent(new Set());
    setError('');
  }
  function toggle(id) {
    const next = new Set(present);
    if (next.has(id)) next.delete(id);
    else next.add(id);
    setPresent(next);
  }
  async function submit(event) {
    event.preventDefault();
    if (busy || !students.length || !subject || !date) return;
    setBusy(true);
    setError('');
    try {
      await markAttendance(subject, date, students, present);
      toast('Attendance submitted. Existing entries were kept.');
      navigate('/attendance');
    } catch (err) {
      setError(err.message);
      setBusy(false);
    }
  }
  return <div className="container-fluid p-0">
    <h3 className="fw-bold mb-4">Take Attendance</h3>
    <form className="card border-0 shadow-sm p-3" onSubmit={submit}>
      <fieldset disabled={busy}>
        <div className="row g-3 mb-3">
          <div className="col-md-4"><label htmlFor="semester" className="form-label">Semester</label>
            <select id="semester" required className="form-select" value={semester}
              onChange={e => { setSemester(e.target.value); setSubject(''); reset(); }}>
              <option value="">{data.semesters.length ? 'Select semester' : 'No assigned semester'}</option>
              {data.semesters.map(s => <option key={s.semesterId} value={s.semesterId}>{optionText.semester(s)}</option>)}
            </select></div>
          <div className="col-md-4"><label htmlFor="subject" className="form-label">Subject</label>
            <select id="subject" required className="form-select" disabled={!semester} value={subject}
              onChange={e => { setSubject(e.target.value); reset(); }}>
              <option value="">{semester && !subjects.length ? 'No subjects' : 'Select subject'}</option>
              {subjects.map(s => <option key={s.subjectId} value={s.subjectId}>{optionText.subject(s)}</option>)}
            </select></div>
          <div className="col-md-4"><label htmlFor="date" className="form-label">Date</label>
            <input id="date" type="date" required className="form-control" value={date}
              onChange={e => { setDate(e.target.value); reset(); }} /></div>
        </div>
        {semester && !students.length && <p>No active enrollments in this semester.</p>}
        {subject && students.length > 0 && <>
          <div className="d-flex align-items-center justify-content-between gap-2 mb-2">
            <span>{present.size} present, {students.length - present.size} absent</span>
            <button type="button" className="btn btn-sm btn-outline-primary"
              onClick={() => setPresent(new Set(students.map(r => r.enrollmentId)))}>Mark all present</button>
          </div>
          <div className="table-responsive"><table className="table custom-table table-hover align-middle">
            <thead><tr><th>Year</th><th>Division</th><th>Roll no.</th><th>Student</th><th>Status</th></tr></thead>
            <tbody>{students.map(r => <tr key={r.enrollmentId}>
              <td>{r.academicYear}</td><td>{r.division}</td><td>{r.rollNo}</td><td>{r.studentName}</td>
              <td><label><input type="checkbox" className="form-check-input me-2" checked={present.has(r.enrollmentId)}
                onChange={() => toggle(r.enrollmentId)} />{present.has(r.enrollmentId) ? 'Present' : 'Absent'}</label></td>
            </tr>)}</tbody>
          </table></div>
          <p className="small text-secondary">Existing attendance for this subject and date will stay unchanged.</p>
        </>}
        {error && <div className="alert alert-danger" role="alert">{error}</div>}
        <div className="d-flex justify-content-end gap-2">
          {!busy && <Link className="btn btn-outline-secondary" to="/attendance">Cancel</Link>}
          <button className="btn btn-primary" disabled={!students.length || !subject || !date}>{busy ? 'Submitting...' : 'Submit attendance'}</button>
        </div>
      </fieldset>
    </form>
  </div>;
}
