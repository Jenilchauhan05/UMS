import apiClient from './apiClient';

export function masterService(resource, idKey) {
  const path = id => resource + '/' + encodeURIComponent(id);
  const list = (params, signal) => apiClient(resource, { params, signal });
  return {
    list,
    get: (id, signal) => apiClient(path(id), { signal }),
    create: body => apiClient(resource, { method: 'POST', body }),
    update: (id, body) => apiClient(path(id), {
      method: 'PATCH', body, params: {
        clearDescription: body.description === '' || undefined,
        setExperience: body.experience === 0 || undefined
      }
    }),
    remove: id => apiClient(path(id), { method: 'DELETE' }),
    async options(signal) {
      // Order by the unique key while paging, then alphabetize for display.
      const items = [];
      let page = 1;
      while (true) {
        const data = await list({ page, pageSize: 100, sortBy: idKey, sortOrder: 'asc' }, signal);
        items.push(...(data?.items ?? []));
        if (!data?.items?.length || page >= (data.totalPages ?? 1)) break;
        page++;
      }
      return items;
    }
  };
}
