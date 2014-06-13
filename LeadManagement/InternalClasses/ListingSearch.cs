using System;
using System.Collections.Generic;
using System.Data;
namespace Gabriels.CRM.LeadManagement
{
    public class ListingSearch : Campaign
    {
        #region Fields and Properties

        public int Frequency { get; set; }
        public string SerializedFilters { get; set; }

        public int IdLead { get; set; }
        public string LeadName { get; set; }

        #endregion
        #region Constructor
        public ListingSearch():base()
        {
        }

        public ListingSearch(DataRow Record)
            : base(Record)
        {
            IdContacts = new List<int> {Convert.ToInt32(Record["IdContact"])};
            IdLead = Convert.ToInt32(Record["IdLead"]);
            LeadName = Convert.ToString(Record["LeadName"]);
            Frequency = Convert.ToInt32(Record["Frequency"]);
            SerializedFilters = Convert.ToString(Record["SerializedFilters"]);
        }

        #endregion
    }
}