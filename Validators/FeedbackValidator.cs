using FluentValidation;
using UMS.DTOs;

namespace UMS.Validators;

public class CreateFeedbackValidator : AbstractValidator<CreateFeedbackDTO>
{
    public CreateFeedbackValidator()
    {
        RuleFor(x => x.FacultyId).NotEmpty();
        RuleFor(x => x.SubjectId).NotEmpty();
        RuleFor(x => x.Rating).InclusiveBetween(1, 5);
        RuleFor(x => x.Comment).MaximumLength(500);
    }
}
