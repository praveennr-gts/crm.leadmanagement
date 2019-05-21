using System;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing.Elements
{
    public class OpenHouse
    {
        public DateTimeOffset From { get; set; }

        public DateTimeOffset To { get; set; }

        public bool? RequiresAppointment { get; set; }

        public string Custom { get; set; }
    }
}