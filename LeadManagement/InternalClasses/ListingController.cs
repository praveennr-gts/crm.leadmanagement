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
        public static List<Listing> GetAgentActiveListings(string EndecaAgentId, string  WebsiteUrl)
        {

            List<Listing> listings = new List<Listing>();
            try
            {
                EndecaUtility.SetConnection(BaseConfiguration.ENEHostName, BaseConfiguration.ENEPort);
                List<Dictionary<string, string>> eneResult = EndecaUtility.GetAgentActiveListings(EndecaAgentId, new List<string>
                                                                 {
                                                                     "PropertyThumbnail",
                                                                     "RecordType",
                                                                     "Address",
                                                                     "AddrCity",
                                                                     "AddrDisplay",
                                                                     "AddrStateAbbr",
                                                                     "AddrZip",
                                                                     "NameCountryISO3",
                                                                     "BathsFull",
                                                                     "BathsPartial",
                                                                     "Bedroom",
                                                                     "BuiltYear",
                                                                     "CommentsLong",
                                                                     "DaysOnMarket",
                                                                     "DecodePropertyType",
                                                                     "IdAccount",
                                                                     "IdAccountGroup",
                                                                     "IdListing",
                                                                     "IdClient",
                                                                     "IdBroker",
                                                                     "IdAgents", 
                                                                     "IdMLS"

                                                                 });

                listings.AddRange(eneResult.Select(ENERecord => new Listing(ENERecord, WebsiteUrl)));
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("ListingController GetAgentActiveListings {0}", EndecaAgentId), ex));
            }

            return listings;

        }

        public static Listing GetListing(string IdListing, string WebsiteUrl)
        {
            EndecaUtility.SetConnection(BaseConfiguration.ENEHostName, BaseConfiguration.ENEPort);
            Dictionary<string, string> eneListing = EndecaUtility.GetRecord(IdListing, new List<string>
                                                                 {
                                                                     "PropertyThumbnail",
                                                                     "RecordType",
                                                                     "Address",
                                                                     "AddrDisplay",
                                                                     "AddrStateAbbr",
                                                                     "AddrZip",
                                                                     "NameCountryISO3",
                                                                     "BathsFull",
                                                                     "BathsPartial",
                                                                     "Bedroom",
                                                                     "BuiltYear",
                                                                     "CommentsLong",
                                                                     "DaysOnMarket",
                                                                     "DecodePropertyType",
                                                                     "IdAccount",
                                                                     "IdAccountGroup",
                                                                     "IdListing",
                                                                     "IdClient",
                                                                     "IdBroker",
                                                                     "IdAgents", 
                                                                     "IdMLS"

                                                                 });
            return new Listing(eneListing, WebsiteUrl);
        }

        public static List<Listing> GetBrokerActiveListings(string EndecaBrokerId, string WebsiteUrl)
        {

            List<Listing> listings = new List<Listing>();
            try
            {
                EndecaUtility.SetConnection(BaseConfiguration.ENEHostName, BaseConfiguration.ENEPort);
                List<Dictionary<string, string>> eneResult = EndecaUtility.GetBrokerActiveListings(EndecaBrokerId, new List<string>
                                                                 {
                                                                     "PropertyThumbnail",
                                                                     "RecordType",
                                                                     "Address",
                                                                     "AddrDisplay",
                                                                     "AddrStateAbbr",
                                                                     "AddrZip",
                                                                     "NameCountryISO3",
                                                                     "BathsFull",
                                                                     "BathsPartial",
                                                                     "Bedroom",
                                                                     "BuiltYear",
                                                                     "CommentsLong",
                                                                     "DaysOnMarket",
                                                                     "DecodePropertyType",
                                                                     "IdAccount",
                                                                     "IdAccountGroup",
                                                                     "IdListing",
                                                                     "IdClient",
                                                                     "IdBroker",
                                                                     "IdAgents", 
                                                                     "IdMLS"

                                                                 });

                listings.AddRange(eneResult.Select(ENERecord => new Listing(ENERecord, WebsiteUrl)));
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("ListingController GetBrokerActiveListings {0}", EndecaBrokerId), ex));
            }

            return listings;


        }

        public static List<Listing> GetListingsByIds(string IDs, string WebsiteUrl)
        {
            List<Listing> listingsByIds = new List<Listing>();
            List<Dictionary<string, string>> eneRecords =  EndecaUtility.GetRecords(IDs.Replace(",", " "));
            if(eneRecords.Count > 0)
            {
                listingsByIds.AddRange(eneRecords.Select(ENERecord => new Listing(ENERecord, WebsiteUrl)));
            }
            return listingsByIds;
        }

    }

}