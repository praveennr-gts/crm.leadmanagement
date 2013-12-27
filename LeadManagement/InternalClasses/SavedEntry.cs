using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;


namespace Gabriels.CRM.LeadManagement
{
    public class SavedEntry 
    {
        
        public string Channel { get; set; }
        public string SeoURL { get; set; }
        public string DateCreated { get; set; }
        public bool IsAlert { get; set; }
        public string SearchLocation { get; set; }
        public string Title { get; set; }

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
           
        }
    }
}