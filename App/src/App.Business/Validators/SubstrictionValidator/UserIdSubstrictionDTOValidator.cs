using App.Business.DTOs.SubscriptionDTOs;
using App.Business.Validators.Commons;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Business.Validators.SubscriptionValidator
{
    public class UserIdSubscriptionDTOValidator : AbstractValidator<UserIdSubscriptionDTO>
    {
        public UserIdSubscriptionDTOValidator()
        {
            RuleFor(x => x.userId)
                .NotEmpty().WithMessage("User id is required");
        }
    }
}
