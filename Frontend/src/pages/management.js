import student from '../services/studentService';
import faculty from '../services/facultyService';
import exam from '../services/examService';
import marks from '../services/marksService';
import enrollment from '../services/enrollmentService';
import subject from '../services/subjectService';
import semester from '../services/semesterService';
import { masterService } from '../services/masterService';

const user = masterService('User', 'userId');
const role = masterService('Role', 'roleId');
const services = { student, faculty, enrollment, exam, marks, subject, semester, user, role };
const text = (key, label, maxLength = 100) => ({ key, label, maxLength });
const num = (key, label, min = 1) => ({ key, label, type: 'number', min });
const ref = (source, label) => ({ key: source + 'Id', label, source });
const account = ref('user', 'User');
const term = ref('semester', 'Semester');
const contact = [{ ...text('phone', 'Phone', 10), type: 'tel' }];
const column = (key, label, sortable = true) => ({ key, label, sortable });
const email = column('userEmail', 'Email', false);
const semesterName = column('semesterName', 'Semester', false);
const studentName = column('studentName', 'Student');

export const management = {
  role: {
    label: 'Role', title: 'Roles', service: role,
    fields: [text('roleName', 'Role name', 50)],
    columns: [column('roleName', 'Role'), column('roleId', 'ID')]
  },
  user: {
    label: 'User', title: 'Users', service: user,
    fields: [{ ...text('email', 'Email'), type: 'email' }, ref('role', 'Role'),
      { ...text('password', 'Password (minimum 6 characters)'), type: 'password' }],
    columns: [column('email', 'Email'), column('roleName', 'Role'),
      { ...column('isActive', 'Status'), render: row => row.isActive ? 'Active' : 'Inactive' }]
  },
  student: {
    label: 'Student', title: 'Students', service: student,
    fields: [account, text('studentName', 'Student name'), num('enrollmentNumber', 'Enrollment number'), ...contact],
    columns: [studentName, column('enrollmentNumber', 'Enrollment no.'), email, column('phone', 'Phone', false),
      { ...column('overallPercentage', 'Overall %', false), render: r => r.overallPercentage == null ? '-' : r.overallPercentage.toFixed(2) + '%' }]
  },
  faculty: {
    label: 'Faculty', title: 'Faculty', service: faculty,
    fields: [account, term, text('facultyCode', 'Faculty code', 20), text('facultyName', 'Faculty name'),
      text('designation', 'Designation'), num('experience', 'Experience (years)', 0), text('officeNumber', 'Office number', 50), ...contact],
    columns: [column('facultyName', 'Faculty'), column('facultyCode', 'Code'), semesterName, column('designation', 'Designation'),
      column('experience', 'Experience'), email]
  },
  enrollment: {
    label: 'Enrollment', title: 'Enrollments', service: enrollment,
    fields: [ref('student', 'Student'), term, text('academicYear', 'Academic year (e.g. 2026-27)', 9),
      text('division', 'Division', 5), num('rollNo', 'Roll number')],
    columns: [studentName, semesterName, column('academicYear', 'Year'), column('division', 'Division', false),
      column('rollNo', 'Roll no.'), { ...column('status', 'Status', false), render: r => r.status ? 'Active' : 'Inactive' }]
  },
  exam: {
    label: 'Exam', title: 'Exams', service: exam,
    fields: [term, text('examName', 'Exam name'), text('examType', 'Exam type'), { key: 'examDate', type: 'date', label: 'Exam date' }],
    columns: [column('examName', 'Exam'), semesterName, column('examType', 'Type'),
      { ...column('examDate', 'Date'), render: r => r.examDate?.slice(0, 10) }]
  },
  marks: {
    label: 'Marks', title: 'Marks', service: marks,
    fields: [ref('enrollment', 'Enrollment'), ref('exam', 'Exam'), ref('subject', 'Subject'),
      num('internalMarks', 'Internal marks', 0), num('externalMarks', 'External marks', 0)],
    columns: [studentName, column('examName', 'Exam'), column('subjectName', 'Subject'),
      column('internalMarks', 'Internal'), column('externalMarks', 'External'),
      { ...column('total', 'Total', false), render: r => r.internalMarks + r.externalMarks },
      { ...column('percentage', 'Percentage', false), render: r => (r.percentage ?? r.internalMarks + r.externalMarks).toFixed(2) + '%' }]
  }
};

export const optionText = {
  user: r => r.email,
  role: r => r.roleName,
  student: r => r.studentName + ' (' + r.enrollmentNumber + ')',
  semester: r => [r.courseName, r.semesterName].filter(Boolean).join(' / '),
  enrollment: r => [r.studentName, r.semesterName, r.academicYear, r.division, 'Roll ' + r.rollNo, '#' + r.enrollmentId].join(' / '),
  exam: r => r.examName + ' (' + r.examType + ')',
  subject: r => r.subjectName + ' (' + r.subjectCode + ')'
};

export async function loadForm(entity, id, signal) {
  const config = management[entity];
  const sources = config.fields.map(f => f.source).filter(Boolean);
  if (sources.includes('user')) sources.push(entity, 'role');
  const [record, pairs] = await Promise.all([
    id ? config.service.get(id, signal) : null,
    Promise.all(sources.map(async key => [key, await services[key].options(signal)]))
  ]);
  const options = Object.fromEntries(pairs);
  if (options.user) {
    const taken = new Set(options[entity].map(r => r.userId));
    options.user = options.user.filter(r => r.userId === record?.userId ||
      (r.roleName === config.label && r.isActive && !taken.has(r.userId)));
  }
  if (options.enrollment) options.enrollment = options.enrollment.filter(r => r.status || r.enrollmentId === record?.enrollmentId);
  return { record, options };
}

export async function createAccount(form, roleId) {
  return user.create({ roleId, email: form.get('email').trim(), password: form.get('password') });
}

export function choices(source, options, enrollmentId) {
  const rows = options[source];
  if (!['exam', 'subject'].includes(source)) return rows;
  const selected = options.enrollment.find(r => String(r.enrollmentId) === String(enrollmentId));
  return rows.filter(r => r.semesterId === selected?.semesterId);
}

export function valuesFor(entity, form, editing) {
  const body = {};
  const errors = {};
  for (const field of management[entity].fields) {
    const raw = String(form.get(field.key) ?? '');
    const value = field.type === 'password' ? raw : raw.trim();
    if (editing && field.type === 'password' && !value) continue;
    if (field.source === 'user' && value === 'new') continue;
    const numeric = field.type === 'number' || ['user', 'exam', 'enrollment', 'role'].includes(field.source);
    if (!field.optional && !value) errors[field.key] = field.label + ' is required.';
    else if (numeric && (!Number.isInteger(+value) || +value < (field.min ?? 1) || +value > 2147483647))
      errors[field.key] = 'Enter a valid whole number.';
    body[field.key] = numeric ? +value : value;
  }
  if (entity === 'user' && editing) body.isActive = form.get('isActive') === 'true';
  if (entity === 'enrollment' && editing) body.status = form.get('status') === 'true';
  if (entity === 'marks' && body.internalMarks + body.externalMarks > 100)
    errors.externalMarks = 'Internal and external marks together cannot exceed 100.';
  if (Object.keys(errors).length) throw Object.assign(new Error('Check the highlighted fields.'), { errors });
  return body;
}
