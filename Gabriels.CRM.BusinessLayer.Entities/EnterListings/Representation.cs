using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.EnterListings
{
    public class Representation : IBusinessEntity
    {
        public int IdRepresentation { get; set; }
        public string Name { get; set; }
    }
}
