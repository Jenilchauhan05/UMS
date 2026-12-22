import apiClient from './apiClient';

export function getDashboardSummary() {
  return apiClient('Dashboard/summary');
}
export const getFacultySummary = signal => apiClient('FacultyDashboard/summary', { signal });
export const getStudentSummary = signal => apiClient('StudentDashboard/summary', { signal });
