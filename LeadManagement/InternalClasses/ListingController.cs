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
        public static List<Listing> GetAgentActiveListings(string EndecaAgentId, Website  Website)
        {

            List<Listing> listings = new List<Listing>();
            try
            {
                EndecaUtility.SetConnection(Website.IdWebsite);
                List<Dictionary<string, string>> eneResult = EndecaUtility.GetAgentActiveListings(EndecaAgentId, new List<string>
                                                                 {
                                                                     "PropertyThumbnail",
                                                                     "RecordType",
                                                                     "Address",
                                                                     "AddrCity",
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
                                                                     "IdMLS",
                                                                     "Price",
                                                                     "PriceDisplay"

                                                                 });

                listings.AddRange(eneResult.Select(ENERecord => new Listing(ENERecord, Website.WebsiteUrl)));
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("ListingController GetAgentActiveListings {0}", EndecaAgentId), ex));
            }

            return listings;

        }
        public static List<Listing> GetAgentFilteredListings(string EndecaAgentId, Website Website, ActionParams Parameters)
        {
            List<Listing> listings = new List<Listing>();

            try
            {
                EndecaUtility.SetConnection(Website.IdWebsite);

                List<long> refinements = new List<long>();
                if (!String.IsNullOrEmpty(Parameters.channel))
                {
                    refinements.Add(Convert.ToInt64(Parameters.channel));
                }
                if (!String.IsNullOrEmpty(Parameters.propertytype))
                {
                    refinements.AddRange(Parameters.propertytype.Split(',').Select(long.Parse).ToList());
                }
                if (!String.IsNullOrEmpty(Parameters.location))
                {
                    refinements.AddRange(Parameters.location.Split(',').Select(long.Parse).ToList());
                }
                refinements.RemoveAll(R => R == 0);

                double priceMin;
                if (!Double.TryParse(Parameters.pricemin, out priceMin))
                {
                    priceMin = 0;
                }

                double priceMax;
                if (!Double.TryParse(Parameters.pricemax, out priceMax))
                {
                    priceMax = 999000000;
                }


                IEnumerable<Dictionary<string, string>> eneResult = EndecaUtility.GetAgentFilteredListings(EndecaAgentId, refinements, Parameters.keyword, priceMin, priceMax, new List<string>
                                                                 {
                                                                     "PropertyThumbnail",
                                                                     "RecordType",
                                                                     "Address",
                                                                     "AddrStateAbbr",
                                                                     "AddrCity",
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
                                                                     "IdMLS",
                                                                     "Price",
                                                                     "PriceDisplay"
                                                                 });
                if (!String.IsNullOrEmpty(Parameters.beds))
                {
                    eneResult = eneResult.Where(
                        S => (S.ContainsKey("Bedroom") && Convert.ToInt32(S["Bedroom"]) >= Convert.ToInt32(Parameters.beds))).ToList();
                }

                if (!String.IsNullOrEmpty(Parameters.baths))
                {
                    eneResult = eneResult.Where(
                        S => (S.ContainsKey("BathsFull") && Convert.ToInt32(S["BathsFull"]) >= Convert.ToInt32(Parameters.baths))).ToList();
                }
                listings.AddRange(eneResult.Select(ENERecord => new Listing(ENERecord, Website.WebsiteUrl)));
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("ListingController GetAgentFitleredListings {0}", EndecaAgentId), ex));
            }

            return listings;


        }
        public static Listing GetListing(string IdListing, Website Website)
        {
            EndecaUtility.SetConnection(Website.IdWebsite);
            Dictionary<string, string> eneListing = EndecaUtility.GetRecord(IdListing, new List<string>
                                                                 {
                                                                     "PropertyThumbnail",
                                                                     "RecordType",
                                                                     "Address",
                                                                     "AddrStateAbbr",
                                                                      "AddrCity",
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
                                                                     "IdMLS",
                                                                     "Price",
                                                                     "PriceDisplay"

                                                                 });
            return new Listing(eneListing, Website.WebsiteUrl);
        }
        public static List<Listing> GetBrokerFilteredListings(string EndecaBrokerId, Website Website, ActionParams Parameters)
        {
            List<Listing> listings = new List<Listing>();
           
            try
            {
                EndecaUtility.SetConnection(Website.IdWebsite);

                List<long> refinements = new List<long>();
                if (!String.IsNullOrEmpty(Parameters.channel))
                {
                    refinements.Add(Convert.ToInt64(Parameters.channel));
                }
                if(!String.IsNullOrEmpty(Parameters.propertytype))
                {
                    refinements.AddRange( Parameters.propertytype.Split(',').Select(long.Parse).ToList());
                }
                if (!String.IsNullOrEmpty(Parameters.location))
                {
                    refinements.AddRange(Parameters.location.Split(',').Select(long.Parse).ToList());
                }
                refinements.RemoveAll(R => R == 0);

                double  priceMin;
                if(!Double.TryParse(Parameters.pricemin, out priceMin))
                {
                    priceMin = 0;
                }

                double  priceMax;
                if(!Double.TryParse(Parameters.pricemax, out priceMax))
                {
                    priceMax = 999000000;
                }

                IEnumerable<Dictionary<string, string>> eneResult = EndecaUtility.GetBrokerFilteredListings(EndecaBrokerId, refinements, Parameters.keyword, priceMin, priceMax,  new List<string>
                                                                 {
                                                                     "PropertyThumbnail",
                                                                     "RecordType",
                                                                     "Address",
                                                                     "AddrStateAbbr",
                                                                     "AddrCity",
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
                                                                     "IdMLS",
                                                                     "Price",
                                                                     "PriceDisplay"
                                                                 });
                if(!String.IsNullOrEmpty(Parameters.beds))
                {
                    eneResult = eneResult.Where(
                        S => (S.ContainsKey("Bedroom") && Convert.ToInt32(S["Bedroom"]) >= Convert.ToInt32(Parameters.beds))).ToList();
                }

                if (!String.IsNullOrEmpty(Parameters.baths))
                {
                    eneResult = eneResult.Where(
                        S => (S.ContainsKey("BathsFull") && Convert.ToInt32(S["BathsFull"]) >= Convert.ToInt32(Parameters.baths))).ToList();
                }

                listings.AddRange(eneResult.Select(ENERecord => new Listing(ENERecord, Website.WebsiteUrl)));

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("ListingController GetBrokerFitleredListings {0}", EndecaBrokerId), ex));
            }

            return listings;


        }
        public static List<Listing> GetBrokerActiveListings(string EndecaBrokerId, Website Website)
        {

            List<Listing> listings = new List<Listing>();
            
            try
            {
                EndecaUtility.SetConnection(Website.IdWebsite);
                
                List<Dictionary<string, string>> eneResult = EndecaUtility.GetBrokerActiveListings(EndecaBrokerId, new List<string>
                                                                 {
                                                                     "PropertyThumbnail",
                                                                     "RecordType",
                                                                     "Address",
                                                                     "AddrStateAbbr",
                                                                     "AddrCity",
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
                                                                     "IdMLS",
                                                                     "Price",
                                                                     "PriceDisplay"
                                                                 });

                listings.AddRange(eneResult.Select(ENERecord => new Listing(ENERecord, Website.WebsiteUrl)));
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