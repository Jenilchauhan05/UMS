using FluentValidation;
using UMS.DTOs;

namespace UMS.Validators
{
    public class CreateExamDTOValidator : AbstractValidator<CreateExamDTO>
    {
        private static readonly string[] AllowedExamTypes = ["Midterm", "Final", "Unit Test", "Practical"];

        public CreateExamDTOValidator()
        {
            RuleFor(x => x.SemesterId)
                .NotEmpty()
                .WithMessage("SemesterId is required.");

            RuleFor(x => x.ExamName)
                .NotEmpty()
                .WithMessage("Exam name is required.")
                .MaximumLength(100)
                .WithMessage("Exam name cannot exceed 100 characters.");

            RuleFor(x => x.ExamType)
                .NotEmpty()
                .WithMessage("Exam type is required.")
                .Must(x => AllowedExamTypes.Contains(x, StringComparer.OrdinalIgnoreCase))
                .WithMessage($"Exam type must be one of: {string.Join(", ", AllowedExamTypes)}.");
        }
    }

    public class UpdateExamDTOValidator : AbstractValidator<UpdateExamDTO>
    {
        private static readonly string[] AllowedExamTypes = ["Midterm", "Final", "Unit Test", "Practical"];

        public UpdateExamDTOValidator()
        {
            RuleFor(x => x.SemesterId)
                .NotEmpty()
                .WithMessage("SemesterId is required.");

            RuleFor(x => x.ExamName)
                .NotEmpty()
                .WithMessage("Exam name is required.")
                .MaximumLength(100)
                .WithMessage("Exam name cannot exceed 100 characters.");

            RuleFor(x => x.ExamType)
                .NotEmpty()
                .WithMessage("Exam type is required.")
                .Must(x => AllowedExamTypes.Contains(x, StringComparer.OrdinalIgnoreCase))
                .WithMessage($"Exam type must be one of: {string.Join(", ", AllowedExamTypes)}.");
        }
    }
}
