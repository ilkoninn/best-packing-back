using App.Business.DTOs.SubscriptionDTOs;
using App.Core.Entities;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Business.MappingProfiles
{
    public class SubscriptionMP : Profile
    {
        public SubscriptionMP()
        {
            // Create Subscription

            CreateMap<CreateSubscriptionDTO, Subscription>().ReverseMap();

            // Update Subscription

            CreateMap<UpdateSubscriptionDTO, Subscription>().ReverseMap();
        }
    }
}
