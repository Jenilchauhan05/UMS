import { useEffect, useState } from 'react';
import DataTable from '../components/DataTable';
import { useToast } from '../components/ToastProvider';
import { fieldErrors } from '../services/apiClient';
import feedback from '../services/feedbackService';

const subject = { key: 'subjectName', label: 'Subject' };
const instructor = { key: 'facultyName', label: 'Faculty' };
const ratings = [1, 2, 3, 4, 5];
const details = [
  subject, instructor, { key: 'semesterId', label: 'Semester' },
  { key: 'rating', label: 'Rating', render: r => r.rating + ' / 5' },
  { key: 'comment', label: 'Comment', sortable: false, render: r => <div className="text-break">{r.comment || '—'}</div> },
  { key: 'createdAt', label: 'Submitted', render: r => new Date(r.createdAt).toLocaleDateString() }
];

export function GiveFeedback() {
  const toast = useToast();
  const [pairs, setPairs] = useState(null);
  const [subjectId, chooseSubject] = useState('');
  const [facultyId, chooseFaculty] = useState('');
  const [rating, rate] = useState(0);
  const [comment, setComment] = useState('');
  const [error, setError] = useState(null);
  const [saving, setSaving] = useState(false);
  const [refresh, reload] = useState(0);
  const errors = fieldErrors(error?.errors);
  useEffect(() => {
    const controller = new AbortController();
    const { signal } = controller;
    feedback.options(signal).then(rows => {
      if (!signal.aborted) setPairs(rows);
    }).catch(err => { if (!signal.aborted) setError(err); });
    return () => controller.abort();
  }, [refresh]);

  const subjects = [...new Map((pairs || []).map(p => [p.subjectId, p.subjectName]))];
  const teachers = pairs?.filter(p => p.subjectId === subjectId) || [];
  async function submit(event) {
    event.preventDefault();
    if (saving) return;
    setError(null);
    setSaving(true);
    try {
      const semesterId = teachers.find(p => p.facultyId === facultyId)?.semesterId;
      await feedback.create({ subjectId, facultyId, semesterId, rating, comment: comment.trim() || null });
      chooseSubject('');
      chooseFaculty('');
      setComment('');
      rate(0);
      reload(n => n + 1);
      toast('Feedback submitted.');
    } catch (err) { setError(err); }
    finally { setSaving(false); }
  }

  return <>
    <h3 className="fw-bold mb-4">Give Feedback</h3>
    <form className="card border-0 shadow-sm p-4 mb-4" onSubmit={submit}>
      {error && <div className="alert alert-danger" role="alert">{error.message}
        {!pairs && <button type="button" className="btn btn-link" onClick={() => { setError(null); reload(n => n + 1); }}>Retry</button>}
      </div>}
      {!pairs ? !error && 'Loading subjects…' : !pairs.length ? 'No eligible subjects or faculty for your current enrollment.' :
        <fieldset disabled={saving}>
          <div className="row g-3">
            <div className="col-md-6">
              <label htmlFor="subject" className="form-label">Subject</label>
              <select id="subject" className="form-select" required value={subjectId}
                onChange={e => { chooseSubject(e.target.value); chooseFaculty(''); }}>
                <option value="">Select subject</option>
                {subjects.map(([id, name]) => <option key={id} value={id}>{name}</option>)}
              </select>
              <div className="small text-danger">{errors.subjectId || errors.semesterId}</div>
            </div>
            <div className="col-md-6">
              <label htmlFor="faculty" className="form-label">Faculty</label>
              <select id="faculty" className="form-select" required disabled={!subjectId} value={facultyId}
                onChange={e => chooseFaculty(e.target.value)}>
                <option value="">Select faculty</option>
                {teachers.map(p => <option key={p.facultyId} value={p.facultyId}>{p.facultyName}</option>)}
              </select>
              <div className="small text-danger">{errors.facultyId}</div>
            </div>
          </div>
          <fieldset className="mt-3">
            <legend className="fs-6 mb-0">Rating</legend>
            {ratings.map(n => <span key={n}>
              <input type="radio" className="btn-check" id={'star-' + n} name="rating" required
                value={n} checked={rating === n} onChange={() => rate(n)} aria-label={n + ' out of 5'} />
              <label htmlFor={'star-' + n} className={'btn fs-3 px-1 py-0 border-0 ' + (rating >= n ? 'text-warning' : 'text-secondary')}>
                {rating >= n ? '★' : '☆'}
              </label>
            </span>)}
            <span className="small ms-2">{rating ? rating + ' / 5' : 'Select 1–5 stars'}</span>
            <div className="small text-danger">{errors.rating}</div>
          </fieldset>
          <label htmlFor="comment" className="form-label mt-3">Comment (optional)</label>
          <textarea id="comment" className="form-control" rows={3} maxLength={500} value={comment}
            onChange={e => setComment(e.target.value)} />
          <div className="small text-danger">{errors.comment}</div>
          <p className="small text-secondary mt-2">Faculty see comments and overall ratings without your name.
            Admins can see who submitted feedback. Leave personal details out of your comment.</p>
          <button className="btn btn-primary" disabled={saving}>{saving ? 'Submitting…' : 'Submit feedback'}</button>
        </fieldset>}
    </form>
    <h5 className="fw-bold mb-3">My submissions</h5>
    <DataTable columns={details} rowKey="feedbackId" load={feedback.mine} refresh={refresh} />
  </>;
}

const summaryColumns = [
  subject, { key: 'averageRating', label: 'Average rating', render: r => r.averageRating.toFixed(2) + ' / 5' },
  { key: 'count', label: 'Responses' }
];
async function adminSummary(params, signal) {
  const data = await feedback.summary(params, signal);
  return { ...data, items: data.items.map(r => ({ ...r, pair: JSON.stringify([r.facultyId, r.subjectId]) })) };
}

export function AdminFeedback() {
  return <>
    <h3 className="fw-bold mb-4">Feedback</h3>
    <h5 className="fw-bold mb-3">Ratings by faculty and subject</h5>
    <DataTable columns={[instructor, ...summaryColumns]} rowKey="pair" load={adminSummary} />
    <h5 className="fw-bold mt-4 mb-3">Individual submissions</h5>
    <DataTable columns={[{ key: 'studentName', label: 'Student' }, ...details]} rowKey="feedbackId"
      load={feedback.list} toolbar={(query, update) =>
        <select className="form-select w-auto" aria-label="Rating" value={query.rating || ''}
          onChange={e => update({ rating: e.target.value })}>
          <option value="">All ratings</option>
          {ratings.map(n => <option key={n} value={n}>{n} / 5</option>)}
        </select>} />
  </>;
}

export function MyFeedback() {
  const comments = { key: 'comments', label: 'Anonymous comments', sortable: false, render: row =>
    row.comments.length ? <details><summary>{row.comments.length} comments</summary>
      <ul className="text-break mt-2">{row.comments.map((note, i) => <li key={i}>{note}</li>)}</ul>
    </details> : 'No comments' };
  return <>
    <h3 className="fw-bold mb-4">My Feedback</h3>
    <DataTable columns={[...summaryColumns, comments]} rowKey="subjectId" load={feedback.mySummary}
      empty="No feedback received yet." />
  </>;
}
