using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using UMS.Models;

namespace UMS.Data
{
    public class AppDbContext : DbContext
    {
        private readonly IHttpContextAccessor? _http;
        public AppDbContext(DbContextOptions<AppDbContext> options, IHttpContextAccessor? http = null) : base(options)
        {
            _http = http;
        }

        private ClaimsPrincipal? Principal => _http?.HttpContext?.User;
        public int ActorId => int.TryParse(Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : -1;
        private bool StudentView => Principal?.IsInRole("Student") == true;
        private bool FacultyView => Principal?.IsInRole("Faculty") == true;

        public Task<bool> CanRecordAsync(int enrollmentId, string subjectId, int? examId = null)
        {
            return Enrollments.AnyAsync(e => e.EnrollmentId == enrollmentId && e.Status
                && Faculties.Any(f => f.UserId == ActorId && f.SemesterId == e.SemesterId)
                && Subjects.Any(s => s.SubjectId == subjectId && s.SemesterId == e.SemesterId)
                && (examId == null || Exams.Any(x => x.ExamId == examId && x.SemesterId == e.SemesterId)));
        }
        public DbSet<Announcement> Announcements => Set<Announcement>();
        public DbSet<FeeStructure> FeeStructures => Set<FeeStructure>();
        public DbSet<FeePayment> FeePayments => Set<FeePayment>();
        public DbSet<Feedback> Feedbacks => Set<Feedback>();
        public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();
        public DbSet<SemesterRegistration> SemesterRegistrations => Set<SemesterRegistration>();
        public DbSet<Timetable> Timetables => Set<Timetable>();
        public DbSet<Department> Departments { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Semester> Semesters { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Faculty> Faculties { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<Marks> Marks { get; set; }
        public DbSet<AttendanceLog> AttendanceLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var fees = modelBuilder.Entity<FeeStructure>();
            fees.ToTable("FeeStructure", t => t.HasCheckConstraint("CK_Fee_Amount", "[Amount] > 0"));
            fees.Property(f => f.Amount).HasPrecision(18, 2);
            fees.HasOne<Semester>().WithMany().HasForeignKey(f => f.SemesterId).OnDelete(DeleteBehavior.Restrict);

            var payments = modelBuilder.Entity<FeePayment>();
            payments.ToTable("FeePayment", t => t.HasCheckConstraint("CK_Payment_Amount", "[AmountPaid] > 0"));
            payments.Property(p => p.AmountPaid).HasPrecision(18, 2);
            payments.HasIndex(p => p.ReceiptNumber).IsUnique();
            payments.HasIndex(p => new { p.StudentId, p.FeeStructureId });
            payments.HasOne(p => p.Student).WithMany().HasForeignKey(p => p.StudentId).OnDelete(DeleteBehavior.Restrict);
            payments.HasOne(p => p.FeeStructure).WithMany().HasForeignKey(p => p.FeeStructureId).OnDelete(DeleteBehavior.Restrict);
            payments.HasOne<User>().WithMany().HasForeignKey(p => p.RecordedByUserId).OnDelete(DeleteBehavior.Restrict);
            payments.HasQueryFilter(p => !FacultyView && (!StudentView || p.Student.UserId == ActorId));

            var feedback = modelBuilder.Entity<Feedback>();
            feedback.ToTable("Feedback", t => t.HasCheckConstraint("CK_Feedback_Rating", "[Rating] BETWEEN 1 AND 5"));
            feedback.HasIndex(x => new { x.StudentId, x.FacultyId, x.SubjectId, x.SemesterId }).IsUnique();
            feedback.HasOne(x => x.Student).WithMany().HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
            feedback.HasOne(x => x.Faculty).WithMany().HasForeignKey(x => x.FacultyId).OnDelete(DeleteBehavior.Restrict);
            feedback.HasOne(x => x.Subject).WithMany().HasForeignKey(x => x.SubjectId).OnDelete(DeleteBehavior.Restrict);
            feedback.HasOne<Semester>().WithMany().HasForeignKey(x => x.SemesterId).OnDelete(DeleteBehavior.Restrict);
            feedback.HasQueryFilter(x => (!StudentView || x.Student.UserId == ActorId)
                && (!FacultyView || Faculties.Any(f => f.FacultyId == x.FacultyId && f.UserId == ActorId)));

            var requests = modelBuilder.Entity<ServiceRequest>();
            requests.ToTable("ServiceRequest");
            requests.HasOne(x => x.Student).WithMany().HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
            requests.HasOne<User>().WithMany().HasForeignKey(x => x.ReviewedByUserId).OnDelete(DeleteBehavior.Restrict);
            requests.HasQueryFilter(x => !FacultyView && (!StudentView || x.Student.UserId == ActorId));
            requests.HasIndex(x => new { x.Status, x.RequestType });

            var registrations = modelBuilder.Entity<SemesterRegistration>();
            registrations.ToTable("SemesterRegistration");
            registrations.HasIndex(r => new { r.StudentId, r.SemesterId, r.AcademicYear }).IsUnique();
            registrations.HasOne(r => r.Student).WithMany().HasForeignKey(r => r.StudentId).OnDelete(DeleteBehavior.Restrict);
            registrations.HasOne(r => r.Semester).WithMany().HasForeignKey(r => r.SemesterId).OnDelete(DeleteBehavior.Restrict);
            registrations.HasOne<User>().WithMany().HasForeignKey(r => r.ReviewedByUserId).OnDelete(DeleteBehavior.Restrict);
            registrations.HasQueryFilter(r => !StudentView || r.Student.UserId == ActorId);

            var notices = modelBuilder.Entity<Announcement>();
            notices.ToTable("Announcement");
            notices.HasOne<User>().WithMany().HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            notices.HasOne<Semester>().WithMany().HasForeignKey(x => x.SemesterId).OnDelete(DeleteBehavior.Restrict);
            notices.HasIndex(x => new { x.Type, x.CreatedAt });

            var slots = modelBuilder.Entity<Timetable>();
            slots.ToTable("Timetable");
            slots.HasOne<Semester>().WithMany().HasForeignKey(x => x.SemesterId).OnDelete(DeleteBehavior.Restrict);
            slots.HasOne(x => x.Subject).WithMany().HasForeignKey(x => x.SubjectId).OnDelete(DeleteBehavior.Restrict);
            slots.HasOne(x => x.Faculty).WithMany().HasForeignKey(x => x.FacultyId).OnDelete(DeleteBehavior.Restrict);
            slots.HasIndex(x => new { x.FacultyId, x.DayOfWeek, x.StartTime });
            slots.HasIndex(x => new { x.SemesterId, x.Division, x.DayOfWeek, x.StartTime });
            modelBuilder.Entity<Student>().Property(s => s.Status).HasDefaultValue("On Roll");

            // Scope both detail and list queries before counting, projecting or paging.
            modelBuilder.Entity<Faculty>().HasQueryFilter(f =>
                (!FacultyView && !StudentView) || (FacultyView && f.UserId == ActorId));
            modelBuilder.Entity<Student>().HasQueryFilter(s =>
                !StudentView || s.UserId == ActorId);
            modelBuilder.Entity<Enrollment>().HasQueryFilter(e =>
                (!StudentView || e.Student!.UserId == ActorId) &&
                (!FacultyView || Faculties.Any(f => f.UserId == ActorId && f.SemesterId == e.SemesterId)));
            modelBuilder.Entity<Exam>().HasQueryFilter(x =>
                (!StudentView || Enrollments.Any(e => e.SemesterId == x.SemesterId && e.Student!.UserId == ActorId))
                && (!FacultyView || Faculties.Any(f => f.UserId == ActorId && f.SemesterId == x.SemesterId)));

            modelBuilder.Entity<Marks>().HasQueryFilter(row =>
                (!StudentView || row.Enrollment!.Student!.UserId == ActorId) &&
                (!FacultyView || Faculties.Any(f => f.UserId == ActorId && f.SemesterId == row.Enrollment!.SemesterId)));
            modelBuilder.Entity<Attendance>().HasQueryFilter(row =>
                (!StudentView || row.Enrollment!.Student!.UserId == ActorId) &&
                (!FacultyView || Faculties.Any(f => f.UserId == ActorId && f.SemesterId == row.Enrollment!.SemesterId)));
            modelBuilder.Entity<AttendanceLog>().HasQueryFilter(row =>
                (!StudentView || row.Enrollment!.Student!.UserId == ActorId) &&
                (!FacultyView || Faculties.Any(f => f.UserId == ActorId && f.SemesterId == row.Enrollment!.SemesterId)));

            // Attendance
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Enrollment)
                .WithMany(e => e.Attendances)
                .HasForeignKey(a => a.EnrollmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Subject)
                .WithMany(s => s.Attendances)
                .HasForeignKey(a => a.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            // Marks
            modelBuilder.Entity<Marks>()
                .HasOne(m => m.Enrollment)
                .WithMany(e => e.Marks)
                .HasForeignKey(m => m.EnrollmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Marks>()
                .HasOne(m => m.Subject)
                .WithMany(s => s.Marks)
                .HasForeignKey(m => m.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Marks>()
                .HasOne(m => m.Exam)
                .WithMany(e => e.Marks)
                .HasForeignKey(m => m.ExamId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AttendanceLog>()
                .HasOne(a => a.Subject)
                .WithMany()
                .HasForeignKey(a => a.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
