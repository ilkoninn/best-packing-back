using App.Business.DTOs.SubscriptionDTOs;
using App.Business.Validators.Commons;
 
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTech.Business.Validators.SubscriptionValidator
{
    public class UpdateSubscriptionDTOValidator : BaseEntityValidator<UpdateSubscriptionDTO>
    {
        public UpdateSubscriptionDTOValidator()
        { 
        }
    }
}
