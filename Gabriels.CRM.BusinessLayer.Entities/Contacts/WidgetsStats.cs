using System;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
    public class WidgetsStats
    {
        public int NewLeadsCount { get; set; }

        public string LatestNews { get; set; }

        public int NewInquiriesCount { get; set; }

        public int NewExclusiveListingsCount { get; set; }

        public int UpcomingEventsCount { get; set; }

        public int SalesCount { get; set; }
    }
}