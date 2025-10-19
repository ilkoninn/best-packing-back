using App.Business.DTOs.Commons;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Business.DTOs.SlideDTOs
{
    public class UpdateSlideDTO:BaseEntityDTO
    {
        public IFormFile ImageUrl{ get; set; }
    }
}
