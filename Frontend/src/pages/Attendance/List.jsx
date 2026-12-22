import { useCallback, useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../../AuthContext';
import DataTable from '../../components/DataTable';
import enrollmentService from '../../services/enrollmentService';
import { historyFor, summary } from '../../services/attendanceService';
import { optionText } from '../management';
import './Attendance.css';

const subject = { key: 'subjectName', label: 'Subject' };
const historyColumns = [
  { key: 'attendanceDate', label: 'Date', render: row => row.attendanceDate.slice(0, 10) }, subject,
  { key: 'isPresent', label: 'Status', render: row =>
    <span className={row.isPresent ? 'text-success' : 'text-danger'}>{row.isPresent ? 'Present' : 'Absent'}</span> }
];

function History({ initial }) {
  const [id, setId] = useState(String(initial || ''));
  const [rows, setRows] = useState(null);
  const [error, setError] = useState('');
  const load = useCallback((params, signal) => historyFor(id, params, signal), [id]);
  useEffect(() => {
    const controller = new AbortController();
    enrollmentService.options(controller.signal).then(result => {
      if (controller.signal.aborted) return;
      setRows(result);
      if (!initial && result.length) setId(String(result[0].enrollmentId));
    }).catch(err => { if (!controller.signal.aborted) setError(err.message); });
    return () => controller.abort();
  }, [initial]);
  if (error) return <div className="alert alert-danger" role="alert">{error}</div>;
  return <>
    <label className="form-label" htmlFor="enrollment">Enrollment</label>
    <select className="form-select mb-3" id="enrollment" value={id} onChange={e => setId(e.target.value)}>
      {!rows?.length && <option value="">{rows ? 'No enrollments' : 'Loading...'}</option>}
      {rows?.map(row => <option key={row.enrollmentId} value={row.enrollmentId}>{optionText.enrollment(row)}</option>)}
    </select>
    {id && <DataTable key={id} rowKey="attendanceLogId" columns={historyColumns} load={load} defaultSort="attendanceDate" />}
  </>;
}

export default function List() {
  const { user } = useAuth();
  const [history, setHistory] = useState(null);
  const columns = [
    { key: 'studentName', label: 'Student' }, subject,
    { key: 'presentLectures', label: 'Present' }, { key: 'totalLectures', label: 'Total' },
    { key: 'percentage', label: 'Attendance', sortable: false, render: row => {
      if (!row.totalLectures) return '-';
      const pct = 100 * row.presentLectures / row.totalLectures;
      return <span className={pct < 75 ? 'text-danger fw-bold' : ''}>{pct.toFixed(2)}%</span>;
    } },
    { key: 'history', label: 'History', sortable: false, render: row =>
      <button className="btn btn-sm btn-outline-primary" onClick={() => setHistory(row.enrollmentId)}>View history</button> }
  ];
  return <div className="container-fluid p-0">
    <div className="d-flex align-items-center justify-content-between mb-4 gap-2">
      <h3 className="fw-bold mb-0">{user.role === 'Student' ? 'My Attendance' : 'Attendance'}</h3>
      {['Admin', 'Faculty'].includes(user.role) && <Link className="btn btn-primary btn-sm" to="/attendance/take">Take Attendance</Link>}
    </div>
    <div className="btn-group mb-3">
      <button className={'btn btn-sm ' + (history === null ? 'btn-primary' : 'btn-outline-primary')} onClick={() => setHistory(null)}>Summary</button>
      <button className={'btn btn-sm ' + (history !== null ? 'btn-primary' : 'btn-outline-primary')} onClick={() => setHistory('')}>History</button>
    </div>
    {history === null ? <DataTable rowKey="attendanceId" load={summary} defaultSort="studentName" columns={columns} /> :
      <History key={history} initial={history} />}
  </div>;
}
