using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.EnterListings
{
    public class RecentlyEnteredLocationInfo : IEntity
    {
        public string AddrCountry { get; set; }
        public string AddrCity { get; set; }
        public string AddrState { get; set; }
    }
}
