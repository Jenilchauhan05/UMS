import api from './apiClient';
import { masterService } from './masterService';

const structures = masterService('FeeStructure', 'feeStructureId');
export default {
  ...structures,
  save: (id, body) => id ? api('FeeStructure/' + id, { method: 'PUT', body }) : structures.create(body),
  record: body => api('FeePayment', { method: 'POST', body }),
  payments: (params, signal) => api('FeePayment', { params, signal }),
  balance: (id, signal) => api('Fee/student/' + encodeURIComponent(id), { signal }),
  mine: signal => api('Fee/my', { signal }),
  receipt: id => api('Fee/receipt/' + id),
  async dues(params, signal) {
    const data = await api('Fee/defaulters', { params, signal });
    return { ...data, items: data.items.map(x => ({ ...x, key: x.studentId + ':' + x.feeStructureId })) };
  },
  csv: params => api('Fee/defaulters', { params: { ...params, format: 'csv' }, csv: true })
};
