using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Templates
{
    public class TemplateListingSection : IBusinessEntity
    {
        public string Key { get; set; }
        public int Type { get; set; }
        public string Value { get; set; }
    }
}
