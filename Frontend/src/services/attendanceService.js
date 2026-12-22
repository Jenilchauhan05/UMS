import apiClient from './apiClient';

export const summary = (params, signal) => apiClient('Attendance', { params, signal });
export const historyFor = (id, params, signal) =>
  apiClient('AttendanceLog/enrollment/' + encodeURIComponent(id), { params, signal });

export function localDate(now = new Date()) {
  return new Date(now.getTime() - now.getTimezoneOffset() * 60000).toISOString().slice(0, 10);
}

export function markAttendance(subjectId, attendanceDate, students, present) {
  const entries = students.map(({ enrollmentId }) => ({ enrollmentId, isPresent: present.has(enrollmentId) }));
  return apiClient('AttendanceLog/mark', { method: 'POST', body: { subjectId, attendanceDate, entries } });
}
