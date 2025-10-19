using App.Business.DTOs.SlideDTOs;
using App.Core.Entities;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Business.MappingProfiles
{
    public class SlideMP:Profile
    {
        public SlideMP()
        {
            CreateMap<CreateSlideDTO, Slide>().ReverseMap();

            CreateMap<UpdateSlideDTO, Slide>().ReverseMap();
        }
    }
}
