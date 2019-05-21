using System.Collections.Generic;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales.Elements
{
    /// <summary>
    /// Container class for Social Media information
    /// </summary>
    /// <remarks>
    /// ElasticSearch custom deserializer: SocialMediaConverter
    /// </remarks>
    public class SocialMedia
    {
        public List<SocialMediaItem> Items { get; set; }

        public SocialMedia()
        {
            Items = new List<SocialMediaItem>();
        }
    }
}