import apiClient from './apiClient';

const path = 'ServiceRequest';
export default {
  create: body => apiClient(path, { method: 'POST', body }),
  mine: (params, signal) => apiClient(path + '/my', { params, signal }),
  list: (params, signal) => apiClient(path, { params, signal }),
  review: (id, body) => apiClient(path + '/' + id + '/review', { method: 'PATCH', body })
};
