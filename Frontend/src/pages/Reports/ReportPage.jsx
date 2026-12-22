import { useCallback, useEffect, useRef, useState } from 'react';
import { FaFileExcel, FaFilePdf } from 'react-icons/fa';
import { useAuth } from '../../AuthContext';
import Breadcrumb from '../../components/Breadcrumb/Breadcrumb';
import DataTable from '../../components/DataTable';
import { optionText } from '../management';
import { downloadReport, filterOptions, reportRows, filterError } from '../../services/reportService';
import './Reports.css';

const student = { key: 'studentName', label: 'Student' };
const subject = { key: 'subjectName', label: 'Subject' };
const reports = {
  students: {
    title: 'Student Report', rowKey: 'enrollmentId',
    columns: [student, { key: 'enrollmentNumber', label: 'Enrollment no.' }, { key: 'semesterName', label: 'Semester' },
      { key: 'division', label: 'Division' }, { key: 'rollNo', label: 'Roll no.' }]
  },
  results: {
    title: 'Result Report', rowKey: 'marksId',
    columns: [student, { key: 'examName', label: 'Exam' }, subject, { key: 'internalMarks', label: 'Internal' },
      { key: 'externalMarks', label: 'External' }, { key: 'totalMarks', label: 'Total' },
      ...['percentage', 'examPercentage'].map((key, i) => ({ key, label: i ? 'Exam %' : 'Subject %',
        render: r => r[key] == null ? '-' : r[key].toFixed(2) + '%' }))]
  },
  attendance: {
    title: 'Attendance Report', rowKey: 'rowId',
    columns: [student, subject, { key: 'presentLectures', label: 'Present' }, { key: 'totalLectures', label: 'Lectures' },
      { key: 'percentage', label: 'Attendance', render: r => r.totalLectures ?
        <span className={r.percentage < 75 ? 'text-danger fw-bold' : ''}>{r.percentage.toFixed(2)}%</span> : '-' }]
  }
};

const reset = { semesterId: '', subjectId: '', examId: '', division: '', belowThreshold: '', fromDate: '', toDate: '' };

export default function ReportPage({ type }) {
  const { user } = useAuth();
  const { title, rowKey, columns } = reports[type];
  const [options, setOptions] = useState(null);
  const [failure, setFailure] = useState('');
  const [retry, setRetry] = useState(0);
  const [exporting, setExporting] = useState(false);
  const [exportError, setExportError] = useState('');
  const request = useRef(null);
  const load = useCallback((query, signal) => reportRows(type, query, signal), [type]);

  useEffect(() => {
    const controller = new AbortController();
    const { signal } = controller;
    filterOptions(type, user.role, signal).then(data => { if (!signal.aborted) setOptions(data); })
      .catch(err => { if (!signal.aborted) setFailure(err.message); });
    return () => { controller.abort(); request.current?.abort(); };
  }, [type, user.role, retry]);

  const [pdfUrl, setPdfUrl] = useState('');
  useEffect(() => () => { if (pdfUrl) URL.revokeObjectURL(pdfUrl); }, [pdfUrl]);

  async function exportFiles(query, pdfOnly = false) {
    if (exporting) return;
    const controller = new AbortController();
    request.current = controller;
    setPdfUrl('');
    setExporting(true);
    setExportError('');
    try {
      const filters = [];
      for (const [source, rows] of [['semester', options?.terms], ['exam', options?.exams], ['subject', options?.subjects]]) {
        const id = source + 'Id';
        if (query[id]) {
          const row = rows?.find(r => String(r[id]) === String(query[id]));
          if (row) filters.push(optionText[source](row));
        }
      }
      for (const [key, label] of Object.entries({ search: 'Search', division: 'Division', fromDate: 'From', toDate: 'To', belowThreshold: 'Below (%)' })) {
        if (query[key]) filters.push(label + ' ' + query[key]);
      }
      const pdf = await downloadReport(type, query, controller.signal, filters, pdfOnly);
      if (pdf && !controller.signal.aborted) setPdfUrl(URL.createObjectURL(pdf));
    } catch (err) {
      if (!controller.signal.aborted) setExportError(err.message);
    } finally {
      if (!controller.signal.aborted) setExporting(false);
    }
  }

  function toolbar(query, update, state) {
    const disabled = exporting || state.busy || state.pending || !!state.error || !!filterError(query);
    const matches = r => !query.semesterId || r.semesterId === query.semesterId;
    const input = (key, caption, attrs) => <label className="form-label small mb-0">{caption}
      <input {...attrs} className="form-control mt-1" value={query[key] ?? ''} onChange={e => update({ [key]: e.target.value })} />
    </label>;
    const select = (source, caption, rows) => {
      const key = source + 'Id';
      return <label className="form-label small mb-0">{caption}
        <select value={query[key] ?? ''} className="form-select mt-1" disabled={!options}
          onChange={e => update(source === 'semester' ? { semesterId: e.target.value, examId: '', subjectId: '' } : { [key]: e.target.value })}>
          <option value="">All {caption.toLowerCase()}s</option>
          {rows?.filter(r => source === 'semester' || matches(r)).map(r =>
            <option key={r[key]} value={r[key]}>{optionText[source](r)}{source !== 'semester' && !query.semesterId && r.semesterName ? ' / ' + r.semesterName : ''}</option>)}
        </select>
      </label>;
    };
    return <>
      <div className="d-flex flex-wrap gap-2">
        <button type="button" className="btn btn-success btn-sm px-3 rounded-md shadow-sm"
          disabled={disabled} onClick={() => exportFiles(query)}>
          <FaFileExcel /> {exporting ? 'Exporting...' : 'Export CSV + PDF'}</button>
        <button type="button" className="btn btn-outline-primary btn-sm" disabled={disabled}
          onClick={() => exportFiles(query, true)}><FaFilePdf /> PDF only</button>
      </div>
      <div className="d-flex flex-wrap align-items-end gap-2 w-100">
        {select('semester', 'Semester', options?.terms)}
        {type === 'students' && input('division', 'Division', { maxLength: 5, placeholder: 'All divisions' })}
        {type === 'results' && select('exam', 'Exam', options?.exams)}
        {type === 'attendance' && <>
          {select('subject', 'Subject', options?.subjects)}
          {input('fromDate', 'From', { type: 'date', max: query.toDate })}
          {input('toDate', 'To', { type: 'date', min: query.fromDate })}
          {input('belowThreshold', 'Below (%)', { type: 'number', min: 0, max: 100, step: 'any', placeholder: 'All' })}
        </>}
        <button type="button" className="btn btn-outline-secondary" onClick={() => update(reset)}>Reset filters</button>
      </div>
    </>;
  }

  return <div className="container-fluid p-0">
    <div className="mb-4"><h3 className="fw-bold mb-1">{title}</h3>
      <Breadcrumb items={[{ label: 'Reports', link: '#' }, { label: title }]} /></div>
    {failure && <div role="alert" className="alert alert-danger">Filters unavailable. {failure}
      <button className="btn btn-link" onClick={() => { setFailure(''); setRetry(n => n + 1); }}>Retry</button></div>}
    {pdfUrl && <div className="alert alert-success py-2" role="status">Report ready. <a href={pdfUrl} download={type + '.pdf'}>Download last PDF</a></div>}
    {exportError && <div role="alert" className="alert alert-danger">{exportError}</div>}
    <DataTable columns={columns} rowKey={rowKey} defaultSort="studentName" load={load} toolbar={toolbar} />
  </div>;
}
