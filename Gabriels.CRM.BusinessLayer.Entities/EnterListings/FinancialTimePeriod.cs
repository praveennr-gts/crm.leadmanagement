using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.EnterListings
{
    public class FinancialTimePeriod : IBusinessEntity
    {
        public int IdTimePeriod { get; set; }
        public string Name { get; set; }
    }
}
