using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using Newtonsoft.Json;
using LeadManagement.Utilities;

namespace Gabriels.CRM.LeadManagement
{
    public class ListingExpense
    {
        #region fields and properties

            public string Category { get; set; }
            public double Amount { get; set; }
            public string Date { get; set; }
            public string Comments { get; set; }
            public string IdListing { get; set; }
            public string Attachments { get; set; }
            public int IdListingExpense { get; set; }


        #endregion
        #region constructors
            public ListingExpense()
            {
            }
            public ListingExpense(DataRow Record)
            {
                IdListingExpense = (Record.Table.Columns.Contains("IdListingExpense")) ? Convert.ToInt32(Record["IdListingExpense"]) : -1;
                IdListing = (Record.Table.Columns.Contains("IdListing")) ? Convert.ToString(Record["IdListing"]) : null;
                Category = (Record.Table.Columns.Contains("Category")) ? Convert.ToString(Record["Category"]) : null;
                Comments = (Record.Table.Columns.Contains("Comments")) ? Convert.ToString(Record["Comments"]) : null;
                Date = (Record.Table.Columns.Contains("DateCreated")) ? Convert.ToDateTime(Record["DateCreated"]).ToShortDateString() : null;
                Amount = (Record.Table.Columns.Contains("Amount")) ? Convert.ToDouble(Record["Amount"]) : 0;
               Attachments = (Record.Table.Columns.Contains("Attachments")) ? Convert.ToString(Record["Attachments"]) : null;
        }

        #endregion
    }

    public class TypeMultimedia
    {
        //[Path] [nvarchar](300) NULL,
        //[OrderNo] [int] NULL,
        //[Caption] [nvarchar](200) NULL

        public string Path { get; set; }
        public int? OrderNo { get; set; }
        public string Caption { get; set; }
        public int? Type { get; set; }

        public TypeMultimedia()
        {
        }
        public TypeMultimedia(DataRow Record)
        {
            Path = Convert.ToString(Record["Path"]);
            OrderNo = Record["OrderNo"] is DBNull ? (int?)null : Convert.ToInt32(Record["OrderNo"]);
            Caption = Record["Caption"] is DBNull ? null: Convert.ToString(Record["Caption"]);
            Type = !Record.Table.Columns.Contains("Type") ||  Record["Type"] is DBNull ? (int?)null: Convert.ToInt32(Record["Type"]);
        }
    }
    
    public class TypeListingInfo
    {
         public int IdAccountGroup { get; set; }
         public int IdAccount { get; set; }
         public string IdListing { get; set; }
         public DateTime SearchLastUpdate { get; set; }
         public string CommentsLong { get; set; }
         public string CommentsShort { get; set; }
         //public int? OpenHouse { get; set; }
         //public string OpenHouse1Date { get; set; }
         //public string OpenHouse2Date { get; set; }
         //public string OpenHouse3Date { get; set; }
         //public string OpenHouse4Date { get; set; }
         //public string OpenHouse1Time { get; set; }
         //public string OpenHouse2Time { get; set; }
         //public string OpenHouse3Time { get; set; }
         //public string OpenHouse4Time { get; set; }
         public bool Defined { get; set; }

        public TypeListingInfo()
        {
            Defined = false;
        }
        public TypeListingInfo(DataRow Record)
        {
            
            IdAccountGroup = Convert.ToInt32(Record["IdAccountGroup"]);
            IdAccount = Convert.ToInt32(Record["IdAccount"]);
            IdListing = Convert.ToString(Record["IdListing"]);
            SearchLastUpdate = Convert.ToDateTime(Record["SearchLastUpdate"]);
            CommentsLong = Record["CommentsLong"] is DBNull ? null:Convert.ToString(Record["CommentsLong"]) ;
            CommentsShort = Record["CommentsShort"] is DBNull ?null: Convert.ToString(Record["CommentsShort"]);
            //OpenHouse = Record["OpenHouse"] is DBNull ? (int?)null: Convert.ToInt32(Record["OpenHouse"]);
            //OpenHouse1Date = Record["OpenHouse1Date"] is DBNull ? null : Convert.ToDateTime(Record["OpenHouse1Date"]).ToShortDateString();
            //OpenHouse2Date = Record["OpenHouse2Date"] is DBNull ? null : Convert.ToDateTime(Record["OpenHouse2Date"]).ToShortDateString();
            //OpenHouse3Date = Record["OpenHouse3Date"] is DBNull ? null : Convert.ToDateTime(Record["OpenHouse3Date"]).ToShortDateString();
            //OpenHouse4Date = Record["OpenHouse4Date"] is DBNull ? null : Convert.ToDateTime(Record["OpenHouse4Date"]).ToShortDateString();
            //OpenHouse1Time = Record["OpenHouse1Time"] is DBNull ? null : Convert.ToString(Record["OpenHouse1Time"]);
            //OpenHouse2Time = Record["OpenHouse2Time"] is DBNull ? null : Convert.ToString(Record["OpenHouse2Time"]);
            //OpenHouse3Time = Record["OpenHouse3Time"] is DBNull ? null : Convert.ToString(Record["OpenHouse3Time"]);
            //OpenHouse4Time = Record["OpenHouse4Time"] is DBNull ? null : Convert.ToString(Record["OpenHouse4Time"]);
            Defined = true;
        }
       
    
    }

    public static class ListingController
    {
        #region Obsolete ListingExtraInfo call
        //public static Dictionary<string, string> GetListingExtraInfo(int idAccountGroup, int idAccount, string idListing)
        //{
        //    var result = new Dictionary<string, string>();
        //    string id = idListing.Split(new string[] { "-l-" }, StringSplitOptions.None)[1];
        //    var sqlparams = new SqlParameter[]
        //                        {
        //                            new SqlParameter("@IdAccountGroup", idAccountGroup),
        //                            new SqlParameter("@IdAccount", idAccount),
        //                            new SqlParameter("@IdListing", id)
        //                        };
        //    DataSet ds = DbHelperSQL.RunProcedure("usp_Listing_GetExtraInfo", sqlparams, "ExtraInfo");

        //    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
        //    {
        //        foreach (DataColumn dc in ds.Tables[0].Columns)
        //        {
        //            result.Add(dc.ColumnName, Convert.ToString(ds.Tables[0].Rows[0][dc.ColumnName]));
        //        }
        //    }
        //    return result;
        //}
        #endregion
        #region EnhanceListing
        public static List<TypeMultimedia> GetListingMultimedia (string IdListing, int IdWebsite)
        {
            List<TypeMultimedia> photos = new List<TypeMultimedia>();
            try
            {
            IdListing = IdListing.Split(new string[] { "-l-" }, StringSplitOptions.None)[1];
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                               new SqlParameter("@IdListing", IdListing),
                                               new SqlParameter("@IdWebsite", IdWebsite)
                                            };
            
                DataSet multimediaResult = DbHelperSQL.RunProcedure("usp_EnhanceListing_GetMultimedia", parameters, "Photos", BaseConfiguration.CRMListingsConnectionString);
                if (multimediaResult != null && multimediaResult.Tables.Count > 0 && multimediaResult.Tables[0].Rows.Count > 0)
                {
                    photos.AddRange(from DataRow record in multimediaResult.Tables[0].Rows select new TypeMultimedia(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM Retrieving multimedia for {0} Error ", IdListing), ex));

            }

            return photos;
        }

        public static TypeListingInfo GetListingInfo(string IdListing, int IdWebsite)
        {
           
            try
            {
                IdListing = IdListing.Split(new string[] { "-l-" }, StringSplitOptions.None)[1];
                SqlParameter[] parameters = new SqlParameter[]
                                            {
                                               new SqlParameter("@IdListing", IdListing),
                                               new SqlParameter("@IdWebsite", IdWebsite)
                                            };

                DataSet multimediaResult = DbHelperSQL.RunProcedure("usp_EnhanceListing_GetListingInfo", parameters, "ListingInfo", BaseConfiguration.CRMListingsConnectionString);
                if (multimediaResult != null && multimediaResult.Tables.Count > 0 && multimediaResult.Tables[0].Rows.Count > 0)
                {

                    List<TypeListingInfo> temp = new List<TypeListingInfo>( );
                    temp.AddRange(from DataRow record in multimediaResult.Tables[0].Rows select new TypeListingInfo(record));
                    //get the latest updated..
                    TypeListingInfo listingInfo = temp.OrderByDescending(T => T.SearchLastUpdate).FirstOrDefault();
                    if(listingInfo != null)
                    {
                        return listingInfo;
                    }
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM Retrieving listing info - enhance listing -  for {0} Error ", IdListing), ex));

            }

            return new TypeListingInfo(); 
        }
        public static bool EnhanceListing(string IpAddress, 
                                                    int IdAccountGroup, 
                                                    int IdAccount, 
                                                    string IdListing, 
                                                    ActionParams Parameters)
        {
            string jsonMultimedia = Parameters.GetString("multimedia");
            string commentsLong = Parameters.GetString("CommentsLong");
            List<TypeMultimedia> listingMultimedia = (List<TypeMultimedia>)LeadManagementHelper.Deserialize(jsonMultimedia, typeof(List<TypeMultimedia>));
            DataTable lm = LeadManagementHelper.ConvertToDataTable<TypeMultimedia>(listingMultimedia);

            IdListing = IdListing.Split(new string[] { "-l-" }, StringSplitOptions.None)[1];            
            string idAccountListing = IdListing.Split(new string[] { "-" }, StringSplitOptions.None)[0];
            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>
                                                    {
                                                    new SqlParameter("@IdAppUser", 10), // NOTE - We are not going to pass IdAppUser cause there is no access from re-admin to CRM
                                                    new SqlParameter("@IpAddress", IpAddress),
                                                    new SqlParameter("@IdAccountgroup", IdAccountGroup),
                                                    new SqlParameter("@IdAccount", idAccountListing),
                                                    new SqlParameter("@IdListing", IdListing),
                                                    new SqlParameter("@CommentsLong", Parameters.GetString("CommentsLong"))//,
                                                    //new SqlParameter("@OpenHouse", Parameters.GetIntOrNull("OpenHouse")),
                                                    //new SqlParameter("@OpenHouse1Date", Parameters.GetShortDateStringOrNull("OpenHouseDate")),
                                                    //new SqlParameter("@OpenHouse2Date", Parameters.GetShortDateStringOrNull("OpenHouseDate2")),
                                                    //new SqlParameter("@OpenHouse3Date", Parameters.GetShortDateStringOrNull("OpenHouseDate3")),
                                                    //new SqlParameter("@OpenHouse4Date", Parameters.GetShortDateStringOrNull("OpenHouseDate4")),
                                                    //new SqlParameter("@OpenHouse1Time", Parameters.GetString("OpenHouse1Time")),
                                                    //new SqlParameter("@OpenHouse2Time", Parameters.GetString("OpenHouse2Time")),
                                                    //new SqlParameter("@OpenHouse3Time", Parameters.GetString("OpenHouse3Time")),
                                                    //new SqlParameter("@OpenHouse4Time", Parameters.GetString("OpenHouse4Time"))
                                                   
                                                };
                //string parametersValues = String.Join(",", parameters.Select(P => String.Format("{0}='{1}'", P.ParameterName, (P.Value != null) ? P.Value.ToString() : "null")).ToArray());
                //ExceptionLogger.LogException(
                //    new CRMException(String.Format("ListingController.EnhanceListingMultimedia procedure call usp_EnhanceListing_Multimedia {0}", parametersValues)));
                SqlParameter tableLM = new SqlParameter("@LM", lm)
                                                          {SqlDbType = SqlDbType.Structured};

                parameters.Add(tableLM);
                
                int rowsAffected = 0;
                int result = DbHelperSQL.RunProcedure("usp_EnhanceListing_Multimedia", parameters.ToArray(), out rowsAffected, BaseConfiguration.CRMListingsConnectionString);
                return (result > -1);
                
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("ListingController EnhanceListingMultimedia {0}", IdListing), ex));
            }
            return false;
        }
        [RequiresAuthenticationAttribute]
        public static bool DeleteListingNote(int IdNote)
        {
            try
            {
                var currentUser = ApplicationUser.Current;                
                string AuthenticationToken = currentUser.Token;

                SqlParameter[] parameters = new SqlParameter[]
                                                {
                                                    new SqlParameter("@IdNote", IdNote),
                                                    new SqlParameter("@AuthenticationToken", AuthenticationToken)
                                                };

                string parametersValues = String.Join(",", parameters.Select(P => String.Format("{0}='{1}'", P.ParameterName, (P.Value != null) ? P.Value.ToString() : null)).ToArray());

                int RowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_DeleteListingNote", parameters, out RowsAffected);
                return (RowsAffected > 0);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("ListingController Delete Listing Note {0}", IdNote), ex));
            }
            return false;
        }

        #endregion


        #region GetListingImperssions
        public static ListingImpressionsReportData GetListingImpressions(int IdAccountGroup, int IdAccount, string IdListing, int Mode)
        {
            ListingImpressionsReportData reportData = new ListingImpressionsReportData();
            try
            {
                IdListing = IdListing.Split(new string[] { "-l-" }, StringSplitOptions.None)[1];
                string idAccountListing = IdListing.Split(new string[] { "-" }, StringSplitOptions.None)[0];

                SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdListing", IdListing ),
                                                new SqlParameter("@IdAccount", idAccountListing ),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup ),
                                                new SqlParameter("@ReportMode", Mode )
                                            };

                DataSet listingImpressionsRecordsets = DbHelperSQL.RunProcedure("usp_Report_GetListingInquiryImpressions", parameters, "listingImpressions");
                 if (listingImpressionsRecordsets != null && listingImpressionsRecordsets.Tables.Count > 1 && listingImpressionsRecordsets.Tables[0].Rows.Count > 0 )
                {
                    DataTable ImpressionsData = listingImpressionsRecordsets.Tables[0].AsEnumerable()
                      .Where(r => (Convert.ToDateTime(r.Field<string>("ReportDate"))) > DateTime.Now.AddYears(-1))
                      .CopyToDataTable();

                    reportData.Impressions = ListingImpressionsHelper.GetListingImpressions(ImpressionsData, Mode);
                    reportData.Sites = ListingImpressionsHelper.GetSites(ImpressionsData);
                    reportData.reportDates = ListingImpressionsHelper.GetReportDates(ImpressionsData);
                   
                }
                if (listingImpressionsRecordsets != null && listingImpressionsRecordsets.Tables.Count > 1 && listingImpressionsRecordsets.Tables[1].Rows.Count > 0)
                {
                  reportData.LeadData = ListingImpressionsHelper.GetLeadData(listingImpressionsRecordsets.Tables[1]);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("ListingController GetListingImpressions {0}-{1} [{2}]", IdAccountGroup.ToString(), IdAccount.ToString(), IdListing), ex));
            }
            return reportData;

        }
        #endregion
        #region Endeca Related Methods
        public static Listing GetOfflineListing(string IdListing, Website Website, bool UsePriceLocal = false)
        {
            return GetListing(IdListing, Website, Pipeline.OfflineListings, UsePriceLocal:UsePriceLocal);
        }
        public static Listing GetListing(string IdListing, Website Website, Pipeline Pipeline = Pipeline.ActiveListings, bool UsePriceLocal = false)
        {

            Dictionary<string, string> eneListing = EndecaUtility.GetRecord(Website.IdWebsite, IdListing, new List<string>
                                                                                                              {
                                                                     "PropertyThumbnail",
                                                                     "Photos",
                                                                     "FloorPlans",
                                                                     "RecordType",
                                                                     "Address",
                                                                     "AddrDisplay",
                                                                     "AddrState",
                                                                     "AddrStateAbbr",
                                                                     "AddrCity",
                                                                     "AddrZip",
                                                                     "AddrCountry",
                                                                     "AddrNeighborhood",
                                                                     "SqFeetInteriorDisplay",
                                                                     "LotSizeDisplay",
                                                                     "NameCountryISO3",
                                                                     "BathsFull",
                                                                     "BathsPartial",
                                                                     "Bedroom",
                                                                     "BuiltYear",
                                                                     "CodeListingType",
                                                                     "CommentsLong",
                                                                     "CommentsShort",
                                                                     "CommentsAlternative",
                                                                     "CommentsAlternativeShort",
                                                                     "CodeMarketStatus",
                                                                     "DecodeMarketStatus",
                                                                     "DecodeParking",
                                                                     "DaysOnMarket",
                                                                     "DecodePropertyType",                                                                     
                                                                     "DecodePopularFeature",
                                                                     "DecodeListingDescriptionType",
                                                                     "IdAccount",
                                                                     "IdAccountGroup",
                                                                     "IdListing",
                                                                     "IdClient",
                                                                     "IdBroker",
                                                                     "IdAgents",
                                                                     "AgentDirectoryNames",
                                                                     "AgentDirectoryEmails",
                                                                     "AdvertiserName",
                                                                     "IdMLS",
                                                                     "Price",
                                                                     "PriceDisplay",
                                                                     "PriceLocal",
                                                                     "PriceLocalCurrency",
                                                                     "OpenHouse1Date",
                                                                     "OpenHouse2Date",
                                                                     "OpenHouse3Date",
                                                                     "OpenHouse1Time",
                                                                     "OpenHouse2Time",
                                                                     "OpenHouse3Time",
                                                                     "PropertyWebsiteURL",
                                                                     "Subdivision",
                                                                     "VideoTour",
                                                                     "VirtualTour",
                                                                     "RealEstateTaxAnnual",
                                                                     "MonthlyCCMaintenance",
                                                                     "GeoLatLng",
                                                                     "DateNewGTS","DateNewSource","UnitAptId"


                                                                 }, Pipeline);
            return new Listing(eneListing, Website, Int32.MaxValue, UsePriceLocal: UsePriceLocal, Pipeline: Pipeline);
        }
        public static Listing GetListingByIdMLS(string IdMLS, Website Website, Pipeline PipelineInfo = Pipeline.ActiveListings)
        {
            List<Dictionary<string, string>> eneListings = EndecaUtility.GetRecordsBySearchTerm(Website.IdWebsite, IdMLS, "IdMLS", RecordType.Listing, new List<string>
                                                                                                                                                           {
                                                                     "PropertyThumbnail",
                                                                     "Photos",
                                                                     "FloorPlans",
                                                                     "RecordType",
                                                                     "Address",
                                                                     "AddrDisplay",
                                                                     "AddrState",
                                                                     "AddrStateAbbr",
                                                                     "AddrCity",
                                                                     "AddrZip",
                                                                     "AddrCountry",
                                                                     "AddrNeighborhood",
                                                                     "SqFeetInteriorDisplay",
                                                                     "LotSizeDisplay",
                                                                     "NameCountryISO3",
                                                                     "BathsFull",
                                                                     "BathsPartial",
                                                                     "Bedroom",
                                                                     "BuiltYear",
                                                                     "CodeListingType",
                                                                     "CommentsLong",
                                                                     "CommentsShort",
                                                                     "CommentsAlternative",
                                                                     "CommentsAlternativeShort",
                                                                      "CodeMarketStatus",
                                                                     "DecodeMarketStatus",
                                                                     "DecodeParking",
                                                                     "DaysOnMarket",
                                                                     "DecodePropertyType",
                                                                     "DecodePopularFeature",
                                                                     "DecodeListingDescriptionType",
                                                                     "IdAccount",
                                                                     "IdAccountGroup",
                                                                     "IdListing",
                                                                     "IdClient",
                                                                     "IdBroker",
                                                                     "IdAgents",
                                                                     "AgentDirectoryNames",
                                                                     "AgentDirectoryEmails",
                                                                     "AdvertiserName",
                                                                     "IdMLS",
                                                                     "Price",
                                                                     "PriceDisplay",
                                                                     "OpenHouse1Date",
                                                                     "OpenHouse2Date",
                                                                     "OpenHouse3Date",
                                                                     "OpenHouse1Time",
                                                                     "OpenHouse2Time",
                                                                     "OpenHouse3Time",
                                                                     "PropertyWebsiteURL",
                                                                     "Subdivision",
                                                                     "VideoTour",
                                                                     "VirtualTour",
                                                                     "RealEstateTaxAnnual",
                                                                     "MonthlyCCMaintenance",
                                                                     "GeoLatLng",
                                                                     "DateNewGTS","DateNewSource","UnitAptId"

                                                                                                                 }, PipelineInfo);
            if (eneListings.Count>0)
            {
                return new Listing(eneListings[0], Website, Pipeline: PipelineInfo);
            }
            return null;
        }
        #region filtered agents - not used
        //public static List<CSVAgentInfo> GetFitleredAgents(Website Website, string Filters)
        //{
        //    //TODO: we are not using AT A TIME this function and the code has been refactor to 
        //    //TODO: 1. return not more than 100 records 
        //    //TODO: 2. beds and baths are range filters...
        //    //TODO: please refer to GetFilteredListings function
                
        //    List<string> filtersParams = Filters.Split(';').Select(S=>S.ToLower()).ToList();

        //    List<CSVAgentInfo> agents = new List<CSVAgentInfo>();
        //    Int64 totalRecords = 0;
        //    try
        //    {
        //        List<long> refinements = new List<long>();
        //        string openhouse = filtersParams.Find(S => S.StartsWith("openhouse="));
        //        if (!String.IsNullOrEmpty(openhouse))
        //        {
        //            refinements.Add(String.IsNullOrEmpty(openhouse.Split('=')[1]) ? 0 : Convert.ToInt64(openhouse.Split('=')[1]));
        //        }
        //        string datasourcetype = filtersParams.Find(S => S.StartsWith("datasourcetype="));
        //        if (!String.IsNullOrEmpty(datasourcetype))
        //        {
        //            refinements.Add(String.IsNullOrEmpty(datasourcetype.Split('=')[1]) ? 0 : Convert.ToInt64(datasourcetype.Split('=')[1]));
                  
        //        }
        //        string channel = filtersParams.Find(S => S.StartsWith("channel="));
        //        if (!String.IsNullOrEmpty(channel))
        //        {
        //            refinements.Add(String.IsNullOrEmpty(channel.Split('=')[1]) ? 0 : Convert.ToInt64(channel.Split('=')[1]));
                  
        //        }
        //        string location = filtersParams.Find(S => S.StartsWith("location="));
        //        if (!String.IsNullOrEmpty(location))
        //        {
        //            refinements.Add(String.IsNullOrEmpty(location.Split('=')[1]) ? 0 : Convert.ToInt64(location.Split('=')[1]));
        //        }
        //        string propertytype = filtersParams.Find(S => S.StartsWith("propertytype="));
        //        if (!String.IsNullOrEmpty(propertytype))
        //        {
        //            refinements.Add(String.IsNullOrEmpty(propertytype.Split('=')[1]) ? 0 : Convert.ToInt64(propertytype.Split('=')[1]));
                   
        //        }

        //        refinements.RemoveAll(R => R == 0);

        //        double priceMin;
        //        if (!Double.TryParse(!String.IsNullOrEmpty(filtersParams.Find(S => S.StartsWith("pricemin=")))? filtersParams.Find(S => S.StartsWith("pricemin=")).Split('=')[1]:"0", out priceMin))
        //        {
        //            priceMin = 0;
        //        }

        //        double priceMax;
        //        if (!Double.TryParse(!String.IsNullOrEmpty(filtersParams.Find(S => S.StartsWith("pricemax="))) ? filtersParams.Find(S => S.StartsWith("pricemax=")).Split('=')[1] : "0", out priceMax))
        //        {
        //            priceMax = 0;
        //        }
        //        string keyword = filtersParams.Find(S => S.StartsWith("keyword=")).Split('=')[1];
        //        IEnumerable<Dictionary<string, string>> eneResult = EndecaUtility.GetFilteredListings(Website.IdWebsite, refinements, keyword, priceMin, priceMax, out totalRecords ,  0 , 0, new List<string>
        //                                                         {
        //                                                             "AdvertiserName",
        //                                                             "AgentDirectoryAddress1s",
        //                                                             "AgentDirectoryAddress2s",
        //                                                             "AgentDirectoryEmails",
        //                                                             "AgentDirectoryNames",
        //                                                             "AgentDirectoryPhonePrimaries",
        //                                                             "AgentDirectoryPhoneSecondaries", 
        //                                                             "Bedroom",
        //                                                             "BathsFull"
        //                                                         });

        //        /*string beds = filtersParams.Find(S => S.StartsWith("beds="));
        //        if (!String.IsNullOrEmpty(beds) && Convert.ToInt32(beds.Split('=')[1]) != 0)
        //        {
        //            eneResult = eneResult.Where(
        //                S => (S.ContainsKey("Bedroom") && Convert.ToInt32(S["Bedroom"]) >= Convert.ToInt32(beds.Split('=')[1]))).ToList();
        //        }

        //        string baths = filtersParams.Find(S => S.StartsWith("baths="));
        //        if (!String.IsNullOrEmpty(baths) && Convert.ToInt32(beds.Split('=')[1]) != 0)
        //        {
        //            eneResult = eneResult.Where(
        //                S => (S.ContainsKey("BathsFull") && Convert.ToInt32(S["BathsFull"]) >= Convert.ToInt32(baths.Split('=')[1]))).ToList();
        //        }
        //        */
        //        eneResult = eneResult.Where(ENERecord => ENERecord.ContainsKey("AgentDirectoryEmails"));
        //        foreach(Dictionary<string,string> record in eneResult)
        //        {
        //            Dictionary<string, string> temp = new Dictionary<string, string>();
        //              if(record["AgentDirectoryEmails"].Contains("^"))
        //               {
        //                   int length = record["AgentDirectoryEmails"].Split('^').Length;
        //                   for (int i = 0; i < length; i++)
        //                   {

        //                       string agentDirectoryAddress1S = record.ContainsKey("AgentDirectoryAddress1s")
        //                                                            ? Convert.ToString(record["AgentDirectoryAddress1s"])
        //                                                            : "";
        //                       string agentDirectoryAddress2S = record.ContainsKey("AgentDirectoryAddress2s")
        //                                                           ? Convert.ToString(record["AgentDirectoryAddress2s"])
        //                                                           : "";
        //                       string agentName = record.ContainsKey("AgentDirectoryNames") ? Convert.ToString(record["AgentDirectoryNames"]) : "";
        //                       string email1 = record.ContainsKey("AgentDirectoryEmails")
        //                                           ? Convert.ToString(record["AgentDirectoryEmails"])
        //                                           : "";
        //                       string phone1 = record.ContainsKey("AgentDirectoryPhonePrimaries")
        //                                           ? Convert.ToString(record["AgentDirectoryPhonePrimaries"])
        //                                           : "";

        //                       string phone2 = record.ContainsKey("AgentDirectoryPhoneSecondaries")
        //                                           ? Convert.ToString(record["AgentDirectoryPhoneSecondaries"])
        //                                           : "";
        //                       agents.Add(new CSVAgentInfo
        //                       {
        //                           AdvertiserName = record.ContainsKey("AdvertiserName") ? Convert.ToString(record["AdvertiserName"]) : "",
        //                           AgentAddress = agentDirectoryAddress1S.Contains("^") ? agentDirectoryAddress1S.Split('^')[i] : agentDirectoryAddress1S,
        //                           AgentAddress2 = agentDirectoryAddress2S.Contains("^") ? agentDirectoryAddress2S.Split('^')[i] : agentDirectoryAddress2S,
        //                           AgentName = agentName.Contains("^") ? agentName.Split('^')[i] : agentName,
        //                           AgentEmail1 = email1.Contains("^") ? email1.Split('^')[i] : email1,
        //                           AgentPhone1 = phone1.Contains("^") ? phone1.Split('^')[i] : phone1,
        //                           AgentPhone2 = phone2.Contains("^") ? phone2.Split('^')[i] : phone2

        //                       });
        //                   }
        //               }
        //               else
        //               {
        //                   agents.Add(new CSVAgentInfo
        //                   {
        //                       AdvertiserName = record.ContainsKey("AdvertiserName") ? Convert.ToString(record["AdvertiserName"]) : "",
        //                       AgentAddress = record.ContainsKey("AgentDirectoryAddress1s") ? Convert.ToString(record["AgentDirectoryAddress1s"]) : "",
        //                       AgentAddress2 = record.ContainsKey("AgentDirectoryAddress2s") ? Convert.ToString(record["AgentDirectoryAddress2s"]) : "",
        //                       AgentName = record.ContainsKey("AgentDirectoryNames") ? Convert.ToString(record["AgentDirectoryNames"]) : "",
        //                       AgentEmail1 = record.ContainsKey("AgentDirectoryEmails") ? Convert.ToString(record["AgentDirectoryEmails"]) : "",
        //                       AgentPhone1 = record.ContainsKey("AgentDirectoryPhonePrimaries") ? Convert.ToString(record["AgentDirectoryPhonePrimaries"]) : "",
        //                       AgentPhone2 = record.ContainsKey("AgentDirectoryPhoneSecondaries") ? Convert.ToString(record["AgentDirectoryPhoneSecondaries"]) : "",

        //                   });
        //               }
                   
        //        }

        //        agents = agents.GroupBy(A => A.AgentName).Select(g => g.First()).ToList();
               
        //    }
        //    catch(Exception ex)
        //    {
        //        ExceptionLogger.LogException(
        //            new CRMException(String.Format("ListingController GetFitleredAgents {0}", Website.IdWebsite.ToString()), ex));
        //    }
        //    return agents;

        //}
#endregion
        public static KeyValuePair<long, List<Listing>> GetOpenHouseListings(Website Website, int IdAccount, int IdAccountGroup)
        {
            Dictionary<string, List<KeyValuePair<string, string>>> filters = EndecaUtility.GetWebsiteFilters(Website.IdWebsite, IdAccount, IdAccountGroup);
            if(filters.Count==0)
            {
                return new KeyValuePair<long, List<Listing>>(0, new List<Listing>());
            }

            ActionParams actPar = new ActionParams();
            //TODO:each refinement(filter) returns a list of keyvalue pairs [name/id|name] - open house so far returns only one value
            actPar.Add("openhouse", filters["Open House"][0].Value.Split('|')[0]);
            return GetFilteredListings(IdAccount, IdAccountGroup, Website, actPar);
        }
        
        public static KeyValuePair<long, List<Listing>> GetFilteredListings(int IdAccount, 
            int IdAccountGroup, 
            Website Website, 
            ActionParams Parameters,            
            string IdAgent = null, 
            bool BrokerListingsOnly = false,
            bool IncludeRecentSales = false,
            bool UsePriceLocal = false,
            Pipeline Pipeline = Pipeline.OfflineListings)
        {
            List<Listing> listings = new List<Listing>();
            Int64 totalRecords = 0;
            try
            {
                List<string> ids = new List<string>();
                
                if (!String.IsNullOrEmpty(Parameters.GetString("owner")) ||
                    !String.IsNullOrEmpty(Parameters.GetString("dateavailablefrom")) ||
                    !String.IsNullOrEmpty(Parameters.GetString("dateavailableto")) ||
                    !String.IsNullOrEmpty(Parameters.GetString("rentalterms")))
                {

                    ids = GetListingsFromRawData(Website.IdWebsite, IdAccount, IdAccountGroup,
                        !String.IsNullOrEmpty(Parameters.GetString("owner")) ? Parameters.GetString("owner") : null,
                                                !String.IsNullOrEmpty(Parameters.GetString("dateavailablefrom")) ? Parameters.GetString("dateavailablefrom") : null,
                                                !String.IsNullOrEmpty(Parameters.GetString("dateavailableto")) ? Parameters.GetString("dateavailableto") : null,
                                                 !String.IsNullOrEmpty(Parameters.GetString("rentalterms")) ? Parameters.GetString("rentalterms") : null);
                    if(!ids.Any())
                    {
                        return new KeyValuePair<long, List<Listing>>(0, listings);
                    }
                }
                
                List<long> refinements = new List<long>();
               
                if (!String.IsNullOrEmpty(Parameters.GetString("openhouse")))
                {
                    refinements.Add(Convert.ToInt64(Parameters.GetString("openhouse")));
                }
                if (!String.IsNullOrEmpty(Parameters.GetString("datasourcetype")))
                {
                    refinements.Add(Convert.ToInt64(Parameters.GetString("datasourcetype")));
                }

                if (!String.IsNullOrEmpty(Parameters.GetString("parking")))
                {
                    refinements.AddRange(Parameters.GetString("parking").Split(',').Select(Int64.Parse).ToList());
                }
                if (!String.IsNullOrEmpty(Parameters.GetString("lotacreage")))
                {
                    refinements.Add(Convert.ToInt64(Parameters.GetString("lotacreage")));
                }
                
                if (!String.IsNullOrEmpty(Parameters.GetString("channel")))
                {
                    refinements.Add(Convert.ToInt64(Parameters.GetString("channel")));
                }
                if (!String.IsNullOrEmpty(Parameters.GetString("petpolicy")))
                {
                    refinements.AddRange(Parameters.GetString("petpolicy").Split(',').Select(Int64.Parse).ToList());
                }
                if (!String.IsNullOrEmpty(Parameters.GetString("location")))
                {
                    string[] locations = Parameters.GetString("location").Split(',');
                    refinements.AddRange(locations.Where(L => Int64.Parse(L.Split(':')[0])!=0).Select(L => Int64.Parse(L.Split(':')[0])));

                }
                if (!String.IsNullOrEmpty(Parameters.GetString("propertytype")))
                {
                    refinements.AddRange(Parameters.GetString("propertytype").Split(',').Select(Int64.Parse).ToList());
                }

                if (!String.IsNullOrEmpty(Parameters.GetString("areas")))
                {
                   // refinements.AddRange(Parameters.GetString("tcounty").Split(',').Select(long.Parse).ToList());
                    string[] counties = Parameters.GetString("areas").Split(',');
                    refinements.AddRange(counties.Where(T => Int64.Parse(T.Split(':')[0]) != 0).Select(T => Int64.Parse(T.Split(':')[0])));
                }
                
                refinements.RemoveAll(R => R == 0);

                double  priceMin;
                if (!Double.TryParse(Parameters.GetString("pricemin"), out priceMin))
                {
                    priceMin = 0;
                }

                double  priceMax;
                if (!Double.TryParse(Parameters.GetString("pricemax"), out priceMax))
                {
                    priceMax = 999000000;
                }

                double sqFeetMin;
                if (!Double.TryParse(Parameters.GetString("sizemin"), out sqFeetMin))
                {
                    sqFeetMin = 0;
                }

                double sqFeetMax;
                if (!Double.TryParse(Parameters.GetString("sizemax"), out sqFeetMax))
                {
                    sqFeetMax = 999000000;
                }
                string customFilters = null;
                if(!String.IsNullOrEmpty(Parameters.GetString("customfilters")))
                {
                    customFilters = Parameters.GetString("customfilters");
                }
                int beds = 0;
                if (!String.IsNullOrEmpty(Parameters.GetString("beds")) && Convert.ToInt32(Parameters.GetString("beds")) > 0)
                {
                    beds = Convert.ToInt32(Parameters.GetString("beds"));
                }
                int baths = 0;
                if (!String.IsNullOrEmpty(Parameters.GetString("baths")) && Convert.ToInt32(Parameters.GetString("baths")) > 0)
                {
                    baths = Convert.ToInt32(Parameters.GetString("baths"));
                }
                if(!String.IsNullOrEmpty(Parameters.GetString("agent")))
                {
                    IdAgent = Parameters.GetString("agent");
                }
                string customNeighborhood = null;
                if (!String.IsNullOrEmpty(Parameters.GetString("neighborhood")))
                {
                    customNeighborhood = Parameters.GetString("neighborhood");
                }
                string IdOffice = null;
                if (!String.IsNullOrEmpty(Parameters.GetString("office")))
                {
                    IdOffice = Parameters.GetString("office");
                }
                IEnumerable<Dictionary<string, string>> eneResult = EndecaUtility.GetFilteredListings(Website.IdWebsite , refinements, IdOffice, Parameters.GetString("keyword"), customNeighborhood, priceMin, priceMax, sqFeetMin, sqFeetMax, out totalRecords,  beds, baths,  new List<string>
                                                                                                                                                                                                                                                       {
                                                                     "PropertyThumbnail",
                                                                     "Photos",
                                                                     "FloorPlans",
                                                                     "RecordType",
                                                                     "AddrDisplay",
                                                                     "Address",
                                                                     "AddrState",
                                                                     "AddrStateAbbr",
                                                                     "AddrCity",
                                                                     "AddrZip",
                                                                     "AddrCountry",
                                                                     "AddrCounty",
                                                                     "AddrNeighborhood",
                                                                     "SqFeetInteriorDisplay",
                                                                     "LotSizeDisplay",
                                                                     "NameCountryISO3",
                                                                     "BathsFull",
                                                                     "BathsPartial",
                                                                     "Bedroom",
                                                                     "BuiltYear",
                                                                     "CommentsLong",
                                                                     "CommentsShort",
                                                                     "CommentsAlternative",
                                                                     "CommentsAlternativeShort",
                                                                      "CodeMarketStatus",
                                                                     "DecodeMarketStatus",
                                                                     "DecodeParking",
                                                                     "CodeListingType",
                                                                     "DaysOnMarket",
                                                                     "DecodePropertyType",
                                                                     "DecodePopularFeature",
                                                                     "DecodeListingDescriptionType",
                                                                     "IdAccount",
                                                                     "IdAccountGroup",
                                                                     "IdListing",
                                                                     "IdClient",
                                                                     "IdBroker",
                                                                     "IdAgents",
                                                                     "AgentDirectoryNames",
                                                                     "AgentDirectoryEmails",
                                                                     "AdvertiserName",
                                                                     "IdMLS",
                                                                     "Price",
                                                                     "PriceDisplay",
                                                                     "PriceLocalCurrency",
                                                                     "PriceLocal",
                                                                     "VideoTour",
                                                                     "VirtualTour",
                                                                     "OpenHouse1Date",
                                                                     "OpenHouse2Date",
                                                                     "OpenHouse3Date",
                                                                     "OpenHouse1Time",
                                                                     "OpenHouse2Time",
                                                                     "OpenHouse3Time",
                                                                     "PropertyWebsiteURL",
                                                                     "Subdivision",
                                                                     "RealEstateTaxAnnual",
                                                                     "MonthlyCCMaintenance",
                                                                     "GeoLatLng",
                                                                    "DateNewGTS","DateNewSource","UnitAptId"
                                                                 }, customFilters,
                                                                 IncludeRecentSales:IncludeRecentSales,
                                                                 PipelineType:Pipeline,
                                                                 SearchInterface: Parameters.GetString("si"), 
                                                                 IdAgent: IdAgent, 
                                                                 ShowBrokerListingsOnly: BrokerListingsOnly,
                                                                 Ids: ids.Count > 0 ? String.Join(" ", ids.ToArray()) : null, 
                                                                 UsePriceLocal:UsePriceLocal, NavNumERecs : Parameters.Exists("maxRecords") ? Parameters.GetInt64("maxRecords"):500 );
                listings.AddRange(eneResult.Select(ENERecord => new Listing(ENERecord, Website, UsePriceLocal:UsePriceLocal, Pipeline:Pipeline)));

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("ListingController GetFitleredListings {0}", Website.IdWebsite.ToString()), ex));
            }

            return new KeyValuePair<long, List<Listing>>(totalRecords, listings);


        }
        public static Listing GetExpiredListing(string IdListing, Website Website, bool UsePriceLocal = false)
        {
            List<string> idListingParts = IdListing.Split('-').ToList();
            idListingParts.Remove("expired");
            IdListing = String.Join("-", idListingParts.ToArray());

            Dictionary<string, string> eneListing = EndecaUtility.GetRecord(Website.IdWebsite, IdListing, PipelineType:Pipeline.ExpiredListings);
            return new Listing(eneListing, Website, Int32.MaxValue, UsePriceLocal: UsePriceLocal, Pipeline: Pipeline.ExpiredListings);
        }

        public static KeyValuePair<long, List<Listing>> GetOfflineListings(Website Website, bool UsePriceLocal = false)
        {
            List<Listing> listings = new List<Listing>();
            long totalRecords = 0;
            try
            {
                IEnumerable<Dictionary<string, string>> eneResult  =
                EndecaUtility.GetOfflineListings(Website.IdWebsite, out totalRecords, new List<string>
                                                                                          {
                                                                     "PropertyThumbnail",
                                                                     "Photos",
                                                                     "FloorPlans",
                                                                     "RecordType",
                                                                     "AddrDisplay",
                                                                     "Address",
                                                                     "AddrState",
                                                                     "AddrStateAbbr",
                                                                     "AddrCity",
                                                                     "AddrZip",
                                                                     "AddrCountry",
                                                                     "AddrCounty",
                                                                     "AddrNeighborhood",
                                                                     "SqFeetInteriorDisplay",
                                                                     "LotSizeDisplay",
                                                                     "NameCountryISO3",
                                                                     "BathsFull",
                                                                     "BathsPartial",
                                                                     "Bedroom",
                                                                     "BuiltYear",
                                                                     "CommentsLong",
                                                                     "CommentsShort",
                                                                     "CommentsAlternative",
                                                                     "CommentsAlternativeShort",
                                                                      "CodeMarketStatus",
                                                                     "DecodeMarketStatus",
                                                                     "CodeListingType",
                                                                     "DecodeParking",
                                                                     "DaysOnMarket",
                                                                     "DecodePropertyType",
                                                                     "DecodePopularFeature",
                                                                     "DecodeListingDescriptionType",
                                                                     "IdAccount",
                                                                     "IdAccountGroup",
                                                                     "IdListing",
                                                                     "IdClient",
                                                                     "IdBroker",
                                                                     "IdAgents",
                                                                     "AgentDirectoryNames",
                                                                     "AgentDirectoryEmails",
                                                                     "AdvertiserName",
                                                                     "IdMLS",
                                                                     "Price",
                                                                     "PriceDisplay",
                                                                     "VideoTour",
                                                                     "VirtualTour",
                                                                     "OpenHouse1Date",
                                                                     "OpenHouse2Date",
                                                                     "OpenHouse3Date",
                                                                     "OpenHouse1Time",
                                                                     "OpenHouse2Time",
                                                                     "OpenHouse3Time",
                                                                     "PropertyWebsiteURL",
                                                                     "Subdivision",
                                                                     "RealEstateTaxAnnual",
                                                                     "MonthlyCCMaintenance",
                                                                     "GeoLatLng",
                                                                    "DateNewGTS","DateNewSource","UnitAptId"
                                                                 });
                listings.AddRange(eneResult.Select(ENERecord => new Listing(ENERecord, Website, UsePriceLocal:UsePriceLocal, Pipeline:Pipeline.OfflineListings)));

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("ListingController GetOfflineListings {0}", Website.IdWebsite.ToString()), ex));
            }

            return new KeyValuePair<long, List<Listing>>(totalRecords, listings);

        }
        [RequiresAuthenticationAttribute]
        public static KeyValuePair<long, List<Listing>> GetExpiredListings( 
            string AddressDisplay, 
            bool ShowExclusive, 
            int loadedDaysAgo,
            bool UsePriceLocal = false)
        {
            var currentUser = ApplicationUser.Current;
            int IdAppUser = currentUser.IdAppUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            var Website = currentUser.Website;
            var Configuration = currentUser.Configuration;

            List<Listing> listings = new List<Listing>();
            long totalRecords = 0;

            if (string.IsNullOrEmpty(AddressDisplay) && !Configuration.GetBool("enableExpiredListingsOnLoad"))
            {
                return new KeyValuePair<long, List<Listing>>(0, new List<Listing>());
            }

            List<OfficeInfo> Offices = UserController.GetOffices();

            string IdOffice = null;
            string IdAgent = null;

            if (ShowExclusive)
            {
                if (currentUser.RecordType == RecordType.Agent)
                {
                    IdAgent = currentUser.IdUser;
                    IdOffice = IdAccount.ToString();
                }
                else
                {
                    // broker or virtual
                    IdOffice = IdAccount == 0 ? string.Join(",", Offices.Select(officeInfo => officeInfo.IdAccount).ToArray()) : IdAccount.ToString();
                }
            }
           
            try
            {
                
                IEnumerable<Dictionary<string, string>> eneResult =
                EndecaUtility.GetExpiredListingsBySearchTerm(Website.IdWebsite, AddressDisplay, "Address", IdOffice, IdAgent, out totalRecords, loadedDaysAgo);
                listings.AddRange(eneResult.Select(ENERecord => new Listing(ENERecord, Website, UsePriceLocal:UsePriceLocal, Pipeline:Pipeline.ExpiredListings)));

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("ListingController GetFitleredListings {0}", Website.IdWebsite.ToString()), ex));
            }

            return new KeyValuePair<long, List<Listing>>(totalRecords, listings);

        }
        public static List<Listing> GetListingsByIds(string IDs, Website Website, Pipeline PipelineType = Pipeline.ActiveListings)
        {
            List<Listing> listingsByIds = new List<Listing>();
            List<Dictionary<string, string>> eneRecords = EndecaUtility.GetRecords(Website.IdWebsite, IDs.Split(','), null,  PipelineType);
            if(eneRecords.Count > 0)
            {
                listingsByIds.AddRange(eneRecords.Select(ENERecord => new Listing(ENERecord, Website, Pipeline: PipelineType)));
            }
            return listingsByIds;
        }
        #endregion
        #region PocketListings
        public static Listing GetPocketListing(int IdListing, string AuthenticationToken)
        {
           SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdListing", IdListing),
                                            new SqlParameter("@AuthenticationToken", AuthenticationToken)
                                        };
            try
            {
                DataSet pListings = DbHelperSQL.RunProcedure("usp_Listing_GetPocketListingById", parameters, "pocketListing");
                if (pListings != null && pListings.Tables.Count > 0 )
                {
                    DataRow record = pListings.Tables[0].Rows[0];
                    string allowUpdate = record.Table.Columns.Contains("AllowUpdate")
                                             ? Convert.ToString(record["AllowUpdate"])
                                             : null;
                    Listing l = new Listing(Convert.ToString(record["ListingInfo"]), Convert.ToString(record["IdAgent"]),
                                            Convert.ToString(record["IdPocketListing"]), "PocketListing", Int32.MaxValue, allowUpdate);
                    return l;
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM Getting Pocket listing {0} Error ", IdListing), ex));

            }
            //
            return new Listing("", "", "", "");

        }
        public static List<Listing> GetPocketListings(int IdAccountGroup, int IdAccount)
        {
            List<Listing> pocketListings = new List<Listing>();
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdAccount", IdAccount),
                                            new SqlParameter("@IdAccountGroup", IdAccountGroup)
                                        };
            try
            {
                DataSet pListings = DbHelperSQL.RunProcedure("usp_Listing_GetPocketListings", parameters, "pocketListings");
                if (pListings != null)
                {
                    pocketListings.AddRange(from DataRow record in pListings.Tables[0].Rows select new Listing(Convert.ToString(record["ListingInfo"]), Convert.ToString(record["IdAgent"]), Convert.ToString(record["IdPocketListing"]), "PocketListing", AllowUpdate: Convert.ToString(record["AllowUpdate"])));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM Getting Pocket listings for {0} Error ", IdAccount), ex));

            }
            return pocketListings;
        }
        public static int AddPocketListing(string ListingInfo, int IdAccountGroup, int IdAccount, string IdAgent = null)
        {
            int idListing = -1;
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdAccount", IdAccount),
                                            new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                            new SqlParameter("@IdAgent", IdAgent),
                                            new SqlParameter("@ListingInfo", ListingInfo)
                                        };
            try
            {
                DataSet result = DbHelperSQL.RunProcedure("usp_Listing_CreatePocketListing", parameters, "listing");
                if (result.Tables[0].Rows.Count > 0)
                {
                    idListing = Convert.ToInt32(result.Tables[0].Rows[0]["IdListing"]);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Add Pocket Listing data {0}", ListingInfo), ex));
            }
            return idListing;
        }

        public static bool UpdatePocketListing(int IdListing, string AuthenticationToken, string ListingInfo=null, string Active=null)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdListing", IdListing),
                                            new SqlParameter("@ListingInfo", ListingInfo),
                                            new SqlParameter("@Active", Active),
                                            new SqlParameter("@AuthenticationToken", AuthenticationToken)
                                        };
            try
            {
               
                int RowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Listing_UpdatePocketListing", parameters, out RowsAffected);
                return (RowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Update Pocket Listing data {0}", ListingInfo), ex));
            }
            return false;
        }

        #endregion
        #region Showings And Instructions
        public static bool UpdateShowing(int IdShowing,
                                            string StartDate,
                                            string EndDate,
                                            int IdContactShowingAgent,
                                            int IdShowingStatusOption,
                                            string Note,
            string Buyer)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdShowingEvent", IdShowing),
                                                new SqlParameter("@StartDate", StartDate ),
                                                new SqlParameter("@EndDate", EndDate ),
                                                new SqlParameter("@IdContactShowingAgent", IdContactShowingAgent ),
                                                new SqlParameter("@IdShowingStatusOption", IdShowingStatusOption ),
                                                new SqlParameter("@Note", Note),
                                                new SqlParameter("@Buyer", Buyer)
                                            
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Listing_UpdateShowingEvent", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("UpdateShowing idshowing {0}", IdShowing ), ex));
            }
            return false;
        }
        public static bool DeleteShowing(int IdShowing)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdShowingEvent ", IdShowing)
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Listing_DeleteShowingEvent", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("DeleteShowing IdShowing {0}", IdShowing), ex));
            }
            return false;
        }


        public static bool AppendRecordLookup(string IdListing,
                                            string Thumbnail,
                                            string Channel,
                                            string Title)
        {
            int rowsAffected = 0;

            SqlParameter[] parameters = new SqlParameter[]
                                                        {
                                                            new SqlParameter("@IdRecord", IdListing),
                                                            new SqlParameter("@Channel", Channel),
                                                            new SqlParameter("@PropertyThumbnail", Thumbnail),
                                                            new SqlParameter("@Title", Title )
                                                        };
            try
            {                
                DbHelperSQL.RunProcedure("usp_Utility_AppendRecordLookup", parameters, out rowsAffected);
            }catch(Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("usp_Utility_AppendRecordLookup {0}", IdListing), ex));
            }

            return rowsAffected > 0;
        }

        public static bool AddShowing(string IdListing,
                                            string StartDate,
                                            string EndDate,
                                            int IdContactShowingAgent,
                                            int IdShowingStatusOption,
                                            string Note,
                                            string IdListingAgent,
                                            string Buyer)
        {            
            try
            {
                int rowsAffected = 0;
                IdListingAgent = IdListingAgent.Contains("^") ? IdListingAgent.Split('^')[0] : IdListingAgent; //first agent 
                //remove the client-a- part from idagent
                IdListingAgent = IdListingAgent.ToLower().Contains("-a-")
                    ? IdListingAgent.Split(new string[] {"-a-"}, StringSplitOptions.None)[1]:IdListingAgent;
                SqlParameter[]  parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdListing", IdListing),
                                                new SqlParameter("@StartDate", StartDate ),
                                                new SqlParameter("@EndDate", EndDate ),
                                                new SqlParameter("@IdContactShowingAgent", IdContactShowingAgent ),
                                                new SqlParameter("@IdShowingStatusOption", IdShowingStatusOption ),
                                                new SqlParameter("@Note", Note),
                                                new SqlParameter("@IdListingAgent", IdListingAgent) ,
                                                new SqlParameter("@Buyer", Buyer) 
                                            };
                
                rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Listing_CreateShowingEvent", parameters, out rowsAffected);
                return (rowsAffected > 0);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CreateShowingEvent idlisting {0}", IdListing), ex));
            }
            
            return false;
        }

        public static List<Showing> GetAllShowings(int IdAccount, int IdAccoungGroup, string IdAgent = null)
        {
            List<Showing> listingShowings = new List<Showing>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                              new SqlParameter("@IdAccount", IdAccount),
                                              new SqlParameter("@IdAccountGroup", IdAccoungGroup),
                                              new SqlParameter("@IdAgent", IdAgent)
                                            };
            try
            {
                DataSet showings = DbHelperSQL.RunProcedure("usp_Listing_GetShowingEvent", parameters, "showings");
                if (showings != null && showings.Tables.Count > 0 && showings.Tables[0].Rows.Count > 0)
                {
                    listingShowings.AddRange(from DataRow record in showings.Tables[0].Rows select new Showing(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM Getting All Showings  for Account {0} Error ", IdAccount), ex));

            }
            return listingShowings;
        } 
        public static List<Showing> GetShowings(string IdListing)
        {
            List<Showing> listingShowings = new List<Showing>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                              new SqlParameter("@IdListing", IdListing)
                                            };
            try
            {
                DataSet showings = DbHelperSQL.RunProcedure("usp_Listing_GetShowingEventById", parameters, "showings");
                if (showings != null)
                {
                    listingShowings.AddRange(from DataRow record in showings.Tables[0].Rows select new Showing(record));
                }

                //Showing test = new Showing();
                //test.IdShowing = 1999999;
                //test.IdShowingType = 20;
                //test.StartDate = DateTime.Now.ToString();
                //test.EndDate = DateTime.Now.ToString();
                //listingShowings.Add(test);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM Getting Showings  for listing {0} Error ", IdListing), ex));

            }
            return listingShowings;
        }

        public static Instructions GetInstructions(string IdListing)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                              new SqlParameter("@IdListing", IdListing)
                                            };
            try
            {
                DataSet instructions = DbHelperSQL.RunProcedure("usp_Listing_GetShowingInstruction", parameters, "instructions");
                if (instructions != null)
                {
                   return (instructions.Tables[0].Rows.Count > 0) ? new Instructions(instructions.Tables[0].Rows[0]):
                        new Instructions();
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM Getting Showing Instructions for User{0} Error ", IdListing), ex));

            }
            return new Instructions();
        }

        public static bool UpdateInstructions(string IdListing,
                                            char IfActive,
                                            char IfVacant,
                                            int IdShowingInstructionOption,
                                            int IdEntryInstructionOption,
                                            string InstructionDetail,
                                            string Note)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdListing", IdListing),
                                                new SqlParameter("@ActivelyShown", IfActive),
                                                new SqlParameter("@Vacant", IfVacant),
                                                new SqlParameter("@IdShowingInstructionOption", IdShowingInstructionOption),
                                                new SqlParameter("@IdEntryInstructionOption", IdEntryInstructionOption),
                                                new SqlParameter("@InstructionDetail", InstructionDetail),
                                                new SqlParameter("@SpecialNotes", Note)
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Listing_UpdateShowingInstruction", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("UpdateShowingInstructions IdListing {0}", IdListing), ex));
            }
            return false;
        }
        #endregion
        #region Property Website Methods

        public static int CreatePropertyWebsite(string IdListing, int? IdTemplate)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdListing", IdListing ),
                                                new SqlParameter("@IdTemplate", IdTemplate )
                                            };

            try
            {
                DataSet propertyWebsiteData = DbHelperSQL.RunProcedure("usp_Listing_CreatePropertyWebsite", parameters, "propertyWebsiteData");
                if (propertyWebsiteData != null)
                {
                    DataRow row = propertyWebsiteData.Tables[0].Rows[0];
                    return Convert.ToInt32(row["IdPropertyWebsite"]);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM GetPropertyWebsite IdListing[ {0} ] Error ", IdListing), ex));

            }
           
            return -1;
            
        }
        public static bool UpdatePropertyWebsite(int IdPropertyWebsite, int ProcessStatus, string ResponseLog = null, string WebsiteUrl = null, string DomainName=null, string UserName = null, string Password = null, string SiteSettings = null)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdPropertyWebsite", IdPropertyWebsite),
                                                new SqlParameter("@ProcessStatus", ProcessStatus),
                                                new SqlParameter("@ResponseLog", ResponseLog),
                                                new SqlParameter("@WebsiteUrl", WebsiteUrl),
                                                new SqlParameter("@DedicatedDomain", DomainName),
                                                new SqlParameter("@UserName", UserName),
                                                new SqlParameter("@Password", Password),
                                                new SqlParameter("@SiteSettings", SiteSettings)
                                            };


            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Listing_UpdatePropertyWebsite", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM Update Property Website id[ {0} ] [{1}] Error ", IdPropertyWebsite, ResponseLog), ex));

            }
            return false;
            
        }
        
        public static PropertyWebsite GetPropertyWebsite(string IdListing)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdListing", IdListing )
                                            };

            PropertyWebsite pw = new PropertyWebsite(-1);

            try
            {
                DataSet propertyWebsiteData = DbHelperSQL.RunProcedure("usp_Listing_GetPropertyWebsite", parameters, "propertyWebsiteData");
                if (propertyWebsiteData != null)
                {
                    
                    if(propertyWebsiteData.Tables[0].Rows.Count > 0)
                    {
                        DataRow row = propertyWebsiteData.Tables[0].Rows[0];
                        pw = new PropertyWebsite(row);
                    }
                    else
                    {
                        pw = new PropertyWebsite(-10);
                    }                    
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM GetPropertyWebsite IdListing[ {0} ] Error ", IdListing), ex));

            }
            return pw;
        }
        #endregion
        public static bool DeleteListingExpense(int IdListingExpense)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                                                {
                                                    new SqlParameter("@IdListingExpense", IdListingExpense)
                                                };

                int RowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Listing_DeleteExpense", parameters, out RowsAffected);
                return (RowsAffected > 0);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("ListingController DeleteListingExpense {0}", IdListingExpense), ex));
            }
            return false;
        }
        public static ListingExpense AddListingExpense(string IdListing, string Date, string Category, double Amount, string Comments, string Attachments)
        {
            
            try
            {
                SqlParameter amount = new SqlParameter();
                amount.ParameterName = "@Amount";
                amount.SqlDbType = SqlDbType.Money;
                amount.Value = Amount;
               
               SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdListing", IdListing ),
                                                new SqlParameter("@DateCreated", Date ),
                                                new SqlParameter("@Comments", Comments ),
                                                new SqlParameter("@Attachments", Attachments ),
                                                new SqlParameter("@Category", Category ),
                                                amount
                                            };
               
               DataSet listingexpenses = DbHelperSQL.RunProcedure("usp_Listing_CreateExpense", parameters, "listingexpenses");

                if (listingexpenses != null && listingexpenses.Tables.Count > 0 && listingexpenses.Tables[0].Rows.Count > 0)
                {
                   return new ListingExpense(listingexpenses.Tables[0].Rows[0]);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("ListingController AddListingExpense {0}", IdListing), ex));
            }
            return null;
        }
        public static List<ListingExpense> GetListingExpenses(string IdListing)
        {
            List<ListingExpense> result = new List<ListingExpense>();
            try
            {
               SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdListing", IdListing )
                                            };

               DataSet listingexpenses = DbHelperSQL.RunProcedure("usp_Listing_GetExpense", parameters, "listingexpenses");

                if (listingexpenses != null && listingexpenses.Tables.Count > 0)
                {
                    result.AddRange(from DataRow record in listingexpenses.Tables[0].Rows select new ListingExpense(record));
                }
               
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("ListingController GetListingExpense {0}", IdListing), ex));
                return null;
            }
            return result;
        }
        
        public static string GetListingRawDataById(string IdListing)
        {
            if(String.IsNullOrEmpty( IdListing))
            {
                return "{\"Status\":false,\"Data\":null,\"Message\":\"Error\"}";
            }
            try
            {
                IdListing = IdListing.Split(new string[] { "-l-" }, StringSplitOptions.None)[1].ToUpper();
                SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdListing", IdListing )
                                            };
                DataSet listingRawData = DbHelperSQL.RunProcedure("usp_Listings_GetRawXMLDataById", parameters, "listingrawxml");
                if(listingRawData!=null  && listingRawData.Tables.Count > 0 && listingRawData.Tables[0].Rows.Count > 0 )
                {
                    string date = Convert.ToString(listingRawData.Tables[0].Rows[0]["DateAvailable"])!=""?Convert.ToDateTime(listingRawData.Tables[0].Rows[0]["DateAvailable"]).ToLongDateString():"";
                    string xml = "<Data>" + Convert.ToString(listingRawData.Tables[0].Rows[0]["RawData"]) +
                                 Convert.ToString(listingRawData.Tables[0].Rows[0]["Sellers"]) +
                                 "<DateAvailable>" + date + "</DateAvailable>" + "</Data>";
                    string rawData = SerilizeXmlNode(xml);
                    return rawData;
                    //return JsonConvert.SerializeXmlNode(doc);
                }

            }catch(Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM GetListingRawDataById IdListing[ {0} ] Error ", IdListing), ex));

            }
            return "{\"Status\":false,\"Data\":null,\"Message\":\"Error\"}";
        }

        

        private static string SerilizeXmlNode(string Xml)
        {
            
                XDocument d = XDocument.Parse(Xml);
                foreach (var des in d.Descendants())
                    des.RemoveAttributes();
                XmlDocument doc = new XmlDocument();
                using (var xmlReader = d.CreateReader())
                {
                    doc.Load(xmlReader);
                }
                return JsonConvert.SerializeXmlNode(doc); 
            
        }
        private static List<string> GetListingsFromRawData(int IdWebsite, 
            int IdAccount, 
            int IdAccountGroup, 
            string Owner, 
            string StartDate,
            string EndDate,
            string RentalTerms)
        {
            List<string> listings = new List<string>();
           
            if(!String.IsNullOrEmpty(Owner))
            {
                Owner = Regex.Replace(Owner, @"\s+", " ");
            }
            
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdAccount", IdAccount),
                                            new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                            new SqlParameter("@Owner", Owner),
                                            new SqlParameter("@StartDate", StartDate),
                                            new SqlParameter("@EndDate", EndDate),
                                            new SqlParameter("@RentalTerms", RentalTerms)
                                        };
            try
            {
                DataSet rawData = DbHelperSQL.RunProcedure("usp_Listing_RawXML_GetListingsByFilter", parameters, "rawData", BaseConfiguration.CRMListingsConnectionString);
                if (rawData != null)
                {
                    listings.AddRange(from DataRow record in rawData.Tables[0].Rows select String.Format("{0}-l-{1}",IdWebsite, Convert.ToString(record["IdListing"]).ToLower()));
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM Getting Raw Data for SearchFilters listings [owner]{0}, [dates]{1} -  {2}, [account] {3} Error ", Owner, StartDate, EndDate, IdAccount), ex));

            }
            return listings;
        }

        public static List<RecommendedListing> GetRecommendedListings(string RecommendedLeadToken, Website Website)
        {
            List<Listing> result = new List<Listing>();
            List<string> Ids = new List<string>();
            List<RecommendedListing> recommendedListings = new List<RecommendedListing>();
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@RecommendedLeadToken", RecommendedLeadToken )
                                            };

                DataSet listings = DbHelperSQL.RunProcedure("usp_CRM_GetRecommendedListings", parameters, "recommendedlistings");

                if (listings != null && listings.Tables.Count > 0 && listings.Tables[0].Rows.Count > 0)
                {
                    recommendedListings.AddRange(from DataRow record in listings.Tables[0].Rows
                                                 select new RecommendedListing(record));
                    Ids.AddRange(from DataRow record in listings.Tables[0].Rows select Convert.ToString(record["IdListing"]));
                    result = GetListingsByIds(String.Join(",", Ids), Website, Pipeline.ExpiredListings);
                    foreach(RecommendedListing L in recommendedListings)
                    {
                        Listing listingdata = result.FirstOrDefault(R => R.IdListing == L.IdListing);
                        
                        if(listingdata!=null)
                        {
                            L.ListingAddress = listingdata.AddressDisplay;
                            L.PropertyThumbnail = listingdata.PropertyThumbnail;
                            L.Expired = listingdata.Expired;
                        }
                        else
                        {
                            L.IdListing = null;
                        }
                    }
                    recommendedListings.RemoveAll(X => X.IdListing == null);
                }
                return recommendedListings;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("ListingController GetRecommendedListings {0}", RecommendedLeadToken), ex));
               
            }
            return null;
        }

        public static bool DeletePocketListing(int IdListing, string AuthenticationToken)
        {
            return UpdatePocketListing(IdListing, AuthenticationToken, null, "N");

        }

        public static bool UpdateListingNote(int IdNote, string Note, string IdAgent)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                                                {
                                                    new SqlParameter("@IdNote", IdNote),
                                                    new SqlParameter("@Note", Note),
                                                    new SqlParameter("@IdAgent", IdAgent)
                                                };

                string parametersValues = String.Join(",", parameters.Select(P => String.Format("{0}='{1}'", P.ParameterName, (P.Value != null) ? P.Value.ToString() : null)).ToArray());

                int RowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_UpdateListingNote", parameters, out RowsAffected);
                return (RowsAffected > 0);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("ListingController Update Listing Note {0}", IdNote), ex));
            }
            return false;
        }

        public static List<ListingNote> GetListingNotes (string IdListing)
        {
            List<ListingNote> result = new List<ListingNote>();
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdListing", IdListing )
                                            };

                DataSet listingnotes = DbHelperSQL.RunProcedure("usp_CRM_GetListingNoteById", parameters, "listingnotes");

                if (listingnotes != null && listingnotes.Tables.Count > 0)
                {
                    result.AddRange(from DataRow record in listingnotes.Tables[0].Rows select new ListingNote(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("ListingController GetListingNotes {0}", IdListing), ex));
                return null;
            }
            return result;
        }
        public static bool AddListingNote(string IdListing, string Note, string IdAgent)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdListing", IdListing ),
                                                new SqlParameter("@Note", Note ),
                                                new SqlParameter("@IdAgent", IdAgent)
                                            };
                int RowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_CreateListingNote", parameters, out RowsAffected);
                return (RowsAffected > 0);
               
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("ListingController AddListingNote {0}", IdListing), ex));
            }
            return false;
        }

        public static MarketingRequest GetListingMarketingRequest(string IdListing)
        {
            List<ListingNote> result = new List<ListingNote>();
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdListing", IdListing )
                                            };

                DataSet marketingrequest = DbHelperSQL.RunProcedure("usp_Listing_GetListingMarketingRequest", parameters, "listingmarketingrequest");

                if (marketingrequest != null && marketingrequest.Tables.Count > 0 && marketingrequest.Tables[0].Rows.Count > 0)
                {
                    return new MarketingRequest(marketingrequest.Tables[0].Rows[0]);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("ListingController GetListingMarketRequest {0}", IdListing), ex));
                return null;
            }
            return null;
        }
        public static bool CreateListingMarketingRequest(string IdListing, string MarketingRequestData, int CreatedBy, int PreferredDesigner, string Comments)
        {
            string parametersValues = "";
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdListing", IdListing ),
                                                new SqlParameter("@MarketingRequestData", MarketingRequestData),
                                                new SqlParameter("@CreatedBy", CreatedBy ),
                                                new SqlParameter("@PreferredDesigner", PreferredDesigner ),
                                                new SqlParameter("@Comments", Comments  )
                                            };
                parametersValues = String.Join(",", parameters.Select(P => String.Format("{0}='{1}'", P.ParameterName, (P.Value != null) ? P.Value.ToString() : null)).ToArray());

                int RowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Listing_CreateListingMarketingRequest", parameters, out RowsAffected);
                return (RowsAffected > 0);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("ListingController usp_Listing_CreateListingMarketingRequest {0}", parametersValues), ex));
            }
            return false;
            
        }
    }


}