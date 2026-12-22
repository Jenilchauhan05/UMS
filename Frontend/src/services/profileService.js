import apiClient from './apiClient';

export const getProfile = signal => apiClient('Me/profile', { signal });
export const updateProfile = body => apiClient('Me/profile', { method: 'PATCH', body });

export function uploadProfilePhoto(file) {
  const body = new FormData();
  body.append('photo', file);
  return apiClient('Me/profile/photo', { method: 'PUT', body });
}
