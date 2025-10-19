using App.Business.DTOs.SEODTOs;
using App.Core.Entities;
using AutoMapper;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Business.MappingProfiles
{
    public class SEOMP:Profile
    {
        public SEOMP()
        {
            //Create
            CreateMap<CreateSEODTO,SeoData>().ReverseMap();

            //Update
            CreateMap<UpdateSEODTO,SeoData>().ReverseMap();
        }
    }
}
