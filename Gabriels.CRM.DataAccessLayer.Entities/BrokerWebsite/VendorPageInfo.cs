using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite
{
    public class VendorPageInfo
    {
        public int? Id { get; set; }

        public string Title { get; set; }

        public string Text { get; set; }

        public bool Enabled { get; set; }

        public DateTime? LastUpdated { get; set; }

        public string PreviewImage { get; set; }

        public string Source { get; set; }
    }
}
