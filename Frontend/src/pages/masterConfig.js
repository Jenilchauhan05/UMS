import department from '../services/departmentService';
import course from '../services/courseService';
import semester from '../services/semesterService';
import subject from '../services/subjectService';

const description = { key: 'description', label: 'Description', type: 'textarea', optional: true, maxLength: 500 };
const name = entity => ({ key: entity + 'Name', label: 'Name', maxLength: 100 });
const code = entity => ({ key: entity + 'Code', label: 'Code', maxLength: 20 });
const number = (key, label) => ({ key, label, type: 'number' });
const parent = (entity, label) => ({ key: entity + 'Id', label, type: 'select', entity });

export const masters = {
  department: {
    label: 'Department', service: department,
    fields: [code('department'), name('department'), description]
  },
  course: {
    label: 'Course', service: course,
    fields: [parent('department', 'Department'), code('course'), name('course'),
      number('duration', 'Duration (years)'), description]
  },
  semester: {
    label: 'Semester', service: semester,
    fields: [parent('course', 'Course'), number('semesterNumber', 'Semester number'), name('semester')]
  },
  subject: {
    label: 'Subject', service: subject,
    fields: [parent('course', 'Course'), parent('semester', 'Semester'),
      code('subject'), name('subject'), number('credits', 'Credits')]
  }
};

export function prepareValues(entity, values, editing) {
  const body = {};
  const errors = {};
  for (const field of masters[entity].fields) {
    const value = String(values.get(field.key) ?? '').trim();
    if (!field.optional && !value) errors[field.key] = field.label + ' is required.';
    else if (field.type === 'number' && (!Number.isInteger(Number(value)) || Number(value) < 1 || Number(value) > 2147483647))
      errors[field.key] = 'Enter a positive whole number.';
    if (entity === 'subject' && field.key === 'courseId') continue;
    body[field.key] = field.type === 'number' ? Number(value) : value;
  }
  if (Object.keys(errors).length) throw Object.assign(new Error('Check the highlighted fields.'), { errors });
  if (editing) body.isActive = values.get('isActive') === 'true';
  return body;
}

export function optionLabel(type, item) {
  const code = item[type + 'Code'];
  return item[type + 'Name'] + (code ? ' (' + code + ')' : '') + (item.isActive ? '' : ' (inactive)');
}

export function matchingOptions(options, type, courseId) {
  const rows = options[type] ?? [];
  return type === 'semester' && courseId ? rows.filter(s => s.courseId === courseId) : rows;
}
