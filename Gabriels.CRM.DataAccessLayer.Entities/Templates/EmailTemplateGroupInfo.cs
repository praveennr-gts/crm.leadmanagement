using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Templates
{
    public class EmailTemplateGroupInfo : IEntity
    {
        public int IdEmailTemplateGroup { get; set; }
        public string Name { get; set; }
    }
}
