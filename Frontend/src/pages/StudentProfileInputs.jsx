export default function StudentProfileInputs({ fields, record, errors }) {
  return fields.map(({ key, label, type, maxLength, required, options }) => {
    const value = record?.[key] ?? '';
    const props = {
      id: 'profile-' + key, name: key, required, maxLength,
      className: (options ? 'form-select' : 'form-control') + (errors[key] ? ' is-invalid' : ''),
      defaultValue: options ? value || options[0] : type === 'date' ? value.slice(0, 10) : value,
      'aria-invalid': Boolean(errors[key]),
      'aria-describedby': errors[key] ? key + '-error' : undefined
    };
    return <div className={type === 'textarea' ? 'col-12' : 'col-md-6'} key={key}>
      <label className="form-label" htmlFor={props.id}>{label}{required && ' *'}</label>
      {options ? <select {...props}>{options.map(item => <option key={item}>{item}</option>)}</select>
        : type === 'textarea' ? <textarea {...props} rows={3} />
        : <input {...props} type={type || 'text'} pattern={type === 'tel' ? '[0-9]{10}' : undefined} />}
      {errors[key] && <div id={key + '-error'} className="invalid-feedback">{errors[key]}</div>}
    </div>;
  });
}
