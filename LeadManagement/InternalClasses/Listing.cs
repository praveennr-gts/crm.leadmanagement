using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using System.Runtime.Serialization.Json;
using Gabriels.CRM.LeadCore.Utilities;



namespace Gabriels.CRM.LeadManagement
{
    public class Listing
    {
        #region Fields
        
        private Dictionary<string, string> _EneListing = new Dictionary<string, string>();

        public string PropertyThumbnail { get { return !_EneListing.ContainsKey("PropertyThumbnail") ? "" : Convert.ToString(_EneListing["PropertyThumbnail"]); } set { }
        }
        
        public string RecordType { get { return !_EneListing.ContainsKey("RecordType") ? "" : Convert.ToString(_EneListing["RecordType"]); } set { }
        }
        
        public string Address { get { return !_EneListing.ContainsKey("Address") ? "" : Convert.ToString(_EneListing["Address"]); } set { }
        }
        
        public string AddrDisplay { get { return !_EneListing.ContainsKey("AddrDisplay") ? "" : Convert.ToString(_EneListing["AddrDisplay"]); } set { }
        }
        
        public string AddrStateAbbr { get { return !_EneListing.ContainsKey("AddrStateAbbr") ? "" : Convert.ToString(_EneListing["AddrStateAbbr"]); } set { }
        }
        
        public string AddrZip { get { return !_EneListing.ContainsKey("AddrZip") ? "" : Convert.ToString(_EneListing["AddrZip"]); } set { }
        }
        
        public string NameCountryISO3 { get { return !_EneListing.ContainsKey("NameCountryISO3") ? "" : Convert.ToString(_EneListing["NameCountryISO3"]); } set { }
        }
        
        public int BathsFull { get { return !_EneListing.ContainsKey("BathsFull") ? 0 : Convert.ToInt32(_EneListing["BathsFull"]); } set { }
        }
        
        public string BathsPartial { get { return !_EneListing.ContainsKey("BathsPartial") ? "" : Convert.ToString(_EneListing["BathsPartial"]); } set { }
        }
        
        public string Bedroom { get { return !_EneListing.ContainsKey("Bedroom") ? "" : Convert.ToString(_EneListing["Bedroom"]); } set { }
        }
        
        public string BuiltYear { get { return !_EneListing.ContainsKey("BuiltYear") ? "" : Convert.ToString(_EneListing["BuiltYear"]); } set { }
        }
        
        public string CommentsLong { get { return !_EneListing.ContainsKey("CommentsLong") ? "" : Convert.ToString(_EneListing["CommentsLong"]); } set { }
        }
        
        public string DaysOnMarket { get { return !_EneListing.ContainsKey("DaysOnMarket") ? "" : Convert.ToString(_EneListing["DaysOnMarket"]); } set { }
        }
        
        public string DecodePropertyType { get { return !_EneListing.ContainsKey("DecodePropertyType") ?"" : Convert.ToString(_EneListing["DecodePropertyType"]); }set { }
        }
        
        public int IdAccount { get { return !_EneListing.ContainsKey("IdAccount") ? 0 : Convert.ToInt32(_EneListing["IdAccount"]); } set { }
        }
        
        public int IdAccountGroup { get { return !_EneListing.ContainsKey("IdAccountGroup") ? 0 : Convert.ToInt32(_EneListing["IdAccountGroup"]); } set { }
        }
        
        public string IdListing { get { return !_EneListing.ContainsKey("IdListing") ? "" : Convert.ToString(_EneListing["IdListing"]); } set { }
        }
        
        public string IdWeb { get { return !_EneListing.ContainsKey("IdClient") ? "" : Convert.ToString(_EneListing["IdClient"]); } set { }
        }

        public string IdMLS
        {
            get { return !_EneListing.ContainsKey("IdMLS") ? "" : Convert.ToString(_EneListing["IdMLS"]); }
            set { }
        }
        public string IdAgents
        {
            get { return !_EneListing.ContainsKey("IdAgents") ? "" : Convert.ToString(_EneListing["IdAgents"]); }
            set { }
        }
        public string IdBroker
        {
            get { return !_EneListing.ContainsKey("IdBroker") ? "" : Convert.ToString(_EneListing["IdBroker"]); }
            set { }
        }

        public string SeoURL
        {
            get { return String.Format("http://{0}/id/{1}", _Website.WebsiteUrl, this.IdListing); }
            set { }
        }

        private Website _Website { get; set; }

        #endregion
        /// <summary>
        /// calls Endeca and checks if Agent exists in Endeca
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public bool Exists()
        {
            return _EneListing.Count > 0;
        }
        public Listing(Dictionary<string, string> EneListingRecord, Website Website)
        {
            this._EneListing = EneListingRecord;
            this._Website = Website;
        }
        //empty constructor for serialization
        public Listing(Website Website)
        {
            this._EneListing = new Dictionary<string, string>();
            this._Website = Website;
        }
        public Listing(string IdListing, Website Website)
        {
           this.IdListing = IdListing;
           EndecaUtility.SetConnection(BaseConfiguration.ENEHostName, BaseConfiguration.ENEPort);
           _EneListing = EndecaUtility.GetRecord(IdListing);
           this._Website = Website;
        }
    }
}