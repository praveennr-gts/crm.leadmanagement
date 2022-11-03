using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.EnterListings
{
    public class FinancialTimePeriodInfo : IEntity
    {
        public int IdTimePeriod { get; set; }
        public string Name { get; set; }
    }
}
