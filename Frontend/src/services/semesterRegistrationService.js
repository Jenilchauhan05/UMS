import apiClient from './apiClient';

const path = 'SemesterRegistration';
export default {
  status: (academicYear, signal) => apiClient(path + '/my-status', { params: { academicYear }, signal }),
  create: (semesterId, academicYear) => apiClient(path, { method: 'POST', body: { semesterId, academicYear } }),
  list: (params, signal) => apiClient(path, { params, signal }),
  review: (id, body) => apiClient(path + '/' + id + '/review', { method: 'PATCH', body })
};
