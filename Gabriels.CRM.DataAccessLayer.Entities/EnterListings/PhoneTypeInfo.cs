using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.EnterListings
{
    public class PhoneTypeInfo : IEntity
    {
        public int IdPhoneType { get; set; }
        public string Name { get; set; }
    }
}
