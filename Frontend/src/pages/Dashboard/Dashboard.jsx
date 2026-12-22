import { FeeDue, PendingActions } from '../../components/ActionCards';
import TermRegistration from '../../components/TermRegistration';
import { AnnouncementTabs, TodayClasses } from '../../components/CampusWidgets';
import React, { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import {
  FaUserGraduate, FaChalkboardTeacher, FaBuilding, FaBookOpen, FaBook,
  FaCalendarCheck, FaFileAlt, FaPoll, FaPlus, FaUser, FaFileSignature
} from 'react-icons/fa';
import { getDashboardSummary, getFacultySummary, getStudentSummary } from '../../services/DashboardService';
import Spinner from '../../components/Spinner';
import { useAuth } from '../../AuthContext';
import './Dashboard.css';

const Dashboard = () => {
  const { user: currentUser } = useAuth();
  const role = currentUser.role;
  const [dashboardError, setDashboardError] = useState('');

  const [portal, setPortal] = useState(null);
  // Stats wrappers
  const [stats, setStats] = useState({
    students: 0,
    faculty: 0,
    departments: 0,
    courses: 0,
    subjects: 0,
    enrollments: 0,
    attendance: 0,
    exams: 0,
    results: 0
  });

  // Role-specific lists
  const [recentAdmissions, setRecentAdmissions] = useState([]);
  const [recentFaculty, setRecentFaculty] = useState([]);
  const [recentEnrollments, setRecentEnrollments] = useState([]);
  const [upcomingExams, setUpcomingExams] = useState([]);
  const [recentAttendance, setRecentAttendance] = useState([]);

  const summary = portal?.user === currentUser ? portal.data : null;
  const portalError = portal?.user === currentUser ? portal.error : '';

  useEffect(() => {
  const user = currentUser;
  if (user.role === 'Admin') {
    // ---- ADMIN: Real API se data ----
    getDashboardSummary()
      .then((dashboard) => {
        if (!dashboard) throw new Error('Dashboard unavailable.');
        setStats({
          students: dashboard.totalStudents,
          faculty: dashboard.totalFaculties,
          departments: dashboard.totalDepartments,
          courses: dashboard.totalCourses,
          subjects: dashboard.totalSubjects,
          enrollments: dashboard.totalEnrollments,
          attendance: dashboard.totalAttendanceLogs,
          exams: dashboard.scheduledExams,
          results: dashboard.recordedResults
        });

        setRecentAdmissions(dashboard?.recentAdmissions ?? []);
        setRecentFaculty(dashboard?.recentFaculties ?? []);
        setRecentEnrollments(dashboard?.recentEnrollments ?? []);
        setUpcomingExams(dashboard?.upcomingExams ?? []);
        setRecentAttendance(dashboard?.lowAttendanceAlerts ?? []);
      })
      .catch(err => setDashboardError(err.message));

  } else {
    const controller = new AbortController();
    const load = user.role === 'Faculty' ? getFacultySummary : getStudentSummary;
    load(controller.signal).then(data => {
      if (!controller.signal.aborted) setPortal({ user, data: data ?? {} });
    }).catch(err => {
      if (!controller.signal.aborted) setPortal({ user, error: err.message });
    });
    return () => controller.abort();
  }
}, [currentUser]);

  const noRows = (items, count, message) => !items.length && (
    <tr><td colSpan={count} className="text-center py-4 text-secondary small">{message}</td></tr>
  );



  // --- VIEW 1: ADMIN ROLE VIEW ---
  const renderAdminView = () => (
    <>
      {/* 9 Bootstrap Cards */}
      <div className="row g-3 mb-4">
        {[
          { title: "Total Students", value: stats.students, icon: <FaUserGraduate />, color: "primary", link: "/student" },
          { title: "Total Faculty", value: stats.faculty, icon: <FaChalkboardTeacher />, color: "success", link: "/faculty" },
          { title: "Departments", value: stats.departments, icon: <FaBuilding />, color: "info", link: "/department" },
          { title: "Total Courses", value: stats.courses, icon: <FaBookOpen />, color: "warning", link: "/course" },
          { title: "Total Subjects", value: stats.subjects, icon: <FaBook />, color: "primary", link: "/subject" },
          { title: "Total Enrollments", value: stats.enrollments, icon: <FaFileSignature />, color: "success", link: "/enrollment" },
          { title: "Attendance Logs", value: stats.attendance, icon: <FaCalendarCheck />, color: "info", link: "/attendance" },
          { title: "Scheduled Exams", value: stats.exams, icon: <FaFileAlt />, color: "danger", link: "/exam" },
          { title: "Recorded Results", value: stats.results, icon: <FaPoll />, color: "warning", link: "/marks" }
        ].map((c, i) => (
          <div key={i} className="col-12 col-sm-6 col-md-4 col-xl-3">
            <Link to={c.link} className="card-link text-decoration-none">
              <div className="card border-0 shadow-sm rounded-md p-3 bg-secondary card-hover-effect d-flex align-items-center justify-content-between">
                <div>
                  <span className="text-secondary font-xs fw-semibold d-block mb-1 text-uppercase tracking-wider">{c.title}</span>
                  <h3 className="fw-bold m-0 text-primary-text">{c.value}</h3>
                </div>
                <div className={`icon-wrapper bg-${c.color}-light text-${c.color} rounded-circle d-flex align-items-center justify-content-center`}>
                  {c.icon}
                </div>
              </div>
            </Link>
          </div>
        ))}
      </div>

      {/* Lists Row: Tables only */}
      <div className="row g-4 mb-4">
        {/* Recent Students */}
        <div className="col-lg-6">
          <div className="card border-0 shadow-sm rounded-lg p-4 bg-secondary h-100">
            <div className="d-flex justify-content-between align-items-center mb-3">
              <h5 className="fw-bold m-0 text-primary-text">Recent Student Admissions</h5>
              <Link to="/student" className="btn btn-link p-0 text-primary small">View All</Link>
            </div>
            <div className="table-responsive border rounded">
              <table className="table custom-table table-hover table-sm m-0">
                <thead>
                  <tr>
                    <th>Enrollment No</th>
                    <th>Name</th>
                    <th>Email</th>
                    <th>Joined On</th>
                  </tr>
                </thead>
                <tbody>
                  {recentAdmissions.map(s => (
                    <tr key={s.studentId}>
                      <td className="fw-semibold text-primary">{s.enrollmentNumber}</td>
                      <td className="fw-medium">{s.studentName}</td>
                      <td>{s.userEmail || 'N/A'}</td>
                      <td>
                        {new Date(s.createdAt).toLocaleDateString()}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        </div>

        {/* Recent Faculty */}
        <div className="col-lg-6">
          <div className="card border-0 shadow-sm rounded-lg p-4 bg-secondary h-100">
            <div className="d-flex justify-content-between align-items-center mb-3">
              <h5 className="fw-bold m-0 text-primary-text">Recent Faculty Hires</h5>
              <Link to="/faculty" className="btn btn-link p-0 text-primary small">View All</Link>
            </div>
            <div className="table-responsive border rounded">
              <table className="table custom-table table-hover table-sm m-0">
                <thead>
                  <tr>
                    <th>Faculty Code</th>
                    <th>Name</th>
                    <th>Designation</th>
                    <th>Semester</th>
                  </tr>
                </thead>
                <tbody>
                  {recentFaculty.map(f => (
                    <tr key={f.facultyId}>
                      <td className="fw-semibold text-primary">{f.facultyCode}</td>
                      <td className="fw-medium">{f.facultyName}</td>
                      <td>{f.designation}</td>
                      <td>
                        <span className="badge bg-primary-light text-primary font-xs">{f.semesterName}</span>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        </div>

        {/* Recent Enrollments */}
        <div className="col-lg-6">
          <div className="card border-0 shadow-sm rounded-lg p-4 bg-secondary h-100">
            <div className="d-flex justify-content-between align-items-center mb-3">
              <h5 className="fw-bold m-0 text-primary-text">Recent Enrollments</h5>
              <Link to="/enrollment" className="btn btn-link p-0 text-primary small">View All</Link>
            </div>
            <div className="table-responsive border rounded">
              <table className="table custom-table table-hover table-sm m-0">
                <thead>
                  <tr>
                    <th>Student</th>
                    <th>Semester</th>
                    <th>Division</th>
                    <th>Status</th>
                  </tr>
                </thead>
                <tbody>
                  {recentEnrollments.map(e => (
                    <tr key={e.enrollmentId}>
                      <td className="fw-semibold text-primary">{e.studentName}</td>
                      <td className="fw-medium"><span className="badge bg-primary-light text-primary font-xs">{e.semesterName}</span></td>
                      <td>{e.division}</td>
                      <td><span className={`badge badge-status ${e.status ? 'badge-active' : 'badge-inactive'} font-xs`}>
                        {e.status ? 'Active' : 'Inactive'}
                      </span></td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        </div>

        {/* Upcoming Exams */}
        <div className="col-lg-6">
          <div className="card border-0 shadow-sm rounded-lg p-4 bg-secondary h-100">
            <div className="d-flex justify-content-between align-items-center mb-3">
              <h5 className="fw-bold m-0 text-primary-text">Upcoming Exams</h5>
              <Link to="/exam" className="btn btn-link p-0 text-primary small">View All</Link>
            </div>
            <div className="table-responsive border rounded">
              <table className="table custom-table table-hover table-sm m-0">
                <thead>
                  <tr>
                    <th>Exam Name</th>
                    <th>Type</th>
                    <th>Semester</th>
                    <th>Date</th>
                  </tr>
                </thead>
                <tbody>
                  {upcomingExams.map(e => (
                    <tr key={e.examId}>
                      <td className="fw-semibold text-primary">{e.examName}</td>
                      <td className="fw-medium">{e.examType}</td>
                      <td>{e.semesterName || '-'}</td>
                      <td><span className="badge bg-warning-light text-warning font-xs">{new Date(e.examDate).toLocaleDateString()}</span></td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        </div>

        {/* Recent Attendance */}
        <div className="col-12">
          <div className="card border-0 shadow-sm rounded-lg p-4 bg-secondary">
            <div className="d-flex justify-content-between align-items-center mb-3">
              <h5 className="fw-bold m-0 text-primary-text">Recent Attendance Registry Logs</h5>
              <Link to="/attendance" className="btn btn-link p-0 text-primary small">View All</Link>
            </div>
            <div className="table-responsive border rounded">
              <table className="table custom-table table-hover table-sm m-0">
                <thead>
                  <tr>
                    <th>Student</th>
                    <th>Subject</th>
                    <th>Present / Total</th>
                    <th>Attendance %</th>
                  </tr>
                </thead>
                <tbody>
                  {recentAttendance.map(a => (
                    <tr key={a.attendanceId}>
                      <td className="fw-semibold">{a.studentName}</td>
                      <td className="fw-medium">{a.subjectName}</td>
                      <td className="fw-bold">{a.presentLectures} / {a.totalLectures}</td>
                      <td>
                        <span className="badge rounded-pill font-xs bg-danger-light text-danger">
                          {a.attendancePercentage}%
                        </span>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        </div>
      </div>
    </>
  );

  // --- VIEW 2: FACULTY ROLE VIEW ---
  const renderFacultyView = () => {
    const mySubjects = summary.assignedSubjects ?? [];
    const myExams = summary.upcomingExams ?? [];
    const myAtts = summary.recentAttendanceSessions ?? [];

    return (
      <>
        {/* Welcome Card & Stats Grid */}
        <div className="row g-4 mb-4">
          <div className="col-lg-6">
            <div className="card border-0 shadow-sm rounded-lg p-4 bg-secondary h-100 d-flex flex-column justify-content-between">
              <div>
                <div className="d-flex align-items-center gap-3 mb-3">
                  <div className="avatar-placeholder rounded-circle bg-primary-light text-primary d-flex align-items-center justify-content-center fw-bold" style={{ width: '55px', height: '55px', fontSize: '1.25rem' }}>
                    {currentUser ? currentUser.username.charAt(0).toUpperCase() : <FaUser />}
                  </div>
                  <div>
                    <h5 className="fw-bold m-0 text-primary-text">Hello, {currentUser ? currentUser.username : 'Faculty'}!</h5>
                    <span className="badge bg-success-light text-success rounded-pill font-xs">Faculty Portal Access</span>
                  </div>
                </div>
                <p className="text-secondary font-sm">
                  Manage attendance and marks for {currentUser.faculty?.semesterName || "your assigned semester"}.
                </p>
              </div>
              <div className="d-flex gap-2 border-top pt-3 mt-2">
                <Link to="/attendance/take" className="btn btn-primary btn-sm px-3 rounded-md shadow-sm d-flex align-items-center gap-2 btn-hover-effect">
                  <FaCalendarCheck size={12} />
                  <span>Take Attendance</span>
                </Link>
                <Link to="/marks/add" className="btn btn-outline-primary btn-sm px-3 rounded-md d-flex align-items-center gap-2 btn-hover-effect">
                  <FaPlus size={12} />
                  <span>Record Grades</span>
                </Link>
              </div>
            </div>
          </div>

          <div className="col-lg-6">
            <div className="row g-3 h-100">
              <div className="col-6">
                <div className="card border-0 shadow-sm rounded-lg p-3 bg-secondary h-100">
                  <span className="text-secondary font-xs fw-semibold d-block mb-1">Assigned Subjects</span>
                  <h3 className="fw-bold m-0 text-primary-text">{mySubjects.length}</h3>
                  <small className="text-muted mt-1 d-block font-xs">Current semester</small>
                </div>
              </div>
              <div className="col-6">
                <div className="card border-0 shadow-sm rounded-lg p-3 bg-secondary h-100">
                  <span className="text-secondary font-xs fw-semibold d-block mb-1">Total Students</span>
                  <h3 className="fw-bold m-0 text-primary-text">{summary.studentCount ?? 0}</h3>
                  <small className="text-muted mt-1 d-block font-xs">Active enrollments</small>
                </div>
              </div>
              <div className="col-6">
                <div className="card border-0 shadow-sm rounded-lg p-3 bg-secondary h-100">
                  <span className="text-secondary font-xs fw-semibold d-block mb-1">Attendance rate</span>
                  <h3 className="fw-bold m-0 text-success">{summary.averageAttendance ?? 0}%</h3>
                  <small className="text-muted mt-1 d-block font-xs">Average this term</small>
                </div>
              </div>
              <div className="col-6">
                <div className="card border-0 shadow-sm rounded-lg p-3 bg-secondary h-100">
                  <span className="text-secondary font-xs fw-semibold d-block mb-1">Scheduled Exams</span>
                  <h3 className="fw-bold m-0 text-danger">{myExams.length}</h3>
                  <small className="text-muted mt-1 d-block font-xs">Upcoming</small>
                </div>
              </div>
            </div>
          </div>
        </div>

        <AnnouncementTabs />
        <TodayClasses />
        {/* Tabular Lists for Faculty */}
        <div className="row g-4 mb-4">
          {/* Syllabus subjects */}
          <div className="col-lg-6">
            <div className="card border-0 shadow-sm rounded-lg p-4 bg-secondary h-100">
              <h5 className="fw-bold mb-3 text-primary-text">My Assigned Subjects</h5>
              <div className="table-responsive border rounded">
                <table className="table custom-table table-hover table-sm m-0">
                  <thead>
                    <tr>
                      <th>Code</th>
                      <th>Subject Name</th>
                      <th>Credits</th>
                    </tr>
                  </thead>
                  <tbody>
                    {noRows(mySubjects, 3, 'No assigned subjects.')}
                    {mySubjects.map(s => (
                      <tr key={s.subjectId}>
                        <td className="fw-semibold text-primary">{s.subjectCode}</td>
                        <td className="fw-medium">{s.subjectName}</td>
                        <td>{s.credits} Credits</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          </div>

          {/* Exams list */}
          <div className="col-lg-6">
            <div className="card border-0 shadow-sm rounded-lg p-4 bg-secondary h-100">
              <h5 className="fw-bold mb-3 text-primary-text">My Scheduled Exams</h5>
              <div className="table-responsive border rounded">
                <table className="table custom-table table-hover table-sm m-0">
                  <thead>
                    <tr>
                      <th>Exam Name</th>
                      <th>Date</th>
                      <th>Type</th>
                      <th>Status</th>
                    </tr>
                  </thead>
                  <tbody>
                    {noRows(myExams, 4, 'No upcoming exams.')}
                    {myExams.map(e => (
                      <tr key={e.examId}>
                        <td className="fw-medium">{e.examName}</td>
                        <td>{e.examDate?.slice(0, 10)}</td>
                        <td className="fw-bold">{e.examType}</td>
                        <td>
                          <span className="badge rounded font-xs bg-warning-light text-warning">Upcoming
                          </span>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          </div>

          {/* Attendance registers */}
          <div className="col-12">
            <div className="card border-0 shadow-sm rounded-lg p-4 bg-secondary">
              <h5 className="fw-bold mb-3 text-primary-text">Recent Attendance Sheets Taken</h5>
              <div className="table-responsive border rounded">
                <table className="table custom-table table-hover table-sm m-0">
                  <thead>
                    <tr>
                      <th>Date</th>
                      <th>Subject</th>
                      <th>Strength Present</th>
                      <th>Status</th>
                    </tr>
                  </thead>
                  <tbody>
                    {noRows(myAtts, 4, 'No attendance sessions recorded.')}
                    {myAtts.map(a => (
                        <tr key={a.attendanceDate + a.subjectId}>
                          <td className="fw-semibold">{a.attendanceDate?.slice(0, 10)}</td>
                          <td className="fw-medium">{a.subjectName}</td>
                          <td className="fw-bold">{a.present} / {a.total} present</td>
                          <td><span className="badge bg-success-light text-success font-xs">Saved</span></td>
                        </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          </div>
        </div>
      </>
    );
  };

  // --- VIEW 3: STUDENT ROLE VIEW ---
  const renderStudentView = () => {
    const profile = summary.profile ?? {};
    const myAttendance = summary.recentAttendanceLogs ?? [];
    const myExams = summary.upcomingExams ?? [];
    const myGradesHistory = summary.marksHistory ?? [];
    const breakdown = summary.subjectAttendance ?? [];
    return (
      <>
        {/* Welcome Card & Stats Grid */}
        <div className="row g-4 mb-4">
          <div className="col-lg-6">
            <div className="card border-0 shadow-sm rounded-lg p-4 bg-secondary h-100 d-flex flex-column justify-content-between">
              <div>
                <div className="d-flex align-items-center gap-3 mb-3">
                  <div className="avatar-placeholder rounded-circle bg-primary-light text-primary d-flex align-items-center justify-content-center fw-bold" style={{ width: '55px', height: '55px', fontSize: '1.25rem' }}>
                    {currentUser ? currentUser.username.charAt(0).toUpperCase() : <FaUser />}
                  </div>
                  <div>
                    <h5 className="fw-bold m-0 text-primary-text">Welcome back, {currentUser ? currentUser.username : 'Student'}!</h5>
                    <span className="badge bg-info-light text-info rounded-pill font-xs">Student Portal Access</span>
                  </div>
                </div>
                <p className="text-secondary font-sm">
                  Check your attendance, upcoming exams and marks.
                </p>
              </div>
              <div className="d-flex gap-2 border-top pt-3 mt-2">
                <Link to="/profile" className="btn btn-primary btn-sm px-3 rounded-md shadow-sm d-flex align-items-center gap-2 btn-hover-effect">
                  <FaUser size={12} />
                  <span>My Profile Card</span>
                </Link>
              </div>
            </div>
          </div>

          <div className="col-lg-6">
            <div className="row g-3 h-100">
              <div className="col-6">
                <div className="card border-0 shadow-sm rounded-lg p-3 bg-secondary h-100">
                  <span className="text-secondary font-xs fw-semibold d-block mb-1">Enrolled Course</span>
                <h5 className="fw-bold m-0 text-primary-text">{profile.courseName || 'Unassigned'}</h5>
                </div>
              </div>
              <div className="col-6">
                <div className="card border-0 shadow-sm rounded-lg p-3 bg-secondary h-100">
                  <span className="text-secondary font-xs fw-semibold d-block mb-1">Semester</span>
                <h5 className="fw-bold m-0 text-primary-text">{profile.semesterName || 'Unassigned'}</h5>
                </div>
              </div>
              <div className="col-6">
                <div className="card border-0 shadow-sm rounded-lg p-3 bg-secondary h-100">
                  <span className="text-secondary font-xs fw-semibold d-block mb-1">My Attendance Rate</span>
                <h5 className="fw-bold m-0 text-primary-text">{breakdown.some(r => r.totalLectures) ? summary.overallAttendance + '%' : 'No lectures'}</h5>
                </div>
              </div>
              <div className="col-6">
                <div className="card border-0 shadow-sm rounded-lg p-3 bg-secondary h-100">
                  <span className="text-secondary font-xs fw-semibold d-block mb-1">Overall Percentage</span>
                <h5 className="fw-bold m-0 text-primary-text">{summary.overallPercentage == null ? 'No marks' : summary.overallPercentage.toFixed(2) + '%'}</h5>
                </div>
              </div>
            </div>
          </div>
        </div>

        <AnnouncementTabs />
        <TodayClasses />
        <FeeDue />
        <TermRegistration />
        {/* Tabular logs for student */}
        <div className="row g-4 mb-4">
          {/* Attendance sheet */}
          <div className="col-lg-6">
            <div className="card border-0 shadow-sm rounded-lg p-4 bg-secondary h-100">
              <h5 className="fw-bold mb-3 text-primary-text">My Class Attendance Logs</h5>
              <div className="table-responsive border rounded">
                <table className="table custom-table table-hover table-sm m-0">
                  <thead>
                    <tr>
                      <th>Date</th>
                      <th>Subject Name</th>
                      <th>Status</th>
                    </tr>
                  </thead>
                  <tbody>
                    {noRows(myAttendance, 3, 'No attendance recorded.')}
                    {myAttendance.map(h => (
                      <tr key={h.attendanceLogId}>
                        <td className="fw-semibold">{h.attendanceDate?.slice(0, 10)}</td>
                        <td className="fw-medium">{h.subjectName}</td>
                        <td>
                          <span className={h.isPresent ? 'badge bg-success-light text-success font-xs' : 'badge bg-danger-light text-danger font-xs'}>
                            {h.isPresent ? 'Present' : 'Absent'}
                          </span>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          </div>

          {/* Upcoming exams */}
          <div className="col-lg-6">
            <div className="card border-0 shadow-sm rounded-lg p-4 bg-secondary h-100">
              <h5 className="fw-bold mb-3 text-primary-text">My Scheduled Exams</h5>
              <div className="table-responsive border rounded">
                <table className="table custom-table table-hover table-sm m-0">
                  <thead>
                    <tr>
                      <th>Type</th>
                      <th>Exam Title</th>
                      <th>Date</th>
                    </tr>
                  </thead>
                  <tbody>
                    {noRows(myExams, 3, 'No upcoming exams.')}
                    {myExams.map(e => (
                      <tr key={e.examId}>
                        <td className="fw-semibold text-primary">{e.examType}</td>
                        <td className="fw-medium">{e.examName}</td>
                        <td><span className="badge bg-warning-light text-warning font-xs">{e.examDate?.slice(0, 10)}</span></td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          </div>

          <div className="col-12">
            <div className="card border-0 shadow-sm rounded-lg p-4 bg-secondary h-100">
              <h5 className="fw-bold mb-3 text-primary-text">Attendance by Subject</h5>
              <div className="table-responsive border rounded">
                <table className="table custom-table table-hover table-sm m-0">
                  <thead><tr><th>Subject</th><th>Present</th><th>Lectures</th><th>Attendance</th></tr></thead>
                  <tbody>
                    {noRows(breakdown, 4, 'No subject attendance recorded.')}
                    {breakdown.map(r => <tr key={r.subjectId}>
                      <td>{r.subjectName}</td><td>{r.presentLectures}</td><td>{r.totalLectures}</td>
                      <td className={r.totalLectures && r.percentage < 75 ? 'text-danger' : ''}>{r.totalLectures ? r.percentage + '%' : '-'}</td>
                    </tr>)}
                  </tbody>
                </table>
              </div>
            </div>
          </div>
          <div className="col-12">
            <div className="card border-0 shadow-sm rounded-lg p-4 bg-secondary">
              <h5 className="fw-bold mb-3 text-primary-text">My Grade Results History</h5>
              <div className="table-responsive border rounded">
                <table className="table custom-table table-hover table-sm m-0">
                  <thead>
                    <tr>
                      <th>Exam Name</th>
                      <th>Subject</th>
                      <th>Internal</th><th>External</th><th>Total</th><th>Percentage</th>
                    </tr>
                  </thead>
                  <tbody>
                    {myGradesHistory.length > 0 ? (
                      myGradesHistory.map(m => (
                        <tr key={m.marksId}>
                          <td className="fw-medium">{m.examName}</td>
                          <td>{m.subjectName}</td>
                          <td>{m.internalMarks}</td><td>{m.externalMarks}</td>
                          <td className="fw-bold text-primary-text">{m.internalMarks + m.externalMarks}</td>
                          <td>{(m.percentage ?? m.internalMarks + m.externalMarks).toFixed(2)}%</td>
                        </tr>
                      ))
                    ) : (
                      <tr>
                        <td colSpan="6" className="text-center py-4 text-secondary small">No grades recorded for your enrollment ID yet.</td>
                      </tr>
                    )}
                  </tbody>
                </table>
              </div>
            </div>
          </div>
        </div>
      </>
    );
  };

  return (
    <div className="container-fluid p-0">
      <div className="d-flex justify-content-between align-items-center mb-4">
        <div>
          <h3 className="fw-bold mb-1">
            {role === 'Admin' ? 'Admin Dashboard' : role === 'Faculty' ? 'Faculty Portal' : 'Student Portal'}
          </h3>
          <p className="text-secondary small mb-0">Welcome back, {currentUser ? currentUser.username : 'User'}! Academic monitoring interface.</p>
        </div>
      </div>

      {role === 'Admin' && <PendingActions />}
      {role === 'Admin' && dashboardError && <div className="alert alert-danger" role="alert">{dashboardError}</div>}
      {role === 'Admin' && !dashboardError && renderAdminView()}
      {role !== 'Admin' && (portalError ? <div className="alert alert-danger" role="alert">{portalError}</div>
        : !summary ? <Spinner /> : role === 'Faculty' ? renderFacultyView() : renderStudentView())}
    </div>
  );
};

export default Dashboard;
