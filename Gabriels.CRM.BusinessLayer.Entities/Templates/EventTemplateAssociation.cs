using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Templates
{
    public class EventTemplateAssociation : IBusinessEntity
    {
        public int IdEmailTemplate { get; set; }
        public string Name { get; set; }
        public int IdEventType { get; set; }
        public string Description { get; set; }
    }
}
