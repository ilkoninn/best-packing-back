using App.Business.DTOs.SubscriptionDTOs;
 using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTech.Business.Validators.SubscriptionValidator
{
    public class CreateSubscriptionDTOValidator : AbstractValidator<CreateSubscriptionDTO>
    {
        public CreateSubscriptionDTOValidator()
        {
       }
    }
}
