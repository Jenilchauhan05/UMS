import { useEffect, useState } from 'react';
import fees from '../services/feeService';
import semesters from '../services/semesterService';
import students from '../services/studentService';
import DataTable from '../components/DataTable';
import FormModal from '../components/FormModal';
import ConfirmDialog from '../components/ConfirmDialog/ConfirmDialog';
import { useToast } from '../components/ToastProvider';
import FeeReceipt from './FeeReceipt';

const money = n => n.toLocaleString('en-IN', { style: 'currency', currency: 'INR' });
const studentLabel = s => s.studentName + ' · ' + s.enrollmentNo;
const feeLabel = f => f.title + ' · ' + f.semesterId;
const amount = (key, label) => ({ key, label, render: r => money(r[key]) });
const student = { key: 'studentName', label: 'Student', render: studentLabel };
const title = { key: 'title', label: 'Fee', render: feeLabel };
const date = { key: 'dueDate', label: 'Due date' };
const colors = { Pending: 'secondary', Overdue: 'danger', Paid: 'success', Partial: 'primary' };
const balances = [title, date, amount('amount', 'Amount'), amount('totalPaid', 'Paid'), amount('due', 'Due'),
  { key: 'status', label: 'Status', sortable: false, render: r =>
    <span className={'badge bg-' + colors[r.status]}>{r.status}</span> }];
const payments = [{ key: 'paymentDate', label: 'Date' }, title, { key: 'paymentMode', label: 'Mode' }, amount('amountPaid', 'Paid')];

function Field({ name, label, options, errors, ...props }) {
  const control = { id: name, name, required: true, ...props };
  return <div className="mb-3">
    <label htmlFor={name} className="form-label">{label}</label>
    {options ? <select {...control} className="form-select">
      <option value="">Select…</option>
      {options.map(([key, text]) => <option key={key} value={key}>{text}</option>)}
    </select> : <input {...control} className="form-control" />}
    <div className="small text-danger">{errors[name]}</div>
  </div>;
}

function PaymentFields({ people, errors }) {
  const [id, select] = useState('');
  const [data, setData] = useState(null);
  const [fee, choose] = useState('');
  useEffect(() => {
    if (!id) return;
    const controller = new AbortController();
    const { signal } = controller;
    fees.balance(id, signal).then(rows => {
      if (!signal.aborted) setData({ id, rows: rows.filter(x => x.due > 0) });
    }).catch(err => { if (!signal.aborted) setData({ id, error: err.message }); });
    return () => controller.abort();
  }, [id]);
  const rows = data?.id === id ? data.rows : null;
  const current = rows?.find(r => String(r.feeStructureId) === fee);
  const today = new Date();
  const local = new Date(today.getTime() - today.getTimezoneOffset() * 60000).toISOString().slice(0, 10);
  return <>
    <Field name="studentId" label="Student" errors={errors} options={people} value={id}
      onChange={e => { select(e.target.value); choose(''); setData(null); }} />
    {id && !rows?.length && <p>{data?.error || (rows ? 'No outstanding fees.' : 'Loading balances…')}</p>}
    <Field name="feeStructureId" label="Outstanding fee" errors={errors} value={fee} onChange={e => choose(e.target.value)}
      options={(rows || []).map(f => [f.feeStructureId, feeLabel(f) + ' · ' + money(f.due)])} />
    <Field name="amountPaid" label="Amount paid (₹)" type="number" min="0.01" step="0.01" max={current?.due} errors={errors} />
    <Field name="paymentDate" label="Payment date" type="date" max={local} defaultValue={local} errors={errors} />
    <Field name="paymentMode" label="Payment mode" errors={errors}
      options={['Cash','UPI','Card','Cheque','BankTransfer'].map(m => [m,m])} />
    <Field name="referenceNo" label="Reference number (optional)" maxLength={100} required={false} errors={errors} />
    <Field name="remarks" label="Remarks (optional)" maxLength={500} required={false} errors={errors} />
  </>;
}

function Filter({ name, label, query, update, options }) {
  const control = { className: 'form-select w-auto', 'aria-label': label, value: query[name] || '',
    onChange: e => update({ [name]: e.target.value }) };
  return options ? <select {...control}><option value="">{label}</option>
    {options.map(([id, text]) => <option value={id} key={id}>{text}</option>)}
  </select> : <label>{label}<input {...control} type="date" className="form-control" /></label>;
}

function Rows({ rows, columns, id }) {
  return <div className="card table-responsive border-0 shadow-sm mb-4">
    <table className="table custom-table align-middle mb-0">
      <thead><tr>{columns.map(c => <th key={c.key}>{c.label}</th>)}</tr></thead>
      <tbody>{rows.map(r => <tr key={r[id]}>{columns.map(c =>
        <td key={c.key}>{c.render ? c.render(r) : r[c.key]}</td>)}</tr>)}
        {!rows.length && <tr><td colSpan={columns.length}>No records yet.</td></tr>}
      </tbody>
    </table>
  </div>;
}

export default function Fees({ admin = false }) {
  const toast = useToast();
  const [data, setData] = useState(null);
  const [refresh, reload] = useState(0);
  const [tab, select] = useState('Fee structures');
  const [editing, edit] = useState(null);
  const [deleting, remove] = useState(null);
  const [receipt, show] = useState(null);
  const [busy, setBusy] = useState(false);
  useEffect(() => {
    const controller = new AbortController();
    const { signal } = controller;
    async function load() {
      if (!admin) return fees.mine(signal);
      const [terms, people, list] = await Promise.all([semesters.options(signal), students.options(signal), fees.options(signal)]);
      return { terms: terms.map(t => [t.semesterId, t.semesterName + ' · ' + t.semesterId]),
        people: people.map(s => [s.studentId, studentLabel(s)]), list: list.map(f => [f.feeStructureId, feeLabel(f)]) };
    }
    load().then(value => { if (!signal.aborted) setData(value); })
      .catch(err => { if (!signal.aborted) setData({ error: err.message }); });
    return () => controller.abort();
  }, [admin, refresh]);

  async function openReceipt(id) {
    try { show(await fees.receipt(id)); } catch (err) { toast(err.message, 'danger'); }
  }
  const receiptColumn = { key: 'receiptNumber', label: 'Receipt', render: row =>
    <button className="btn btn-link p-0" onClick={() => openReceipt(row.paymentId)}>{row.receiptNumber}</button> };
  const slip = receipt && <FeeReceipt row={receipt} close={() => show(null)} />;
  if (!data) return <p>Loading fees…</p>;
  if (data.error) return <div className="alert alert-danger">{data.error}
    <button className="btn btn-link" onClick={() => reload(n => n + 1)}>Retry</button></div>;
  if (!admin) return <>
    <h3 className="fw-bold mb-4">My Fees</h3>
    <div className="row g-3 mb-4">{[['amount','Total fees'],['totalPaid','Paid'],['due','Due']].map(([key,label]) =>
      <div className="col-md-4" key={key}><div className="card p-3 shadow-sm border-0">
        <span className="text-secondary">{label}</span>
        <strong className="fs-4">{money(data.fees.reduce((sum, f) => sum + f[key], 0))}</strong>
      </div></div>)}</div>
    <h5>Active fees</h5><Rows rows={data.fees} columns={balances} id="feeStructureId" />
    <h5>Payment history</h5><Rows rows={data.payments} columns={[...payments, receiptColumn]} id="paymentId" />
    {slip}
  </>;

  const structures = tab === 'Fee structures';
  const recording = tab === 'Payments';
  async function save(form) {
    const body = Object.fromEntries(form);
    if (recording) {
      body.feeStructureId = Number(body.feeStructureId);
      body.amountPaid = Number(body.amountPaid);
      show(await fees.record(body));
    } else {
      body.amount = Number(body.amount);
      body.isActive = form.has('isActive');
      await fees.save(editing.feeStructureId, body);
    }
    reload(n => n + 1);
    toast(recording ? 'Payment recorded.' : 'Fee saved.');
  }
  async function run(action) {
    setBusy(true);
    try { await action(); } catch (err) { toast(err.message, 'danger'); }
    finally { setBusy(false); }
  }
  async function download(query) {
    const url = URL.createObjectURL(await fees.csv(query));
    const link = document.createElement('a');
    link.href = url;
    link.download = 'outstanding-fees.csv';
    link.click();
    setTimeout(() => URL.revokeObjectURL(url), 30000);
  }
  const columns = structures ? [title, date, amount('amount','Amount'),
    { key: 'isActive', label: 'Status', sortable: false, render: r => r.isActive ? 'Active' : 'Inactive' },
    { key: 'actions', label: 'Actions', sortable: false, render: r => <>
      <button className="btn btn-outline-primary btn-sm me-2" onClick={() => edit(r)}>Edit</button>
      <button className="btn btn-outline-danger btn-sm" onClick={() => remove(r)}>Delete</button>
    </> }] : recording ? [student, ...payments, receiptColumn] : [student, ...balances];
  return <>
    <h3 className="fw-bold mb-3">Fee Management</h3>
    <div className="nav nav-tabs mb-3">{['Fee structures','Payments','Defaulters'].map(name =>
      <button key={name} className={'nav-link ' + (tab === name ? 'active' : '')} onClick={() => select(name)}>{name}</button>)}</div>
    <DataTable key={tab} columns={columns} refresh={refresh}
      rowKey={structures ? 'feeStructureId' : recording ? 'paymentId' : 'key'}
      load={structures ? fees.list : recording ? fees.payments : fees.dues}
      toolbar={(query, update, state) => <>
        {recording ? <>
          <Filter name="studentId" label="All students" options={data.people} {...{ query, update }} />
          <Filter name="fromDate" label="From" {...{ query, update }} />
          <Filter name="toDate" label="To" {...{ query, update }} />
        </> : <Filter name="semesterId" label="All semesters" options={data.terms} {...{ query, update }} />}
        {!structures && <Filter name="feeStructureId" label="All fees" options={data.list} {...{ query, update }} />}
        {structures || recording ? <button className="btn btn-primary" onClick={() => edit({})}>
          {structures ? 'Add fee' : 'Record payment'}</button> :
          <button className="btn btn-outline-primary" disabled={busy || state.pending || state.busy || !!state.error}
            onClick={() => run(() => download(query))}>Export CSV</button>}
      </>} />
    {editing && <FormModal show title={recording ? 'Record payment' : 'Fee structure'} onSave={save} onClose={() => edit(null)}>
      {errors => recording ? <PaymentFields people={data.people} errors={errors} /> : <>
        <Field name="semesterId" label="Semester" options={data.terms} defaultValue={editing.semesterId} errors={errors} />
        <Field name="title" label="Fee title" defaultValue={editing.title} maxLength={150} errors={errors} />
        <Field name="amount" label="Amount (₹)" defaultValue={editing.amount} type="number" min="0.01" step="0.01" errors={errors} />
        <Field name="dueDate" label="Due date" defaultValue={editing.dueDate} type="date" errors={errors} />
        <label><input type="checkbox" name="isActive" defaultChecked={editing.isActive ?? true} /> Active</label>
      </>}
    </FormModal>}
    {deleting && <ConfirmDialog show busy={busy} message={'Delete ' + feeLabel(deleting) + '?'}
      onClose={() => !busy && remove(null)} onConfirm={() => run(async () => {
        await fees.remove(deleting.feeStructureId);
        remove(null);
        reload(n => n + 1);
        toast('Fee deleted.');
      })} />}
    {slip}
  </>;
}
