using System;

namespace Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite
{
    public class CustomPage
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
