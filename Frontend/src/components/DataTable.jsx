import { useEffect, useState } from 'react';
import Pagination from './Pagination/Pagination';
import Spinner from './Spinner';

export default function DataTable({ columns, rowKey, load, toolbar, refresh = 0, defaultSort, empty = 'No records found.' }) {
  const [search, setSearch] = useState('');
  const [query, setQuery] = useState({ page: 1, pageSize: 10, sortBy: defaultSort, sortOrder: 'asc', search: '' });
  const [result, setResult] = useState({});
  const [busy, setBusy] = useState(true);
  const [error, setError] = useState('');
  const [retry, setRetry] = useState(0);

  useEffect(() => {
    const timer = setTimeout(() => {
      setQuery(q => q.search === search.trim() ? q : { ...q, page: 1, search: search.trim() });
    }, 350);
    return () => clearTimeout(timer);
  }, [search]);

  useEffect(() => {
    const controller = new AbortController();
    const { signal } = controller;
    async function run() {
      setBusy(true);
      setError('');
      try {
        const data = await load(query, signal);
        if (signal.aborted) return;
        const last = Math.max(data?.totalPages || 1, 1);
        if (query.page > last) setQuery(q => ({ ...q, page: last }));
        else setResult({ ...data, items: Array.isArray(data?.items) ? data.items : [] });
      } catch (err) {
        if (!signal.aborted) setError(err.message || 'Unable to load records.');
      } finally {
        if (!signal.aborted) setBusy(false);
      }
    }
    run();
    return () => controller.abort();
  }, [load, query, refresh, retry]);

  function sort(key) {
    setQuery(q => ({ ...q, page: 1, sortBy: key,
      sortOrder: q.sortBy === key && q.sortOrder === 'asc' ? 'desc' : 'asc' }));
  }
  return <div className="card border-0 shadow-sm p-3" aria-busy={busy}>
    <div className="d-flex flex-wrap justify-content-between gap-2 mb-3">
      <input type="search" className="form-control w-auto" placeholder="Search…" aria-label="Search records"
        value={search} onChange={e => setSearch(e.target.value)} />
      <select className="form-select w-auto" aria-label="Rows per page" value={query.pageSize}
        onChange={e => setQuery({ ...query, page: 1, pageSize: Number(e.target.value) })}>
        {[10, 25, 50, 100].map(n => <option key={n} value={n}>{n} per page</option>)}
      </select>
      {toolbar?.(query, changes => setQuery(q => ({ ...q, ...changes, page: 1 })), { busy, error, pending: search.trim() !== query.search })}
    </div>
    <div className="table-responsive">
      <table className="table custom-table table-hover align-middle mb-0">
        <thead><tr>{columns.map(({ key, label, sortable = true }) => {
          const active = query.sortBy === key;
          const direction = query.sortOrder === 'asc' ? 'ascending' : 'descending';
          return <th scope="col" key={key} aria-sort={active ? direction : undefined}>
            {sortable ? <button type="button" className="btn border-0 p-0 fw-semibold" onClick={() => sort(key)}>
              {label}{active ? (direction === 'ascending' ? ' \u2191' : ' \u2193') : ' \u2195'}
            </button> : label}
          </th>;
        })}</tr></thead>
        <tbody>{busy || error || !result.items?.length ?
          <tr><td colSpan={columns.length} className="text-center py-4">
            {busy ? <Spinner /> : error ? <div role="alert" className="text-danger">{error}
              <button className="btn btn-link" onClick={() => setRetry(n => n + 1)}>Retry</button></div> : empty}
          </td></tr> :
          result.items.map(row => <tr key={row[rowKey]}>
            {columns.map(c => <td key={c.key}>{c.render ? c.render(row) : row[c.key] ?? '—'}</td>)}
          </tr>)}</tbody>
      </table>
    </div>
    {!busy && !error && <Pagination currentPage={query.page} totalPages={result.totalPages || 0}
      onPageChange={page => setQuery({ ...query, page })} />}
  </div>;
}
