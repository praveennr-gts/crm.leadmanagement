using System.Collections.Generic;
using Gabriels.CRM.DataAccessLayer.Entities.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Listings
{
    public class AccountSummaryInfo : IEntity
    {
        public int NumberOfSalesInquiries { get; set; }
        public int NumberOfSavedSalesListings { get; set; }
        public string PriceRangeSalesInquiriesSavedListings { get; set; }
        public int NumberOfSavedSalesSearches { get; set; }
        public int NumberOfRentalInquiries { get; set; }
        public int NumberOfSavedRentalListings { get; set; }
        public string PriceRangeRentalInquiriesSavedListings { get; set; }
        public int NumberOfSavedRentalSearches { get; set; }
        public int TotalWebsiteLogins { get; set; }
        public string MostRecentLogin { get; set; }
        public string AreasOfMostInterest { get; set; }
    }
}