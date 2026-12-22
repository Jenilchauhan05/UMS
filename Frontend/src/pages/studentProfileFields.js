const contacts = [
  { key: 'bloodGroup', label: 'Blood group', maxLength: 10 },
  { key: 'fatherName', label: "Father's name", maxLength: 100 },
  { key: 'fatherPhone', label: "Father's phone", type: 'tel', maxLength: 10 },
  { key: 'motherName', label: "Mother's name", maxLength: 100 },
  { key: 'motherPhone', label: "Mother's phone", type: 'tel', maxLength: 10 },
  { key: 'address', label: 'Address', type: 'textarea', maxLength: 300 }
];

export const adminProfileFields = [
  { key: 'dateOfBirth', label: 'Date of birth', type: 'date' },
  { key: 'gender', label: 'Gender', maxLength: 30 },
  { key: 'status', label: 'Status', options: ['On Roll', 'Passed Out', 'Detained', 'Dropped'] },
  ...contacts
];

export const studentContactFields = [
  { key: 'phone', label: 'Phone', type: 'tel', maxLength: 10, required: true },
  ...contacts
];

export function profileValues(form, fields) {
  const values = {};
  for (const { key } of fields) {
    if (form.has(key)) values[key] = String(form.get(key)).trim() || null;
  }
  return values;
}

export function displayField(record, field) {
  const value = record[field.key];
  return (field.type === 'date' ? value?.slice(0, 10) : value) || '-';
}
