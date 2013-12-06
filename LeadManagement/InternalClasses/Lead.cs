using System;
using System.Collections.Generic;
using Gabriels.CRM.LeadCore;

namespace Gabriels.CRM.LeadManagement
{
    public class Lead : BaseLead
    {
        public string LastActive { get; set; }
        public Status LeadStatus { get; set; }
        public LeadType LeadType { get; set; }
        public List<Listing> SavedListings { get; set; }
        public List<Search> SavedSearches { get; set; }

        public Lead(Dictionary<string, object> Record, View LeadView = View.Results)
        {
            //a really quick way to set up the properties of the object
            //we will change that of course

            var type = this.GetType();
            foreach (string key in Record.Keys)
            {
                //will it work? interesting
                var property = type.GetProperty(key);
                if (Record.ContainsKey(key))
                {
                    property.SetValue(this, Record[key], null);
                }

            }


        }
     
    } 
}
