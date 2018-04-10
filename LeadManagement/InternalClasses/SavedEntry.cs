using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.ModuleContainer;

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
        public SavedEntry(DataRow Record, EntryType Type, Website Website)
        {
            
            this.Channel = Convert.ToString(Record["Channel"]);
            this.Title = Convert.ToString(Record["Title"]);
            this.IsSaved = !String.IsNullOrEmpty(Convert.ToString(Record["IsAlert"])); // Y or N for saved listings, "" for viewed listings

            if(Type == EntryType.Listing)
            {
                IdListing = Convert.ToString(Record["CallString"]);
                this.SeoURL = String.Format("{0}/id/{1}" ,  Website.WebsiteUrl, IdListing);
            }else
            {
                this.SeoURL = String.Format("{0}/{1}" ,  Website.WebsiteUrl, Convert.ToString(Record["CallString"]));
            }
            
            this.SeoURL = String.Format("http://{0}", this.SeoURL.Replace("//", "/"));

			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			DateCreated = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm tt");
           
            this.IsAlert = Convert.ToBoolean(Convert.ToString(Record["IsAlert"])=="Y");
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
        public string GetTitle(Listing rec)
        {
            try
            {
                var titleParts = new List<string>
                                              {
                                                  rec.Address,
                                                  rec.AddrCity,
                                                  rec.AddrStateAbbr,
                                                  rec.AddrZip
                                              };
            
                titleParts.RemoveAll(String.IsNullOrEmpty);

                var r = string.Join(", ", titleParts);
                r += " " + rec.Price ;
                r += String.Format(" {0} BD / {1} BA", rec.Bedroom , rec.BathsFull);
                return r;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("GetTitle for [{0}]", rec.IdListing), ex), true);
            }

            return "";

        }
        

        
        #endregion
    }
}