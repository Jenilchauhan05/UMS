using Microsoft.EntityFrameworkCore;
using UMS.Data;
using UMS.DTOs;

namespace UMS.Services;

public sealed class PortalService(AppDbContext db)
{
    public async Task<ProfileDTO?> ProfileAsync()
    {
        var user = await db.Users.Where(u => u.UserId == db.ActorId && u.IsActive)
            .Select(u => new { u.UserId, u.Email, u.Role!.RoleName }).SingleOrDefaultAsync();
        if (user == null) return null;

        StudentProfileDTO? student = null;
        ResponseFacultyDTO? faculty = null;
        if (user.RoleName == "Student")
        {
            var s = await db.Students.AsNoTracking().FirstOrDefaultAsync(s => s.UserId == user.UserId);
            if (s != null)
            {
                var term = await db.Enrollments.Where(e => e.StudentId == s.StudentId && e.Status)
                    .OrderByDescending(e => e.AdmissionDate).ThenByDescending(e => e.EnrollmentId)
                    .Select(e => new { e.EnrollmentId, e.SemesterId, e.Semester!.SemesterName, e.Semester.Course!.CourseName,
                        e.Semester.Course.Department!.DepartmentName, e.Division, e.RollNo })
                    .FirstOrDefaultAsync();
                student = new(s.StudentId, s.StudentName, s.EnrollmentNo, s.Phone, s.Photo,
                    term?.EnrollmentId, term?.SemesterId, term?.SemesterName, term?.Division, term?.RollNo)
                {
                    CourseName = term?.CourseName, DepartmentName = term?.DepartmentName,
                    DateOfBirth = s.DateOfBirth,
                    Gender = s.Gender,
                    BloodGroup = s.BloodGroup,
                    Address = s.Address,
                    FatherName = s.FatherName,
                    FatherPhone = s.FatherPhone,
                    MotherName = s.MotherName,
                    MotherPhone = s.MotherPhone,
                    Status = s.Status,
                };
            }
        }
        if (user.RoleName == "Faculty")
            faculty = await db.Faculties.Where(f => f.UserId == user.UserId).Select(f => new ResponseFacultyDTO
            {
                FacultyId = f.FacultyId, FacultyName = f.FacultyName, FacultyCode = f.FacultyCode,
                UserId = f.UserId, UserEmail = user.Email, SemesterId = f.SemesterId,
                SemesterName = f.Semester!.SemesterName, Designation = f.Designation, Experience = f.Experience,
                OfficeNumber = f.OfficeNumber, Phone = f.Phone, Photo = f.Photo
            }).FirstOrDefaultAsync();
        return new(user.UserId, user.Email, user.RoleName, student, faculty);
    }

    public Task<List<PortalExamDTO>> UpcomingAsync(string? semesterId) =>
        db.Exams.Where(x => x.SemesterId == semesterId && x.ExamDate >= DateTime.Today)
            .OrderBy(x => x.ExamDate).ThenBy(x => x.ExamId)
            .Select(x => new PortalExamDTO(x.ExamId, x.ExamName, x.ExamType, x.ExamDate, x.SemesterId))
            .ToListAsync();
}
