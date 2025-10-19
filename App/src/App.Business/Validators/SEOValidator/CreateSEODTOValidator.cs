using App.Business.DTOs.SEODTOs;
using FluentValidation;

namespace AppTech.Business.Validators.SEOValidator
{
    public class CreateSEODTOValidator : AbstractValidator<CreateSEODTO>
    {
        public CreateSEODTOValidator()
        {
            RuleFor(dto => dto.MetaDescription)
                .NotEmpty().WithMessage("Meta Description is required.")
                .MaximumLength(360).WithMessage("Meta Description must be 360 characters or less.");

            RuleFor(dto => dto.MetaTitle)
                .NotEmpty().WithMessage("Meta Title is required.")
                .MaximumLength(1600).WithMessage("Meta Title must be 160 characters or less.");

            RuleFor(dto => dto.Url)
                .NotEmpty().WithMessage("URL is required.")
                .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _)).WithMessage("URL must be a valid absolute URL.");

            RuleFor(dto => dto.RedirectUrl)
                .Must(url => string.IsNullOrEmpty(url) || Uri.TryCreate(url, UriKind.Absolute, out _))
                .WithMessage("Redirect URL must be a valid absolute URL if provided.");

            RuleFor(dto => dto.MetaTags)
                .MaximumLength(455).WithMessage("Meta Tags must be 455 characters or less.");

            RuleFor(dto => dto.AltText)
                .MaximumLength(300).WithMessage("Alt Text must be 300 characters or less.");
        }
    }
}
