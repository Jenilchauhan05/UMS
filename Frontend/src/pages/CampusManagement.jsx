import { useEffect, useState } from 'react';
import DataTable from '../components/DataTable';
import FormModal from '../components/FormModal';
import ConfirmDialog from '../components/ConfirmDialog/ConfirmDialog';
import { useToast } from '../components/ToastProvider';
import announcements from '../services/announcementService';
import timetable from '../services/timetableService';
import semesters from '../services/semesterService';
import subjects from '../services/subjectService';
import faculty from '../services/facultyService';

const types = ['Notification', 'Circular', 'Announcement'];
const days = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday'];
const choices = values => values.map(value => [value, value]);
const localDate = value => {
  if (!value) return '';
  const date = new Date(value);
  return new Date(date.getTime() - date.getTimezoneOffset() * 60000).toISOString().slice(0, 19);
};

function Field({ name, label, errors, options, multiline, ...props }) {
  const control = { name, id: name, className: (options ? 'form-select' : 'form-control') +
    (errors[name] ? ' is-invalid' : ''), ...props };
  return <div className="mb-3">
    <label htmlFor={name} className="form-label">{label}</label>
    {options ? <select {...control}>{options.map(([id, text]) =>
      <option key={id} value={id}>{text}</option>)}</select> :
      multiline ? <textarea {...control} rows={4} /> : <input {...control} />}
    {errors[name] && <div className="invalid-feedback">{errors[name]}</div>}
  </div>;
}

function Editor({ row, slots, terms, options, errors }) {
  const [semester, setSemester] = useState(row.semesterId || '');
  const field = (name, label, props = {}) => <Field {...{ name, label, errors }}
    defaultValue={row[name] ?? ''} required {...props} />;
  const inTerm = (items, id, label) => [['', 'Select...'], ...items
    .filter(item => item.semesterId === semester).map(item => [item[id], item[label]])];
  if (!slots) return <>
    {field('title', 'Title', { minLength: 3, maxLength: 150 })}
    {field('message', 'Message', { multiline: true, maxLength: 2000 })}
    {field('type', 'Type', { options: choices(types), defaultValue: row.type || types[0] })}
    {field('targetRole', 'Audience', { options: choices(['All', 'Student', 'Faculty']), defaultValue: row.targetRole || 'All' })}
    {field('semesterId', 'Student semester', { required: false, options: [['', 'All semesters'], ...terms] })}
    {field('expiresAt', 'Expires at (local time)', { required: false, type: 'datetime-local', step: 1, defaultValue: localDate(row.expiresAt) })}
    <label><input type="checkbox" name="isActive" defaultChecked={row.isActive ?? true} /> Active</label>
  </>;
  return <>
    <Field name="semesterId" label="Semester" errors={errors} required value={semester}
      onChange={e => setSemester(e.target.value)} options={[['', 'Select semester'], ...terms]} />
    {field('division', 'Division', { maxLength: 30 })}
    <div key={semester}>
      {field('subjectId', 'Subject', { options: inTerm(options.subjects, 'subjectId', 'subjectName') })}
      {field('facultyId', 'Faculty', { options: inTerm(options.faculty, 'facultyId', 'facultyName') })}
    </div>
    {field('dayOfWeek', 'Day', { options: days.map((day, i) => [i + 1, day]), defaultValue: row.dayOfWeek || 1 })}
    <div className="d-flex gap-3 flex-wrap">
      {field('startTime', 'Start time', { type: 'time', step: 1 })}
      {field('endTime', 'End time', { type: 'time', step: 1 })}
    </div>
    {field('room', 'Room', { maxLength: 80 })}
  </>;
}

export default function CampusManagement({ slots = false }) {
  const service = slots ? timetable : announcements;
  const key = slots ? 'timetableId' : 'announcementId';
  const noun = slots ? 'slot' : 'announcement';
  const toast = useToast();
  const [options, setOptions] = useState(null);
  const [editing, edit] = useState(null);
  const [deleting, confirm] = useState(null);
  const [busy, setBusy] = useState(false);
  const [refresh, reload] = useState(0);
  useEffect(() => {
    const controller = new AbortController();
    const { signal } = controller;
    Promise.all([semesters.options(signal), slots ? subjects.options(signal) : [],
      slots ? faculty.options(signal) : []]).then(([terms, subjects, faculty]) => {
      if (!signal.aborted) setOptions({ terms, subjects, faculty });
    }).catch(err => { if (!signal.aborted) setOptions({ error: err.message }); });
    return () => controller.abort();
  }, [slots]);

  const terms = (options?.terms || []).map(s => [
    s.semesterId,
    [s.courseName, s.semesterName?.trim() || 'Semester ' + s.semesterNumber].filter(Boolean).join(' / ')
  ]);
  const semesterNames = new Map(terms);
  const semesterLabel = id => semesterNames.get(id) || (options ? 'Semester unavailable' : 'Loading...');
  async function save(form) {
    const body = Object.fromEntries(form);
    if (slots) {
      body.dayOfWeek = Number(body.dayOfWeek);
      for (const name of ['startTime', 'endTime']) if (body[name].length === 5) body[name] += ':00';
    } else {
      body.isActive = form.has('isActive');
      body.semesterId ||= null;
      body.expiresAt = body.expiresAt ? new Date(body.expiresAt).toISOString() : null;
    }
    await service.save(editing[key], body);
    reload(n => n + 1);
    toast('Changes saved.');
  }
  async function remove() {
    setBusy(true);
    try {
      await service.remove(deleting[key]);
      reload(n => n + 1);
      confirm(null);
      toast('Record deleted.');
    } catch (err) { toast(err.message, 'danger'); }
    finally { setBusy(false); }
  }

  const columns = slots ? [
    { key: 'semesterId', label: 'Semester', render: row => semesterLabel(row.semesterId) }, { key: 'division', label: 'Division' },
    { key: 'dayOfWeek', label: 'Day', render: r => days[r.dayOfWeek - 1] },
    { key: 'startTime', label: 'Time', render: r => r.startTime.slice(0,5) + ' – ' + r.endTime.slice(0,5) },
    { key: 'subjectName', label: 'Subject' }, { key: 'facultyName', label: 'Faculty' },
    { key: 'room', label: 'Room' }
  ] : [
    { key: 'title', label: 'Title', render: r => <details className="text-break"><summary>{r.title}</summary>{r.message}</details> },
    { key: 'type', label: 'Type' }, { key: 'targetRole', label: 'Audience', render: r => r.targetRole + (r.semesterId ? ' / ' + semesterLabel(r.semesterId) : '') },
    { key: 'createdAt', label: 'Created', render: r => new Date(r.createdAt).toLocaleDateString() },
    { key: 'status', label: 'Status', sortable: false, render: r => !r.isActive ? 'Inactive' :
      r.expiresAt && Date.parse(r.expiresAt) <= Date.now() ? 'Expired' : <span className="badge bg-success">Active</span> }
  ];
  columns.push({ key: 'actions', label: 'Actions', sortable: false, render: row => <>
    <button className="btn btn-sm btn-outline-primary me-2" disabled={!options?.terms} onClick={() => edit(row)}>Edit</button>
    <button className="btn btn-sm btn-outline-danger" onClick={() => confirm(row)}>Delete</button>
  </> });
  return <>
    <div className="d-flex justify-content-between mb-4 flex-wrap">
      <h3 className="fw-bold">{slots ? 'Timetable' : 'Announcements'}</h3>
      <button className="btn btn-primary" disabled={!options?.terms} onClick={() => edit({})}>Add {noun}</button>
    </div>
    {options?.error && <div role="alert" className="alert alert-danger">{options.error}</div>}
    <DataTable columns={columns} rowKey={key} load={service.list} refresh={refresh}
      toolbar={(q, update) => slots ? <>
        <select aria-label="Semester" className="form-select w-auto" value={q.semesterId || ''}
          onChange={e => update({ semesterId: e.target.value })}>
          <option value="">All semesters</option>
          {terms.map(([id, name]) => <option key={id} value={id}>{name}</option>)}
        </select>
        <input aria-label="Division" placeholder="Division" className="form-control w-auto"
          value={q.division || ''} onChange={e => update({ division: e.target.value })} />
      </> : <select aria-label="Type" className="form-select w-auto" value={q.type || ''}
        onChange={e => update({ type: e.target.value })}>
        <option value="">All types</option>{types.map(t => <option key={t}>{t}</option>)}
      </select>} />
    {editing && <FormModal show title={(editing[key] ? 'Edit ' : 'Add ') + noun} onSave={save} onClose={() => edit(null)}>
      {errors => <Editor row={editing} {...{ errors, slots, terms, options }} />}
    </FormModal>}
    {deleting && <ConfirmDialog show busy={busy} onClose={() => !busy && confirm(null)} onConfirm={remove}
      message={'Delete ' + (deleting.title || deleting.subjectName + ' on ' + days[deleting.dayOfWeek - 1]) + '?'} />}
  </>;
}
