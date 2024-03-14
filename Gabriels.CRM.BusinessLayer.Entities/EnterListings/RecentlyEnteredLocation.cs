using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.EnterListings
{
    public class RecentlyEnteredLocation : IBusinessEntity
    {
        public string AddrCountry { get; set; }
        public string AddrCity { get; set; }
        public string AddrState { get; set; }
    }
}
