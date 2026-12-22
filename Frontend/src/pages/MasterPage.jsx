import { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { FaPlus, FaEdit, FaTrash, FaFilter } from 'react-icons/fa';
import { useAuth } from '../AuthContext';
import { useToast } from '../components/ToastProvider';
import Breadcrumb from '../components/Breadcrumb/Breadcrumb';
import ConfirmDialog from '../components/ConfirmDialog/ConfirmDialog';
import DataTable from '../components/DataTable';
import MasterEditor from './MasterEditor';
import { masters, matchingOptions, optionLabel } from './masterConfig';

export default function MasterPage({ entity, mode }) {
  const { user } = useAuth();
  const admin = user?.role === 'Admin';
  const toast = useToast();
  const navigate = useNavigate();
  const { id } = useParams();
  const { label, fields, service } = masters[entity];
  const rowKey = entity + 'Id';
  const name = entity + 'Name';
  const parents = fields.filter(f => f.entity);
  const [editor, setEditor] = useState(null);
  const [target, setTarget] = useState(null);
  const [busy, setBusy] = useState(false);
  const [refresh, setRefresh] = useState(0);
  const [filters, setFilters] = useState(false);
  const [options, setOptions] = useState({});
  const [failure, setFailure] = useState('');
  const [retry, setRetry] = useState(0);
  const ready = parents.every(f => options[f.entity]);
  const activeEditor = mode === 'edit' ? id : mode === 'add' ? 'add' : editor;

  useEffect(() => {
    const controller = new AbortController();
    const loads = fields.filter(f => f.entity).map(async ({ entity: type }) => {
      const rows = await masters[type].service.options(controller.signal);
      rows.sort((a, b) => optionLabel(type, a).localeCompare(optionLabel(type, b)));
      return [type, rows];
    });
    if (loads.length) Promise.all(loads)
      .then(pairs => { if (!controller.signal.aborted) setOptions(Object.fromEntries(pairs)); })
      .catch(err => { if (!controller.signal.aborted) setFailure(err.message); });
    return () => controller.abort();
  }, [fields, retry]);

  function close() {
    if (mode) navigate('/' + entity, { replace: true });
    else setEditor(null);
  }
  function saved(message) {
    toast(message);
    setRefresh(n => n + 1);
  }
  async function remove() {
    if (busy || !target) return;
    setBusy(true);
    try {
      await service.remove(target[rowKey]);
      saved(label + ' deleted.');
    } catch (err) {
      toast(err.message, 'danger');
    } finally {
      setTarget(null);
      setBusy(false);
    }
  }

  const courses = new Map(options.semester?.map(s => [s.semesterId, s.courseName]));
  const columns = fields.map(field => {
    const { key, label, entity: parent } = field;
    if (parent) return { key: parent + 'Name', label,
      render: row => row[parent + 'Name'] || courses.get(row.semesterId) || '-' };
    if (key.endsWith('Code')) return { key, label, render: row =>
      <span className="badge bg-primary-light text-primary font-xs fw-bold">{row[key]}</span> };
    return { key, label, sortable: key !== 'description' };
  });
  columns.push({ key: 'isActive', label: 'Status', render: row =>
    <span className={'badge badge-status ' + (row.isActive ? 'badge-active' : 'badge-inactive')}>
      {row.isActive ? 'Active' : 'Inactive'}</span> });
  if (admin) columns.push({ key: 'actions', label: 'Actions', sortable: false, render: row =>
    <div className="d-flex justify-content-end gap-2">
      <button className="btn btn-outline-primary btn-xs rounded-md btn-hover-effect" title="Edit"
        aria-label={'Edit ' + row[name]} disabled={!ready} onClick={() => setEditor(row[rowKey])}><FaEdit size={13} /></button>
      <button className="btn btn-outline-danger btn-xs rounded-md btn-hover-effect" title="Delete"
        aria-label={'Delete ' + row[name]} onClick={() => setTarget(row)}><FaTrash size={13} /></button>
    </div> });

  function toolbar(query, update) {
    return <>
      <button className="btn btn-outline-secondary btn-sm" aria-expanded={filters} onClick={() => setFilters(!filters)}>
        <FaFilter size={12} /> Filter{query.isActive || parents.some(f => query[f.key]) ? ' (on)' : ''}
      </button>
      {filters && <div className="d-flex flex-wrap gap-2 w-100">
        {parents.map(f => <select key={f.key} className="form-select w-auto" aria-label={f.label}
          value={query[f.key] || ''} onChange={e => update(f.entity === 'course' && entity === 'subject'
            ? { courseId: e.target.value, semesterId: '' } : { [f.key]: e.target.value })}>
          <option value="">All {f.label.toLowerCase()}s</option>
          {matchingOptions(options, f.entity, query.courseId).map(row =>
            <option key={row[f.key]} value={row[f.key]}>{optionLabel(f.entity, row)}</option>)}
        </select>)}
        <select className="form-select w-auto" aria-label="Status" value={query.isActive || ''}
          onChange={e => update({ isActive: e.target.value })}>
          <option value="">All statuses</option><option value="true">Active</option><option value="false">Inactive</option>
        </select>
      </div>}
    </>;
  }

  return <div className="container-fluid p-0">
    <div className="d-flex justify-content-between align-items-center mb-4 flex-wrap gap-2">
      <div><h3 className="fw-bold mb-1">{label}s</h3>
        <Breadcrumb items={[{ label: 'Masters', link: '#' }, { label: label + 's' }]} /></div>
      {admin && <button className="btn btn-primary btn-sm px-3 rounded-md shadow-sm d-flex align-items-center gap-2 btn-hover-effect"
        disabled={!ready} onClick={() => setEditor('add')}><FaPlus /> Add {label}</button>}
    </div>
    {failure && <div className="alert alert-danger" role="alert">{failure}
      <button className="btn btn-link" onClick={() => { setFailure(''); setRetry(n => n + 1); }}>Retry</button></div>}
    <DataTable columns={columns} rowKey={rowKey} load={service.list} defaultSort={name} refresh={refresh} toolbar={toolbar} />
    {admin && ready && activeEditor && <MasterEditor key={activeEditor} entity={entity}
      id={activeEditor === 'add' ? null : activeEditor} options={options} onClose={close} onSaved={saved} />}
    {admin && target && <ConfirmDialog show title={'Delete ' + label} busy={busy}
      message={'Delete "' + target[name] + '"? This action cannot be undone.'}
      onClose={() => { if (!busy) setTarget(null); }} onConfirm={remove} />}
  </div>;
}
