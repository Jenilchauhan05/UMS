using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UMS.Data;
using UMS.Models;
using Microsoft.EntityFrameworkCore;
using UMS.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace UMS.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _context;
        public DashboardController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet("summary")]
        public async Task<ActionResult<DashboardDTO>> GetDashboardSummary()
        {
            var dashboardData = new DashboardDTO
            {
                TotalStudents = await _context.Students.CountAsync(),
                TotalFaculties = await _context.Faculties.CountAsync(),
                TotalDepartments = await _context.Departments.CountAsync(),
                TotalCourses = await _context.Courses.CountAsync(),
                TotalSubjects = await _context.Subjects.CountAsync(),
                TotalEnrollments = await _context.Enrollments.CountAsync(),
                TotalAttendanceLogs = await _context.AttendanceLogs.CountAsync(),
                ScheduledExams = await _context.Exams.CountAsync(e => e.ExamDate >= DateTime.Now),
                RecordedResults = await _context.Marks.CountAsync(),

                RecentAdmissions = await _context.Students
                    .OrderByDescending(s => s.CreatedAt)
                    .Take(5)
                    .Select(s => new RecentStudentDTO
                    {
                        StudentId = s.StudentId,
                        StudentName = s.StudentName,
                        EnrollmentNumber = s.EnrollmentNo,
                        Photo = s.Photo,

                        CreatedAt = s.CreatedAt
                    })
                    .ToListAsync(),

                RecentFaculties = await _context.Faculties
                    .Include(f => f.Semester)
                    .OrderByDescending(f => f.CreatedAt)
                    .Take(5)
                    .Select(f => new RecentFacultyDTO
                    {
                        FacultyId = f.FacultyId,
                        FacultyName = f.FacultyName,
                        Photo = f.Photo,
                        FacultyCode = f.FacultyCode,
                        Designation = f.Designation,
                        SemesterName = f.Semester!.SemesterName,
                        CreatedAt = f.CreatedAt
                    })
                    .ToListAsync(),

                RecentEnrollments = await _context.Enrollments
                    .Include(e => e.Student)
                    .Include(e => e.Semester)
                    .OrderByDescending(e => e.AdmissionDate)
                    .Take(5)
                    .Select(e => new RecentEnrollmentDTO
                    {
                        EnrollmentId = e.EnrollmentId,
                        StudentName = e.Student!.StudentName,
                        SemesterName = e.Semester!.SemesterName,
                        Division = e.Division,
                        AcademicYear = e.AcademicYear,
                        status = e.Status,
                        AdmissionDate = e.AdmissionDate
                    })
                    .ToListAsync(),

                UpcomingExams = await _context.Exams
                    .Include(e => e.Semester)
                    .Where(e => e.ExamDate >= DateTime.Today)
                    .OrderBy(e => e.ExamDate)
                    .Take(5)
                    .Select(e => new UpcomingExamDTO
                    {
                        ExamId = e.ExamId,
                        ExamName = e.ExamName,
                        ExamType = e.ExamType,
                        SemesterName = e.Semester!.SemesterName,
                        ExamDate = e.ExamDate,
                    })
                    .ToListAsync(),

                LowAttendanceAlerts = await _context.Attendances
                    .Include(a => a.Enrollment)
                        .ThenInclude(e => e!.Student)
                    .Include(a => a.Subject)
                    .Where(a => a.TotalLectures > 0 && 
                        ((double)a.PresentLectures / a.TotalLectures) * 100 < 75)
                    .OrderBy(a => ((double)a.PresentLectures / a.TotalLectures))
                    .Take(5)
                    .Select(a => new LowAttendanceStudentDTO
                    {
                        AttendanceId = a.AttendanceId,
                        EnrollmentId = a.EnrollmentId,
                        StudentName = a.Enrollment!.Student!.StudentName,
                        SubjectName = a.Subject!.SubjectName,
                        PresentLectures = a.PresentLectures,
                        TotalLectures = a.TotalLectures,
                        AttendancePercentage = ((double)a.PresentLectures / a.TotalLectures) * 100
                    })
                    .ToListAsync()
            };
            return Ok(dashboardData);
        }  
    }
}
