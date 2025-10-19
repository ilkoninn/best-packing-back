using App.Business.DTOs.SlideDTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Business.Validators.SlideValidator
{
    public class UpdateSlideDTOValidator:AbstractValidator<UpdateSlideDTO>
    {
        public UpdateSlideDTOValidator()
        {
            RuleFor(dto=>dto.Id).NotEmpty();

            RuleFor(dto => dto.ImageUrl)
                     .NotEmpty().WithMessage("Image is required.");
        }
    }
}
