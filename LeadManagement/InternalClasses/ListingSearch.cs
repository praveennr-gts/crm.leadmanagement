using System;
using System.Data;
namespace Gabriels.CRM.LeadManagement
{
    public class ListingSearch : Campaign
    {
        #region Fields and Properties
        public string SerializedFilters { get; set; }
        #endregion
        #region Constructor
        public ListingSearch():base()
        {
        }

        public ListingSearch(DataRow Record)
            : base(Record)
        {

            SerializedFilters = Convert.ToString(Record["SerializedFilters"]);
        }

        #endregion
    }
}