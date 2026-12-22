import { useEffect, useState } from 'react';
import FormModal from '../components/FormModal';
import Modal from '../components/Modal/Modal';
import Spinner from '../components/Spinner';
import { masters, matchingOptions, optionLabel, prepareValues } from './masterConfig';

export default function MasterEditor({ entity, id, options, onClose, onSaved }) {
  const { service, label } = masters[entity];
  const [record, setRecord] = useState(null);
  const [failure, setFailure] = useState('');
  const title = (id ? 'Edit ' : 'Add ') + label;
  useEffect(() => {
    if (!id) return;
    const controller = new AbortController();
    service.get(id, controller.signal)
      .then(data => { if (!controller.signal.aborted) setRecord(data); })
      .catch(err => { if (!controller.signal.aborted) setFailure(err.message); });
    return () => controller.abort();
  }, [service, id]);

  if (id && !record) return <Modal show title={title} onClose={onClose}>
    {failure ? <div role="alert" className="alert alert-danger">{failure}</div> : <Spinner />}
  </Modal>;

  async function save(form) {
    const body = prepareValues(entity, form, Boolean(id));
    try {
      if (id) await service.update(id, body);
      else await service.create(body);
    } catch (err) {
      if (err.status === 400 && typeof err.errors === 'string') {
        const field = masters[entity].fields.find(f =>
          f.entity ? err.message.toLowerCase().includes(f.entity) : err.message.toLowerCase().includes(f.label.toLowerCase()));
        if (field) err.errors = { [field.key]: err.message };
      }
      throw err;
    }
    onSaved(label + (id ? ' updated.' : ' created.'));
  }

  return <Fields entity={entity} title={title} options={options} record={record} onClose={onClose} save={save} />;
}

function Fields({ entity, title, options, record, onClose, save }) {
  const [course, setCourse] = useState(record?.courseId ??
    options.semester?.find(s => s.semesterId === record?.semesterId)?.courseId ?? '');
  const [semester, setSemester] = useState(record?.semesterId ?? '');
  const fields = [...masters[entity].fields];
  if (record) fields.push({ key: 'isActive', label: 'Status', type: 'status' });

  return <FormModal show title={title} onClose={onClose} onSave={save}>
    {errors => fields.map(({ key, label, type, entity: parent, maxLength, optional }) => {
      const props = {
        name: key, id: 'master-' + key, required: !optional,
        className: (parent || type === 'status' ? 'form-select' : 'form-control') + (errors[key] ? ' is-invalid' : ''),
        'aria-invalid': Boolean(errors[key])
      };
      const value = record?.[key] ?? '';
      let control;
      if (parent) {
        const binding = parent === 'course' ? { value: course, onChange: e => {
          setCourse(e.target.value);
          setSemester('');
        } } : parent === 'semester' ? { value: semester, onChange: e => setSemester(e.target.value) }
          : { defaultValue: value };
        const rows = matchingOptions(options, parent, course);
        const waiting = parent === 'semester' && !course;
        control = <select {...props} {...binding} disabled={waiting}>
          <option value="">{waiting ? 'Select a course first' : rows.length ? 'Select ' + label : 'No options available'}</option>
          {!waiting && rows.map(row => <option key={row[key]} value={row[key]}>{optionLabel(parent, row)}</option>)}
        </select>;
      } else if (type === 'status') {
        control = <select {...props} defaultValue={String(value)}>
          <option value="true">Active</option><option value="false">Inactive</option>
        </select>;
      } else if (type === 'textarea') {
        control = <textarea {...props} defaultValue={value} maxLength={maxLength} rows={3} />;
      } else {
        control = <input {...props} type={type || 'text'} defaultValue={value} maxLength={maxLength}
          min={type === 'number' ? 1 : undefined} />;
      }
      return <div key={key} className="mb-3">
        <label className="form-label" htmlFor={props.id}>{label}{!optional && ' *'}</label>
        {control}
        {errors[key] && <div className="invalid-feedback">{errors[key]}</div>}
      </div>;
    })}
  </FormModal>;
}
