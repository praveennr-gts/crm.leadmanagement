using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Listings
{
    public class Listing
    {
        public string Channel { get; set; }
        public string Title { get; set; }
        public bool IsSaved { get; set; }
        public bool IsAlert { get; set; }        
        public string IdListing { get; set;}
        public string SeoURL { get; set; }
        public string DateCreated { get; set; }        
        public string SearchLocation { get; set; }  
        public string DisplayTitle { get; set; }
		public List<string> IdAgents { get; set; }
    }
}
