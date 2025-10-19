using App.Core.Entities.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Core.Entities
{
    public class SeoData:BaseEntity,IAuditedEntity
    {
        public string MetaDescription { get; set; }
        public string MetaTitle { get; set; }
        public string AltText { get; set; }
        public string AnchorText { get; set; }
        public string MetaTags { get; set; }
        public string Url { get; set; }
        public string RedirectUrl { get; set; }
        //base fields
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public bool IsDeleted { get; set; }
    }

}
