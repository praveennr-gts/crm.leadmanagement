using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite
{
    public class CustomPageInfo
    {
        public int? Id { get; set; }

        public string Title { get; set; }

        public string Text { get; set; }

        public bool Enabled { get; set; }

        public DateTime? LastUpdated { get; set; }

        public string PreviewUrl { get; set; }

        public string Uuid { get; set; }
    }
}
