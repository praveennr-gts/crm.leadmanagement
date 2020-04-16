using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;
using System;
using System.Data;
using System.Linq;

namespace Gabriels.CRM.LeadManagement
{
    /// <summary>
    /// Saved Listings or Searches retrieved for registered users
    /// </summary>
    public class SavedEntry
    {
        #region Fields
        /// <summary>
        /// the section - sales, rentals, etc of the saved search or listing
        /// </summary>
        public string Channel { get; set; }
        /// <summary>
        /// the seo of listing or search
        /// </summary>
        public string SeoURL { get; set; }
        /// <summary>
        /// Date when entry was created
        /// </summary>
        public string DateCreated { get; set; }
        /// <summary>
        /// if the listing or search are email alerts
        /// </summary>
        public bool IsAlert { get; set; }
        /// <summary>
        /// searched location(applies to searches only)
        /// </summary>
        public string SearchLocation { get; set; }
        /// <summary>
        /// saved by user 
        /// </summary>
        public string Title { get; set; }
        public bool IsSaved { get; set; }
        /// <summary>
        /// combines title and searched location when applicable
        /// </summary>
        public string DisplayTitle { get; set; }

        public string IdListing { get; set; }
        #endregion

        #region Constructor
        public SavedEntry(DataRow record, EntryType type, Website website)
        {
            
            this.Channel = Convert.ToString(record["Channel"]);
            this.Title = Convert.ToString(record["Title"]);
            this.IsSaved = !String.IsNullOrEmpty(Convert.ToString(record["IsAlert"])); // Y or N for saved listings, "" for viewed listings

            if(type == EntryType.Listing)
            {
                IdListing = Convert.ToString(record["CallString"]);
                this.SeoURL = $"/ListingDetail/{IdListing}";
            }
            else
            {
                this.SeoURL = $"{website.WebsiteUrl}/{Convert.ToString(record["CallString"])}";
            }
            
            this.SeoURL = $"http://{this.SeoURL.Replace("//", "/")}";

			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm tt");
           
            this.IsAlert = Convert.ToBoolean(Convert.ToString(record["IsAlert"])=="Y");
            if (!String.IsNullOrEmpty(Convert.ToString(record["SearchLocation"])))
            {
                string[] locations = Convert.ToString(record["SearchLocation"]).Split(';');
                var locationParts = locations.Select(loc => loc.Contains(":")
                    ? loc.Split(':')[0].Replace("^", ", ")
                    : loc.Replace("^", ", ")).ToList();
                this.SearchLocation = string.Join(";", locationParts.ToArray());
            }
            else
            {
                //very often the search location is null even for saved searches. 
                this.SearchLocation = "";
            }
            DisplayTitle = (string.IsNullOrEmpty(SearchLocation)
                                ? Title
                                : $"{Title} - {SearchLocation}");

        }
        
        #endregion
    }
}