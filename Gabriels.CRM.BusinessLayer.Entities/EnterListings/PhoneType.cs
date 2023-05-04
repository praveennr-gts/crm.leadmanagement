using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.EnterListings
{
    public class PhoneType : IBusinessEntity
    {
        public int IdPhoneType { get; set; }
        public string Name { get; set; }
    }
}
