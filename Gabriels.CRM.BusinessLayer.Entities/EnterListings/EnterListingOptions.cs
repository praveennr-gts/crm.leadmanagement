using Gabriels.CRM.BusinessLayer.Entities.Account.AdminTool;
using Gabriels.CRM.BusinessLayer.Entities.Base;
using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.EnterListings
{
    public class EnterListingOptions : IBusinessEntity
    {
        public IEnumerable<ListingType> ListingTypes { get; set; }
        public IEnumerable<ListingStatus> ListingStatuses { get; set; }
        public IEnumerable<ListingPropertyType> ListingPropertyTypes { get; set; }
        public IEnumerable<FinancialTimePeriod> FinancialTimePeriods { get; set; }
        public IEnumerable<OpenhouseTime> OpenhouseTimes { get; set; }
        public IEnumerable<OpenhouseType> OpenhouseTypes { get; set; }
        public IEnumerable<PhoneType> PhoneTypes { get; set; }
        public IEnumerable<Language> Languages { get; set; }
        public IEnumerable<Country> Countries { get; set; }
        public IEnumerable<AmenitiesCategory> AmenitiesCategories { get; set; }
        public IEnumerable<Representation> Representations { get; set; }
        public RecentlyEnteredLocation RecentlyEnteredLocation { get; set; }
    }
}
