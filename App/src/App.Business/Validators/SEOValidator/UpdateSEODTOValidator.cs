using App.Business.DTOs.SEODTOs;
using App.Business.Validators.Commons;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Business.Validators.SEOValidator
{
    public class UpdateSEODTOValidator : BaseEntityValidator<UpdateSEODTO>
    {
        public UpdateSEODTOValidator()
        {
            RuleFor(dto => dto.MetaDescription)
                .NotEmpty().WithMessage("Meta Description is required.")
                .MaximumLength(360).WithMessage("Meta Description must be 360 characters or less.");

            RuleFor(dto => dto.MetaTitle)
                .NotEmpty().WithMessage("Meta Title is required.")
                .MaximumLength(1600).WithMessage("Meta Title must be 160 characters or less.");

            RuleFor(dto => dto.Url)
                .NotEmpty().WithMessage("URL is required for updating an SEO entry.")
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
