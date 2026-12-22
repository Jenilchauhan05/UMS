import apiClient from '../services/apiClient';
import DataTable from '../components/DataTable';

const attendance = (params, signal) => apiClient('Attendance', { params, signal });
const marks = (params, signal) => apiClient('Marks', { params, signal });
const subject = { key: 'subjectName', label: 'Subject' };
const attendanceColumns = [subject,
  { key: 'presentLectures', label: 'Present' },
  { key: 'totalLectures', label: 'Total' },
  { key: 'percentage', label: 'Attendance', sortable: false, render: row => {
    if (!row.totalLectures) return '—';
    const percent = 100 * row.presentLectures / row.totalLectures;
    return <span className={percent < 75 ? 'text-danger' : ''}>{percent.toFixed(2)}%</span>;
  } }
];
const marksColumns = [
  { key: 'examName', label: 'Exam' }, subject,
  { key: 'internalMarks', label: 'Internal' },
  { key: 'externalMarks', label: 'External' },
  { key: 'percentage', label: 'Percentage', sortable: false, render: r => (r.percentage ?? r.internalMarks + r.externalMarks).toFixed(2) + '%' }
];

export default function MyRecords({ showMarks = false }) {
  return <>
    <h3 className="fw-bold mb-4">{showMarks ? 'My Marks' : 'My Attendance'}</h3>
    <DataTable key={String(showMarks)} rowKey={showMarks ? 'marksId' : 'attendanceId'}
      load={showMarks ? marks : attendance} columns={showMarks ? marksColumns : attendanceColumns} />
  </>;
}
