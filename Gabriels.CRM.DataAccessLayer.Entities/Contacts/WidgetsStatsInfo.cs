using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
    public class WidgetsStatsInfo
    {
        public int NewLeadsCount { get; set; }

        public string LatestNews { get; set; }

        public int NewInquiriesCount { get; set; }

        public int NewExclusiveListingsCount { get; set; }

        public int UpcomingEventsCount { get; set; }

        public int SalesCount { get; set; }
    }
}
