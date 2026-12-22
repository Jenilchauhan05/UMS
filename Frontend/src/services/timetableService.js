import apiClient from './apiClient';

const resource = 'Timetable';
export default {
  list: (params, signal) => apiClient(resource, { params, signal }),
  save: (id, body) => apiClient(id ? resource + '/' + id : resource, { method: id ? 'PUT' : 'POST', body }),
  remove: id => apiClient(resource + '/' + id, { method: 'DELETE' }),
  mine: signal => apiClient('Timetable/my', { signal })
};

