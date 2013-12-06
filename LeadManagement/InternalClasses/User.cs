using System.Collections.Generic;
using Gabriels.CRM.LeadCore;
namespace Gabriels.CRM.LeadManagement
{
    public class User : Contact
    {
       #region Fields
        /// <summary>
        /// Sets or gets saved listings for the user
        /// </summary>
        public List<Listing> SavedListings { get; set; }

        /// <summary>
        /// Sets or gets saved searches for the user
        /// </summary>
        public List<Search> SavedSearches { get; set; }
        public long IdUser { get; set; }

        #endregion
   
        public User(Dictionary<string, object> Record)
        {
            var type = this.GetType();
            foreach (string key in Record.Keys)
            {
                //will it work? interesting
                var property = type.GetProperty(key);
                property.SetValue(this, Record[key], null);
            }
            SavedListings = new List<Listing>();
            SavedSearches = new List<Search>();

            if (IdUser > 0 )
            {
                GetSavedListings();
                GetSavedSearches();
            }



        }
        private void GetSavedListings()
        {

        }

        private void GetSavedSearches()
        {
        }

    }
}