import StudentProfileInputs from './StudentProfileInputs';
import { adminProfileFields, displayField, profileValues } from './studentProfileFields';
import { useEffect, useState } from 'react';
import { useAuth } from '../AuthContext';
import Modal from '../components/Modal/Modal';
import Spinner from '../components/Spinner';
import FormModal from '../components/FormModal';
import { management, loadForm, valuesFor, optionText, choices, createAccount } from './management';

export default function ManagementEditor({ entity, id, mode, onClose, onSaved }) {
  const [data, setData] = useState(null);
  const [failure, setFailure] = useState('');
  const { label, service } = management[entity];
  const title = (mode === 'view' ? 'View ' : id ? 'Edit ' : 'Add ') + label;
  useEffect(() => {
    const controller = new AbortController();
    const { signal } = controller;
    const load = mode === 'view' ? service.get(id, signal).then(record => ({ record })) : loadForm(entity, id, signal);
    load.then(value => { if (!signal.aborted) setData(value); })
      .catch(err => { if (!signal.aborted) setFailure(err.message); });
    return () => controller.abort();
  }, [entity, id, mode, service]);
  if (!data || mode === 'view') return <Modal show title={title} onClose={onClose}>
    {failure ? <div role="alert" className="alert alert-danger">{failure}</div> : !data ? <Spinner /> :
      <dl>{management[entity].columns.map(c =>
        <div key={c.key} className="mb-2 text-break"><dt>{c.label}</dt><dd>{c.render ? c.render(data.record) : data.record[c.key] ?? '-'}</dd></div>)}
        {entity === 'student' && adminProfileFields.map(f => <div key={f.key} className="mb-2 text-break">
          <dt>{f.label}</dt><dd>{displayField(data.record, f)}</dd>
        </div>)}
      </dl>}
  </Modal>;
  return <Editor {...data} entity={entity} id={id} title={title} onClose={onClose} onSaved={onSaved} />;
}

function Editor({ entity, id, title, options, record, onClose, onSaved }) {
  const { user } = useAuth();
  const { label, fields, service } = management[entity];
  const [enrollment, setEnrollment] = useState(String(record?.enrollmentId ?? ''));
  const [account, setAccount] = useState(String(record?.userId ?? ''));
  const [created, setCreated] = useState(null);
  const role = options.role?.find(r => r.roleName === label);
  const locked = entity === 'marks' && id && user.role === 'Faculty';

  async function save(form) {
    if (locked) for (const f of fields.filter(f => f.source)) form.set(f.key, record[f.key]);
    const newUser = account === 'new';
    const body = valuesFor(entity, form, Boolean(id));
    if (entity === 'student') Object.assign(body, profileValues(form, adminProfileFields));
    if (newUser) {
      const result = await createAccount(form, role.roleId);
      setCreated(result);
      setAccount(String(result.userId));
      body.userId = result.userId;
    }
    try {
      if (id) await service.update(id, body);
      else await service.create(body);
    } catch (err) {
      if (typeof err.errors === 'string') {
        const message = err.message.toLowerCase().replaceAll(' ', '');
        const field = fields.find(f => message.includes((f.source || f.key).toLowerCase()));
        if (field) err.errors = { [field.key]: err.message };
      }
      throw err;
    }
    onSaved(label + (id ? ' updated.' : ' created.'));
  }
  const inputs = fields.map(f => f.key === 'password' && id
    ? { ...f, label: 'New password (leave blank to keep current)', optional: true } : f);
  if (entity === 'user' && id) inputs.push({ key: 'isActive', label: 'Status' });
  if (entity === 'enrollment' && id) inputs.push({ key: 'status', label: 'Status' });
  if (account === 'new') inputs.splice(1, 0, { key: 'email', label: 'Email', type: 'email' },
    { key: 'password', label: 'Password (minimum 6 characters)', type: 'password' });

  return <FormModal show title={title} size="lg" onClose={onClose} onSave={save}>
    {errors => <div className="row g-3">
      {created && <div className="col-12 text-info">Account created for {created.email}. It remains available if you cancel.</div>}
      {inputs.map(({ key, label: caption, type, min, maxLength, optional, source }) => {
        const props = { name: key, id: 'manage-' + key, required: !optional,
          className: (source || ['status', 'isActive'].includes(key) ? 'form-select' : 'form-control') + (errors[key] ? ' is-invalid' : '') };
        const value = record?.[key] ?? '';
        let control;
        if (source) {
          const rows = choices(source, options, enrollment);
          const dependent = source === 'subject' || source === 'exam';
          const binding = source === 'user' ? { value: account, onChange: e => setAccount(e.target.value) }
            : source === 'enrollment' ? { value: enrollment, onChange: e => setEnrollment(e.target.value) }
            : { defaultValue: !dependent || String(record?.enrollmentId) === enrollment ? value : '' };
          control = <select key={dependent ? enrollment : key} {...props} {...binding} disabled={locked || (dependent && !enrollment)}>
            <option value="">{dependent && !enrollment ? 'Select enrollment first' : rows.length ? 'Select ' + caption : 'No eligible records'}</option>
            {rows.map(row => <option key={row[key]} value={row[key]}>{optionText[source](row)}</option>)}
            {source === 'user' && (created ? <option value={created.userId}>{created.email}</option> :
              role && <option value="new">+ Create {label} user</option>)}
          </select>;
        } else if (key === 'examType') {
          control = <select {...props} className={'form-select' + (errors[key] ? ' is-invalid' : '')} defaultValue={value}>
            <option value="">Select exam type</option>
            {['Midterm', 'Final', 'Unit Test', 'Practical'].map(t => <option key={t}>{t}</option>)}
          </select>;
        } else if (['status', 'isActive'].includes(key)) {
          control = <select {...props} defaultValue={String(value)}>
            <option value="true">Active</option><option value="false">Inactive</option>
          </select>;
        } else {
          control = <input {...props} type={type || 'text'} min={min} maxLength={maxLength}
            minLength={type === 'password' ? 6 : undefined} autoComplete={type === 'password' ? 'new-password' : undefined}
            max={type === 'number' ? 2147483647 : undefined} pattern={type === 'tel' ? '[0-9]{10}' : undefined}
            defaultValue={type === 'date' ? value.slice(0, 10) : value} />;
        }
        return <div className="col-md-6" key={key}>
          <label className="form-label" htmlFor={props.id}>{caption}{!optional && ' *'}</label>
          {control}
          {errors[key] && <div className="invalid-feedback">{errors[key]}</div>}
        </div>;
      })}
      {entity === 'student' && <StudentProfileInputs fields={adminProfileFields} record={record} errors={errors} />}
      {entity === 'marks' && <div className="col-12 text-secondary">Maximum total marks: 100</div>}
      {account === 'new' && <div className="col-12 text-secondary">Saving creates the account first, then links the profile.</div>}
    </div>}
  </FormModal>;
}
