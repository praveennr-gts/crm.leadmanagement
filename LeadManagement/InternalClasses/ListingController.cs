using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadManagement
{
    public static class ListingController
    {
        public static List<Listing> GetListingsByAgentId(string EndecaAgentId)
        {


            return new List<Listing>();

        }

        public static List<Listing> GetListingsByBrokerId(string EndecaBrokerId)
        {

            return new List<Listing>();

        }
        public static Listing GetListing(string IdListing)
        {
            return new Listing();
        }
    }

}