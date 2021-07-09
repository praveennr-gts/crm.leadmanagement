using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Templates
{
    public class EventTemplateAssociationInfo : IEntity
    {
        public int IdEmailTemplate { get; set; }
        public string Name { get; set; }
        public int IdEventType { get; set; }
        public string Description { get; set; }
    }
}
