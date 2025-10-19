using App.Business.DTOs.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Business.DTOs.SEODTOs
{
    public class UpdateSEODTO:BaseEntityDTO
    {
        public string MetaDescription { get; set; }
        public string MetaTitle { get; set; }
        public string AltText { get; set; }
        public string AnchorText { get; set; }
        public string MetaTags { get; set; }
        public string Url { get; set; }
        public string RedirectUrl { get; set; }
    }
}
