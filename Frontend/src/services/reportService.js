import apiClient from './apiClient';
import semester from './semesterService';
import subject from './subjectService';
import exam from './examService';
import faculty from './facultyService';

export async function filterOptions(type, role, signal) {
  const [terms, subjects, exams, teachers] = await Promise.all([
    semester.options(signal),
    type === 'attendance' ? subject.options(signal) : [],
    type === 'results' ? exam.options(signal) : [],
    role === 'Faculty' ? faculty.options(signal) : null
  ]);
  const allowed = row => !teachers || teachers.some(t => t.semesterId === row.semesterId);
  return { terms: terms.filter(allowed), subjects: subjects.filter(allowed), exams: exams.filter(allowed) };
}

export function filterError({ fromDate, toDate, belowThreshold }) {
  if (fromDate && toDate && fromDate > toDate) return 'Start date must be on or before end date.';
  if (belowThreshold < 0 || belowThreshold > 100) return 'Enter a threshold between 0 and 100.';
  return '';
}

export async function reportRows(type, params, signal) {
  const error = filterError(params);
  if (error) throw new Error(error);
  const data = await apiClient('Reports/' + type, { params, signal });
  if (type !== 'attendance') return data;
  return { ...data, items: (data.items ?? []).map(r => ({ ...r, rowId: r.enrollmentId + '/' + r.subjectId })) };
}

export async function downloadReport(type, query, signal, filters = [], pdfOnly = false) {
  const params = { ...query, format: 'csv' };
  delete params.page;
  delete params.pageSize;
  const blob = await apiClient('Reports/' + type, { params, signal, csv: true });
  if (!blob.type.startsWith('text/csv')) throw new Error('CSV export unavailable.');
  if (!pdfOnly) saveFile(blob, type + '.csv');
  const { createPdf } = await import('./reportPdf');
  const pdf = createPdf(type, await blob.text(), filters);
  if (signal.aborted) return;
  saveFile(pdf, type + '.pdf');
  return pdf;
}

function saveFile(blob, name) {
  const url = URL.createObjectURL(blob);
  const link = document.createElement('a');
  link.href = url;
  link.download = name;
  document.body.appendChild(link);
  link.click();
  link.remove();
  setTimeout(() => URL.revokeObjectURL(url), 30000);
}
