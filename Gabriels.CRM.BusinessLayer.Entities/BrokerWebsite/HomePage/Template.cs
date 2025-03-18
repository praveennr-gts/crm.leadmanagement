using Gabriels.CRM.BusinessLayer.Entities.Base;
using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite.HomePage
{
    public class Template
    {
        public int TemplateId { get; set; }
        public List<string> Colors { get; set; }
        public Fonts Fonts { get; set; }
        public int? IdCategory { get; set; }
        public string Title { get; set; }
        public bool UserTheme { get; set; }
        public bool? IsCurrentTemplate { get; set; }
        public string Sections { get; set; }
        public int? Updated { get; set; }
        public int? Created { get; set; }
        public int? Activated { get; set; }
        public string PreviewImage { get; set; }
    }
}
