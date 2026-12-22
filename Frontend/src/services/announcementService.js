import apiClient from './apiClient';

const resource = 'Announcement';
export default {
  list: (params, signal) => apiClient(resource + '/manage', { params, signal }),
  save: (id, body) => apiClient(id ? resource + '/' + id : resource, { method: id ? 'PUT' : 'POST', body }),
  remove: id => apiClient(resource + '/' + id, { method: 'DELETE' }),
  latest: (type, signal) => apiClient('Announcement/latest', { params: { type, count: 5 }, signal })
};

