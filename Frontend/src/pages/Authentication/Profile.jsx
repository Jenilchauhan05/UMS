import { useEffect, useState } from 'react';
import Breadcrumb from '../../components/Breadcrumb/Breadcrumb';
import Spinner from '../../components/Spinner';
import FormModal from '../../components/FormModal';
import { useToast } from '../../components/ToastProvider';
import { getProfile, updateProfile, uploadProfilePhoto } from '../../services/profileService';
import { adminProfileFields, studentContactFields, displayField, profileValues } from '../studentProfileFields';
import StudentProfileInputs from '../StudentProfileInputs';

export default function Profile() {
  const toast = useToast();
  const [editing, setEditing] = useState(false);
  const [profile, setProfile] = useState(null);
  const [error, setError] = useState('');
  const [retry, setRetry] = useState(0);
  const [saving, setSaving] = useState(false);
  const [photoError, setPhotoError] = useState('');
  const [saved, setSaved] = useState(false);
  const [broken, setBroken] = useState(false);
  useEffect(() => {
    const controller = new AbortController();
    const { signal } = controller;
    getProfile(signal).then(data => {
      if (!data) throw new Error('Profile unavailable.');
      if (!signal.aborted) setProfile(data);
    }).catch(err => { if (!signal.aborted) setError(err.message); });
    return () => controller.abort();
  }, [retry]);
  if (error) return <div className="alert alert-danger" role="alert">{error}
    <button className="btn btn-link" onClick={() => { setError(''); setRetry(n => n + 1); }}>Retry</button></div>;
  if (!profile) return <Spinner />;

  const { email, role, student, faculty } = profile;
  const name = student?.studentName || faculty?.facultyName || email;
  const photo = student?.photo || faculty?.photo;
  async function upload(event) {
    const file = event.target.files?.[0];
    event.target.value = '';
    if (!file || saving) return;
    setSaved(false);
    setPhotoError('');
    if (!['image/jpeg', 'image/png', 'image/webp'].includes(file.type) || file.size > 5 * 1024 * 1024) {
      setPhotoError('Choose a JPEG, PNG or WebP image up to 5 MB.');
      return;
    }
    setSaving(true);
    try {
      const result = await uploadProfilePhoto(file);
      const key = role === 'Student' ? 'student' : 'faculty';
      setProfile(p => ({ ...p, [key]: { ...p[key], photo: result.photo } }));
      setBroken(false);
      setSaved(true);
    } catch (err) {
      setPhotoError(err.message);
    } finally {
      setSaving(false);
    }
  }
  async function saveContacts(form) {
    const changes = profileValues(form, studentContactFields);
    const updated = await updateProfile(changes);
    setProfile(updated);
    toast('Profile updated.');
  }
  const fields = [['Email', email], ['Role', role]];
  if (student) fields.push(['Enrollment number', student.enrollmentNumber], ['Phone', student.phone],
    ['Department', student.departmentName], ['Course', student.courseName], ['Semester', student.semesterName], ['Division', student.division], ['Roll number', student.rollNo]);
  if (student) fields.push(...adminProfileFields.filter(f => f.key !== 'status').map(f => [f.label, displayField(student, f)]));
  if (faculty) fields.push(['Faculty code', faculty.facultyCode], ['Designation', faculty.designation],
    ['Semester', faculty.semesterName], ['Experience (years)', faculty.experience],
    ['Office number', faculty.officeNumber], ['Phone', faculty.phone]);

  return <div className="container-fluid p-0">
    <div className="mb-4">
      <h3 className="fw-bold mb-1">My Profile</h3>
      <Breadcrumb items={[{ label: 'Settings', link: '#' }, { label: 'My Profile', link: '/profile' }]} />
    </div>
    <div className="row g-4">
      <div className="col-lg-4">
        <div className="card border-0 shadow rounded-lg p-4 text-center bg-secondary">
          {photo && !broken ? <img src={photo} alt="Profile" referrerPolicy="no-referrer" onError={() => setBroken(true)}
            className="rounded-circle mx-auto my-3 border object-fit-cover shadow-sm" width="95" height="95" /> :
            <div className="avatar-placeholder rounded-circle mx-auto my-3 d-flex align-items-center justify-content-center bg-primary-light text-primary"
              style={{ width: '95px', height: '95px', fontSize: '2.5rem', fontWeight: '700' }}>{name?.trim().split(/\s+/).slice(0, 2).map(part => part[0]).join('').toUpperCase()}</div>}
          {((role === 'Student' && student) || (role === 'Faculty' && faculty)) && <div className="mb-3">
            <label className="form-label fw-semibold" htmlFor="profile-photo">{saving ? 'Saving...' : photo ? 'Change photo' : 'Add photo'}</label>
            <input type="file" id="profile-photo" accept="image/jpeg,image/png,image/webp"
              disabled={saving} onChange={upload} className="form-control form-control-sm" />
            <small className="text-secondary">JPEG, PNG or WebP up to 5 MB. Selecting a file saves it.</small>
            {photoError && <div role="alert" className="text-danger small">{photoError}</div>}
            {saved && <div role="status" className="text-success small">Photo saved.</div>}
          </div>}
          <h4 className="fw-bold m-0 mt-2 text-break">{name}</h4>
          {student && <>
            <p className="text-secondary small mt-2 mb-1">{[student.courseName, student.semesterName].filter(Boolean).join(' / ')}</p>
            <div className="mb-2"><span className={'badge badge-status ' + (student.status === 'On Roll' ? 'badge-active' : 'badge-inactive')}>
              {student.status || 'On Roll'}</span></div>
          </>}
          <p className="text-secondary small mb-3 text-break">{email}</p>
          <div className="badge bg-primary-light text-primary px-3 py-2 rounded-pill font-xs fw-semibold mb-2">{role}</div>
        </div>
      </div>
      <div className="col-lg-8">
        <div className="card border-0 shadow rounded-lg p-4 bg-secondary">
          {role === 'Student' && student ? <div className="d-flex align-items-center justify-content-between mb-4 border-bottom pb-2">
            <h5 className="fw-bold mb-0">Account Details</h5>
            <button type="button" className="btn btn-primary btn-sm px-3 rounded-md" disabled={saving}
              onClick={() => setEditing(true)}>Edit profile</button>
            {editing && <FormModal show size="lg" title="Edit profile" onClose={() => setEditing(false)} onSave={saveContacts}>
              {errors => <div className="row g-3">
                <StudentProfileInputs fields={studentContactFields} record={student} errors={errors} />
              </div>}
            </FormModal>}
          </div> : <h5 className="fw-bold mb-4 border-bottom pb-2">Account Details</h5>}
          {role !== 'Admin' && !faculty && !student && <p role="status">Your profile has not been linked yet. Contact an administrator.</p>}
          {student && !student.enrollmentId && <p role="status">No active enrollment.</p>}
          <dl className="row mb-0">{fields.map(([label, value]) => <div key={label} className="col-md-6 mb-3">
            <dt className="small text-secondary">{label}</dt><dd className="text-break">{value === '' ? '-' : value ?? '-'}</dd>
          </div>)}</dl>
        </div>
      </div>
    </div>
  </div>;
}
