using FluentValidation;
using UMS.DTOs;

namespace UMS.Validators
{
    public class CreateMarksDTOValidator : AbstractValidator<CreateMarksDTO>
    {
        public CreateMarksDTOValidator()
        {
            RuleFor(x => x.EnrollmentId)
                .GreaterThan(0)
                .WithMessage("EnrollmentId must be greater than 0.");

            RuleFor(x => x.SubjectId)
                .NotEmpty()
                .WithMessage("SubjectId is required.");

            RuleFor(x => x.ExamId)
                .GreaterThan(0)
                .WithMessage("ExamId must be greater than 0.");

            RuleFor(x => x.ExternalMarks)
                .Must((dto, external) => (long)dto.InternalMarks + external <= 100)
                .WithMessage("Internal and external marks together cannot exceed 100.");

            RuleFor(x => x.InternalMarks)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Internal marks must be greater than or equal to 0.");

            RuleFor(x => x.ExternalMarks)
                .GreaterThanOrEqualTo(0)
                .WithMessage("External marks must be greater than or equal to 0.");
        }
    }

    public class UpdateMarksDTOValidator : AbstractValidator<UpdateMarksDTO>
    {
        public UpdateMarksDTOValidator()
        {
            RuleFor(x => x.EnrollmentId)
                .GreaterThan(0)
                .WithMessage("EnrollmentId must be greater than 0.");

            RuleFor(x => x.SubjectId)
                .NotEmpty()
                .WithMessage("SubjectId is required.");

            RuleFor(x => x.ExamId)
                .GreaterThan(0)
                .WithMessage("ExamId must be greater than 0.");

            RuleFor(x => x.ExternalMarks)
                .Must((dto, external) => (long)dto.InternalMarks + external <= 100)
                .WithMessage("Internal and external marks together cannot exceed 100.");

            RuleFor(x => x.InternalMarks)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Internal marks must be greater than or equal to 0.");

            RuleFor(x => x.ExternalMarks)
                .GreaterThanOrEqualTo(0)
                .WithMessage("External marks must be greater than or equal to 0.");
        }
    }
}
