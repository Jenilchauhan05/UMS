import { useState } from 'react';
import { useNavigate, useParams, Link } from 'react-router-dom';
import { FaEdit, FaPlus, FaTrash } from 'react-icons/fa';
import { useAuth } from '../AuthContext';
import DataTable from '../components/DataTable';
import ConfirmDialog from '../components/ConfirmDialog/ConfirmDialog';
import Breadcrumb from '../components/Breadcrumb/Breadcrumb';
import { useToast } from '../components/ToastProvider';
import { management } from './management';
import ManagementEditor from './ManagementEditor';

export default function ManagementPage({ entity, mode }) {
  const { user } = useAuth();
  const admin = user?.role === 'Admin';
  const canWrite = admin || (entity === 'marks' && user?.role === 'Faculty');
  const { id } = useParams();
  const navigate = useNavigate();
  const toast = useToast();
  const [editor, setEditor] = useState(null);
  const [target, setTarget] = useState(null);
  const [busy, setBusy] = useState(false);
  const [refresh, setRefresh] = useState(0);
  const { title, label, service, columns } = management[entity];
  const key = entity + 'Id';
  const current = mode === 'list' ? editor : { id, mode };
  function close() {
    if (mode !== 'list') navigate('/' + entity, { replace: true });
    else setEditor(null);
  }
  function saved(message) {
    toast(message);
    setRefresh(n => n + 1);
  }
  async function remove() {
    if (!target || busy) return;
    setBusy(true);
    try {
      await service.remove(target[key]);
      saved(label + ' deleted.');
    } catch (error) {
      toast(error.message, 'danger');
    } finally {
      setBusy(false);
      setTarget(null);
    }
  }
  const displayed = [...columns];
  if (canWrite) displayed.push({ key: 'actions', label: 'Actions', sortable: false, render: row =>
    <div className="d-flex gap-2">
      {entity === 'student' && <Link to={'/student/view/' + row[key]}>View</Link>}
      <button className="btn btn-outline-primary btn-xs rounded-md" title="Edit"
        onClick={() => setEditor({ mode: 'edit', id: row[key] })}><FaEdit /></button>
      {admin && <button className="btn btn-outline-danger btn-xs rounded-md" title="Delete"
        onClick={() => setTarget(row)}><FaTrash /></button>}
    </div> });
  return <div className="container-fluid p-0">
    <div className="d-flex justify-content-between align-items-center mb-4 flex-wrap gap-2">
      <div><h3 className="fw-bold mb-1">{title}</h3>
        <Breadcrumb items={[{ label: 'Management', link: '#' }, { label: title }]} /></div>
      {canWrite && <button className="btn btn-primary btn-sm px-3 rounded-md shadow-sm"
        onClick={() => setEditor({ mode: 'add' })}><FaPlus /> Add {label}</button>}
    </div>
    <DataTable rowKey={key} columns={displayed} load={service.list} refresh={refresh} defaultSort={columns[0].key} />
    {canWrite && current && <ManagementEditor key={current.id ?? 'new'} {...current}
      entity={entity} onClose={close} onSaved={saved} />}
    {admin && target && <ConfirmDialog show title={'Delete ' + label} busy={busy}
      message={'Delete ' + target[columns[0].key] + ' (' + (target.subjectName || target.semesterName || target.userEmail || target[key]) + ')? This cannot be undone.'}
      onClose={() => { if (!busy) setTarget(null); }} onConfirm={remove} />}
  </div>;
}
