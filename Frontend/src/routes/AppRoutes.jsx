import Fees from '../pages/Fees';
import { GiveFeedback, AdminFeedback, MyFeedback } from '../pages/Feedback';
import ServiceRequests from '../pages/ServiceRequests';
import SemesterRegistrations from '../pages/SemesterRegistrations';
import CampusManagement from '../pages/CampusManagement';
import { MyTimetable } from '../components/CampusWidgets';
import React, { useEffect } from 'react';
import { Routes, Route, Navigate } from 'react-router-dom';

// Pages
import Login from '../pages/Authentication/Login';
import Signup from '../pages/Authentication/Signup';
import ForgotPassword from '../pages/Authentication/ForgotPassword';
import Profile from '../pages/Authentication/Profile';
import TermRegistration from '../components/TermRegistration';
import Dashboard from '../pages/Dashboard/Dashboard';

import DepartmentList from '../pages/Department/List';
import DepartmentAdd from '../pages/Department/Add';
import DepartmentEdit from '../pages/Department/Edit';

import CourseList from '../pages/Course/List';
import CourseAdd from '../pages/Course/Add';
import CourseEdit from '../pages/Course/Edit';

import SemesterList from '../pages/Semester/List';
import SemesterAdd from '../pages/Semester/Add';
import SemesterEdit from '../pages/Semester/Edit';

import SubjectList from '../pages/Subject/List';
import SubjectAdd from '../pages/Subject/Add';
import SubjectEdit from '../pages/Subject/Edit';

import RoleList from '../pages/Role/List';
import RoleAdd from '../pages/Role/Add';
import RoleEdit from '../pages/Role/Edit';

import UserList from '../pages/User/List';
import UserAdd from '../pages/User/Add';
import UserEdit from '../pages/User/Edit';

import StudentList from '../pages/Student/List';
import StudentAdd from '../pages/Student/Add';
import StudentEdit from '../pages/Student/Edit';
import StudentView from '../pages/Student/View';

import FacultyList from '../pages/Faculty/List';
import FacultyAdd from '../pages/Faculty/Add';
import FacultyEdit from '../pages/Faculty/Edit';

import EnrollmentList from '../pages/Enrollment/List';
import EnrollmentAdd from '../pages/Enrollment/Add';

import AttendanceList from '../pages/Attendance/List';
import AttendanceTake from '../pages/Attendance/Take';

import ExamList from '../pages/Exam/List';
import ExamAdd from '../pages/Exam/Add';

import MarksList from '../pages/Marks/List';
import MarksAdd from '../pages/Marks/Add';

import StudentReport from '../pages/Reports/StudentReport';
import AttendanceReport from '../pages/Reports/AttendanceReport';
import ResultReport from '../pages/Reports/ResultReport';

import NotFound from '../pages/NotFound/NotFound';
import Unauthorized from '../pages/Unauthorized/Unauthorized';
import { useAuth } from '../AuthContext';
import { dashboardFor } from '../services/session';
import ProtectedRoute from './ProtectedRoute';
import MyRecords from '../pages/MyRecords';

function Logout() {
  const { user, logout } = useAuth();
  useEffect(() => { logout(); }, [logout]);
  return user ? null : <Navigate to="/login" replace />;
}

export default function AppRoutes() {
  const { user } = useAuth();
  const home = <Navigate to={dashboardFor(user?.role)} replace />;
  return (
    <Routes>
      <Route path="/login" element={user ? home : <Login />} />
      <Route path="/signup" element={user ? home : <Signup />} />
      <Route path="/forgot-password" element={user ? home : <ForgotPassword />} />
      <Route path="/logout" element={<Logout />} />
      <Route path="/" element={home} />
      <Route path="/dashboard" element={home} />
      <Route element={<ProtectedRoute allowedRoles={['Student', 'Faculty']} />}>
        <Route path="/my-timetable" element={<MyTimetable />} />
      </Route>
      <Route element={<ProtectedRoute allowedRoles={['Admin']} />}>
        <Route path='/timetable' element={<CampusManagement key='slots' slots />} />
        <Route path="/semester-registrations" element={<SemesterRegistrations />} />
        <Route path="/feedback" element={<AdminFeedback />} />
        <Route path="/service-requests" element={<ServiceRequests admin />} />
        <Route path='/fees' element={<Fees admin key='admin' />} />
        <Route path="/dashboard/admin" element={<Dashboard />} />
        <Route path="/department" element={<DepartmentList />} />
        <Route path="/department/add" element={<DepartmentAdd />} />
        <Route path="/department/edit/:id" element={<DepartmentEdit />} />
        <Route path="/course" element={<CourseList />} />
        <Route path="/course/add" element={<CourseAdd />} />
        <Route path="/course/edit/:id" element={<CourseEdit />} />
        <Route path="/semester" element={<SemesterList />} />
        <Route path="/semester/add" element={<SemesterAdd />} />
        <Route path="/semester/edit/:id" element={<SemesterEdit />} />
        <Route path="/subject" element={<SubjectList />} />
        <Route path="/subject/add" element={<SubjectAdd />} />
        <Route path="/subject/edit/:id" element={<SubjectEdit />} />
        <Route path="/role" element={<RoleList />} />
        <Route path="/role/add" element={<RoleAdd />} />
        <Route path="/role/edit/:id" element={<RoleEdit />} />
        <Route path="/user" element={<UserList />} />
        <Route path="/user/add" element={<UserAdd />} />
        <Route path="/user/edit/:id" element={<UserEdit />} />
        <Route path="/student" element={<StudentList />} />
        <Route path="/student/add" element={<StudentAdd />} />
        <Route path="/student/edit/:id" element={<StudentEdit />} />
        <Route path="/student/view/:id" element={<StudentView />} />
        <Route path="/faculty" element={<FacultyList />} />
        <Route path="/faculty/add" element={<FacultyAdd />} />
        <Route path="/faculty/edit/:id" element={<FacultyEdit />} />
        <Route path="/enrollment" element={<EnrollmentList />} />
        <Route path="/enrollment/add" element={<EnrollmentAdd />} />
        <Route path="/exam/add" element={<ExamAdd />} />
      </Route>
      <Route element={<ProtectedRoute allowedRoles={['Faculty']} />}>
        <Route path="/my-feedback" element={<MyFeedback />} />
        <Route path="/dashboard/faculty" element={<Dashboard />} />
      </Route>
      <Route element={<ProtectedRoute allowedRoles={['Student']} />}>
        <Route path="/give-feedback" element={<GiveFeedback />} />
        <Route path="/my-requests" element={<ServiceRequests />} />
        <Route path='/my-fees' element={<Fees key='student' />} />
        <Route path="/registration" element={<TermRegistration />} />
        <Route path="/dashboard/student" element={<Dashboard />} />
      </Route>
      <Route element={<ProtectedRoute />}>
        <Route path="/profile" element={<Profile />} />
        <Route path="/attendance" element={<AttendanceList />} />
        <Route path="/marks" element={user?.role === 'Student' ? <MyRecords showMarks /> : <MarksList />} />
        <Route path="/unauthorized" element={<Unauthorized />} />
        <Route path="*" element={<NotFound />} />
      </Route>
      <Route element={<ProtectedRoute allowedRoles={['Admin', 'Faculty']} />}>
        <Route path="/attendance/take" element={<AttendanceTake />} />
        <Route path="/exam" element={<ExamList />} />
        <Route path="/marks/add" element={<MarksAdd />} />
        <Route path='/announcements' element={<CampusManagement key='notices' />} />
        <Route path="/reports/student" element={<StudentReport />} />
        <Route path="/reports/attendance" element={<AttendanceReport />} />
        <Route path="/reports/result" element={<ResultReport />} />
      </Route>
    </Routes>
  );
}
