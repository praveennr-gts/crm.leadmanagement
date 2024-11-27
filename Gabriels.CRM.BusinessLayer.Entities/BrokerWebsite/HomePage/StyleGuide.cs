using Gabriels.CRM.BusinessLayer.Entities.Base;
using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite.HomePage
{
    public class StyleGuide
    {
        public int IdWebsite { get; set; }
        public List<string> Colors { get; set; }
        public Fonts Fonts { get; set; }
    }
}
