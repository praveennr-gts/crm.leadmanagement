using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Templates
{
    public class TemplateListingSectionInfo : IEntity
    {
        public string Key { get; set; }
        public int Type { get; set; }
        public string Value { get; set; }
    }
}
