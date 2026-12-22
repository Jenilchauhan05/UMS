import apiClient from './apiClient';

const read = path => (params, signal) => apiClient('Feedback' + path, { params, signal });

export default {
  options: signal => apiClient('Feedback/options', { signal }),
  create: body => apiClient('Feedback', { method: 'POST', body }),
  mine: read('/my'),
  list: read(''),
  summary: read('/summary'),
  mySummary: read('/my-summary')
};
