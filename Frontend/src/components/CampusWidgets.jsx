import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import announcements from '../services/announcementService';
import timetable from '../services/timetableService';
import { useAuth } from '../AuthContext';
import Spinner from './Spinner';

const days = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday'];
const types = ['Notification', 'Circular', 'Announcement'];

function useFeed(type) {
  const [state, setState] = useState({});
  useEffect(() => {
    const controller = new AbortController();
    const { signal } = controller;
    const request = type ? announcements.latest(type, signal) : timetable.mine(signal);
    request.then(data => {
      if (!signal.aborted) setState({ type, data });
    }).catch(error => {
      if (!signal.aborted) setState({ type, error: error.message });
    });
    return () => controller.abort();
  }, [type]);
  return state.type === type ? state : {};
}

export function AnnouncementTabs() {
  const [type, select] = useState(types[0]);
  const { data, error } = useFeed(type);
  return <section className="card border-0 shadow-sm p-3 mb-4">
    <div className="nav nav-tabs mb-3">{types.map(name =>
      <button key={name} className={'nav-link' + (name === type ? ' active' : '')}
        aria-pressed={name === type} onClick={() => select(name)}>{name}</button>)}</div>
    {error ? <div role="alert" className="text-danger">{error}</div> : !data ? <Spinner /> :
      !data.length ? <div className="text-secondary">No notification to display.</div> :
      data.map(item => <article key={item.announcementId} className="border-bottom py-2 text-break">
        <strong>{item.title}</strong>
        <small className="text-secondary d-block">{new Date(item.createdAt).toLocaleString()}</small>
        <p className="mb-1" style={{ whiteSpace: 'pre-wrap' }}>{item.message}</p>
      </article>)}
  </section>;
}

function Classes({ slots }) {
  return slots.length ? slots.map(slot =>
    <div className="d-flex flex-wrap align-items-center gap-3 py-2" key={slot.timetableId}>
      <span className="badge bg-primary">{slot.startTime.slice(0,5)} – {slot.endTime.slice(0,5)}</span>
      <div><strong>{slot.subjectName}</strong><div className="text-secondary small">
        {slot.facultyName} &middot; Room {slot.room} &middot; Division {slot.division}
      </div></div>
    </div>) : <span className="text-secondary">No classes scheduled.</span>;
}

export function TodayClasses() {
  const { data, error } = useFeed();
  const today = new Date().getDay() || 7;
  return <section className="card border-0 shadow-sm p-3 mb-4">
    <div className="d-flex justify-content-between flex-wrap mb-2">
      <h5 className="fw-bold">Today's classes</h5><Link to="/my-timetable">View week</Link>
    </div>
    {error ? <div role="alert">{error}</div> : !data ? <Spinner /> :
      <Classes slots={data.find(d => d.dayOfWeek === today)?.slots ?? []} />}
  </section>;
}

export function MyTimetable() {
  const { user } = useAuth();
  const student = user?.student;
  const term = [student?.courseName, student?.semesterName,
    student?.division && 'Division ' + student.division].filter(Boolean).join(' / ');
  const { data, error } = useFeed();
  return <>
    <h3 className="fw-bold mb-2">My Timetable</h3>
    {user?.role === 'Student' && <p className="text-secondary mb-3">
      {term || 'No active enrollment found. Check your profile or contact the administrator.'}
    </p>}
    {error ? <div className="alert alert-danger">{error}</div> : !data ? <Spinner /> :
      <div className="card border-0 shadow-sm table-responsive">
        <table className="table custom-table weekly-timetable align-middle mb-0">
          <thead><tr><th>Day</th><th>Classes</th></tr></thead>
          <tbody>{data.map(day => <tr key={day.dayOfWeek}>
            <th scope="row">{days[day.dayOfWeek - 1]}</th><td><Classes slots={day.slots} /></td>
          </tr>)}</tbody>
        </table>
      </div>}
  </>;
}
