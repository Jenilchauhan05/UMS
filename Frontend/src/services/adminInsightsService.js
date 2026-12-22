import apiClient from './apiClient';

export const pendingActions = signal => apiClient('AdminInsights/pending-actions', { signal });
