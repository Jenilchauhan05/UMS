using FluentValidation;
using UMS.DTOs;

namespace UMS.Validators
{
    public class StudentAttendanceEntryDTOValidator : AbstractValidator<StudentAttendanceEntryDTO>
    {
        public StudentAttendanceEntryDTOValidator()
        {
            RuleFor(x => x.EnrollmentId)
                .GreaterThan(0)
                .WithMessage("EnrollmentId must be greater than 0.");
        }
    }

    public class MarkAttendanceDTOValidator : AbstractValidator<MarkAttendanceDTO>
    {
        public MarkAttendanceDTOValidator()
        {
            RuleFor(x => x.SubjectId)
                .NotEmpty()
                .WithMessage("SubjectId is required.");

            RuleFor(x => x.AttendanceDate)
                .NotEmpty()
                .WithMessage("Attendance date is required.")
                .LessThanOrEqualTo(_ => DateTime.Today)
                .WithMessage("Attendance date cannot be in the future.");

            RuleFor(x => x.Entries)
                .NotEmpty()
                .WithMessage("Attendance entries list cannot be empty.");

            RuleFor(x => x.Entries)
                .Must(entries => entries == null || entries.All(e => e != null)
                    && entries.Select(e => e.EnrollmentId).Distinct().Count() == entries.Count)
                .WithMessage("Each enrollment must appear exactly once.");

            RuleForEach(x => x.Entries)
                .SetValidator(new StudentAttendanceEntryDTOValidator());
        }
    }

    public class UpdateAttendanceLogDTOValidator : AbstractValidator<UpdateAttendanceLogDTO>
    {
        public UpdateAttendanceLogDTOValidator()
        {
        }
    }
}
