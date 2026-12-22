import { logout, readSession } from './session';

const base = (import.meta.env?.VITE_API_BASE_URL || 'https://localhost:7072/api').replace(/\/+$/, '');

export function fieldErrors(errors) {
  const source = errors?.errors ?? errors;
  if (!source || typeof source !== 'object') return {};
  return Object.fromEntries(Object.entries(source).map(([key, messages]) => [
    key.replace(/^\$\./, '').replace(/(^|\.)([A-Z])/g, (_, prefix, letter) => prefix + letter.toLowerCase()),
    Array.isArray(messages) ? messages.join(' ') : String(messages)
  ]));
}

export async function apiClient(path, { method = 'GET', params, body, signal, anonymous = false, token, csv = false } = {}) {
  const url = new URL(base + '/' + path.replace(/^\/+/, ''), window.location.origin);
  for (const [name, value] of Object.entries(params ?? {})) {
    if (value !== '' && value != null) url.searchParams.set(name, value);
  }
  const bearer = anonymous ? null : token ?? readSession()?.token;
  if (!anonymous && !bearer) {
    logout();
    throw new Error('Please sign in again.');
  }
  const headers = {};
  if (bearer) headers.Authorization = 'Bearer ' + bearer;
  if (body != null && !(body instanceof FormData)) {
    headers['Content-Type'] = 'application/json';
    body = JSON.stringify(body);
  }
  const response = await fetch(url, { method, headers, body, signal });
  if (response.status === 401 && bearer) {
    const current = readSession();
    if (!current || current.token === bearer) logout();
  }
  if (response.ok && csv) return response.blob();
  if (response.status === 204) return null;
  const result = await response.json().catch(() => null);
  if (!response.ok || result?.success !== true) {
    const errors = result?.errors;
    const message = typeof errors === 'string' ? errors : Object.values(fieldErrors(errors))[0];
    const fallback = response.status === 401 ? 'Please sign in again.' : 'Request failed (' + response.status + ').';
    throw Object.assign(new Error(message || result?.message || fallback), { errors, status: response.status });
  }
  return result.data;
}
export default apiClient;
