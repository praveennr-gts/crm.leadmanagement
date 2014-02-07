using System;
using System.Collections.Generic;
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
        /// <summary>
        /// combines title and searched location when applicable
        /// </summary>
        public string DisplayTitle { get; set; }
        #endregion

        #region Constructor
        public SavedEntry(DataRow Record, EntryType Type, string WebsiteUrl)
        {
            
            this.Channel = Convert.ToString(Record["Channel"]);
            this.SeoURL = String.Format((Type == EntryType.Listing) ? "{0}/id/{1}" : "{0}/{1}", WebsiteUrl, Convert.ToString(Record["CallString"]));
            this.SeoURL = String.Format("http://{0}", this.SeoURL.Replace("//", "/"));
            this.DateCreated = Convert.ToString(Record["DateCreated"]);
            this.Title = Convert.ToString(Record["Title"]);
            this.IsAlert = Convert.ToBoolean(Record["IsAlert"]);
            if (!String.IsNullOrEmpty(Convert.ToString(Record["SearchLocation"])))
            {
                string[] locations = Convert.ToString(Record["SearchLocation"]).Split(';');
                List<string> locationParts = locations.Select(Loc => Loc.Contains(":") ? Loc.Split(':')[0].Replace("^", ", ") : Loc.Replace("^", ", ")).ToList();
                this.SearchLocation = String.Join(";", locationParts.ToArray());
            }
            else
            {
                //very often the searchlocation is null even for saved searches. 
                this.SearchLocation = "";
            }
            DisplayTitle = (String.IsNullOrEmpty(SearchLocation)
                                ? Title
                                : String.Format("{0} - {1}", Title, SearchLocation));

        }
        #endregion
    }
}