 using System;
 using System.Collections.Generic;
 using System.Data;
 using System.Data.SqlClient;
 using System.Diagnostics;
 using System.Linq;
 using Endeca.Navigation;
 using Gabriels.CRM.BusinessLayer.Entities.Enums;
 using Gabriels.CRM.Common.Logging;

namespace Gabriels.CRM.LeadCore.Utilities
{
    
    public enum Pipeline
    {
        ActiveListings = 1,
        ExpiredListings = 2,
        OfflineListings = 4
    }
    public class ConnectionInfo
    {
        private Pipeline _type = Pipeline.ActiveListings; //default;
        public Pipeline Type
        {
            get { return _type; }
        }
        private string _host = ""; //default;
        public string Host
        {
            get { return _host; }
        }
        private int _port = 0;
        public int Port
        {
            get { return _port; }
        }
        public ConnectionInfo(Pipeline ConnectionType, String Connection)
        {
            _type = ConnectionType;
            if (Connection.Contains(":"))
            {
                string[] arr = Connection.Split(':');
                _host = arr[0];
                _port = Convert.ToInt32(arr[1]);
            }

        }
        

    }
    public static class CustomFilterHelper
    {
        private  enum CustomFilters
        {
            OpenHousesPlus2Days = 1,
            NewListingsLast7Days = 2,
            PriceChangesLast60Days = 3
        }

        public static List<KeyValuePair<string, string>> GetCustomFilters(int IdAccount, int IdAccountGroup)
        {
            List<KeyValuePair<string, string>> filters = new List<KeyValuePair<string, string>>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                              new SqlParameter("@IdAccount", IdAccount),
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup)
                                            };
            try
            {
                DataSet custFilters = DbHelperSQL.RunProcedure("usp_Listing_GetCustomFilter", parameters, "filters");
                if (custFilters != null)
                {
                    filters.AddRange(from DataRow record in custFilters.Tables[0].Rows select new KeyValuePair<string, string>(Convert.ToString(record["Name"]), 
                        Convert.ToString(record["IdFilter"]) + "|" + Convert.ToString(record["Name"])));
                    //_Filters = new Dictionary<string, List<KeyValuePair<string, string>>> { { "Custom Filters", filters } };
                }
               

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("Getting custom filters for {0}-{1} Error ", IdAccountGroup, IdAccount), ex));
                
            }
            
            return filters;
        }
        //here we will modify ENEQuery ? ...
        public static ENEQuery SetCustomFiltersToENEQuery(string IdFilters, ENEQuery EneQuery)
        {
            if (String.IsNullOrEmpty(IdFilters)) return EneQuery;
            List<CustomFilters> filters = IdFilters.Split(',').Select(S => (CustomFilters)Convert.ToInt32(S)).ToList();
            if (filters.Count == 0) return EneQuery;
            int ind = EneQuery.NavRangeFilters.Count;
            foreach(CustomFilters filter in filters)
            {
               switch (filter)
                {
                    case CustomFilters.OpenHousesPlus2Days:
                        {
                            DateTime st = new DateTime(1970, 1, 1);
                            TimeSpan t = (DateTime.Now.ToUniversalTime() - st);
                            Int64 now = (Int64)(t.TotalMilliseconds + 0.5);

                            t = (DateTime.Now.AddDays(2).ToUniversalTime() - st);
                            
                            Int64 in2Days = (Int64)(t.TotalMilliseconds + 0.5);
                            EneQuery.NavRangeFilters.Add(ind,
                                                             new RangeFilter(
                                                                 String.Format("OpenHouse1Date|BTWN {0} {1}", now, in2Days)));
                            ind++;
                            break;
                        }
                    case CustomFilters.NewListingsLast7Days:
                        {
                            EneQuery.NavRangeFilters.Add(ind, new RangeFilter(String.Format("DaysOnMarket|LTEQ {0}", 7)));
                            ind += 1;
                            break;
                        }
                    case CustomFilters.PriceChangesLast60Days:
                        {
                            int searchInd = EneQuery.NavERecSearches.Count;
                            EneQuery.NavERecSearches.Add(searchInd, new ERecSearch("PriceChangeFlag", "Y"));
                            break;
                        }
                  
                }
            }
            return EneQuery;

        }
    }
    public static class EndecaUtility
    {

        #region Private Members

        private static Dictionary<int, int> WebsiteOverrideLookup = new Dictionary<int, int>();

        /// <summary>
        /// the lookup to get Pipeline info by idwebsite
        /// </summary>
        private static List<KeyValuePair<int, List<ConnectionInfo>>>  PipelinesInfoLookup { get; set; }

        private static Dictionary<int, Dictionary<string, List<KeyValuePair<string, string>>>> RefinementsLookup = new Dictionary<int, Dictionary<string, List<KeyValuePair<string, string>>>>();
      
        private static List<KeyValuePair<int, List<ConnectionInfo>>> GetPipelinesLookup()
        {
            List<KeyValuePair<int, List<ConnectionInfo>>> lookup = new List<KeyValuePair<int, List<ConnectionInfo>>>();
            try
            {

                SqlDataReader dataReader = DbHelperSQL.ExecuteReader("usp_CRM_GetPipelineConnectionString");
                while (dataReader.Read())
                {
                    int IdWebsite = OverrideIdWebsite(Convert.ToInt32(dataReader["IdWebsite"]));
                    List<ConnectionInfo> temp = new List<ConnectionInfo>();
                    temp.Add(new ConnectionInfo(Pipeline.ActiveListings, dataReader["ConnectionString"].ToString()));
                    temp.Add(new ConnectionInfo(Pipeline.ExpiredListings, dataReader["ConnectionString_ExpiredListings"].ToString()));
                    temp.Add(new ConnectionInfo(Pipeline.OfflineListings, dataReader["ConnectionString_OfflineListings"].ToString()));
                    lookup.Add(new KeyValuePair<int, List<ConnectionInfo>>(IdWebsite, temp));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("EndecaUtility Initialization GetPipelinesLookup error", ex));
            }

            return lookup;
        }
        #endregion
        static EndecaUtility()
        {
            WebsiteOverrideLookup.Add(288, 561);
            WebsiteOverrideLookup.Add(398, 561);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="IdWebsite"></param>
        /// <param name="Term"></param>
        /// <param name="Levels"></param>
        /// <param name="Language"></param>
        /// <param name="PipelineType"></param>
        /// <returns></returns>
        //public static List<KeyValuePair<string, string>> GetSuggestList(int IdWebsite, string Term, IEnumerable<int> Levels, string CountryRegionId, string Language = "ENG", Pipeline PipelineType = Pipeline.ActiveListings)
        public static List<KeyValuePair<string, string>> GetSuggestList(int IdWebsite, string Term, IEnumerable<int> Levels, string Language = "ENG", Pipeline PipelineType = Pipeline.ActiveListings)
        {
            List <KeyValuePair<string, string>> recList = new List<KeyValuePair<string, string>>();
            string eqlLevels = String.Format("({0})",
                                             String.Join(" or ",
                                                         Levels.Select(Level => String.Format("Level={0}", Level)).
                                                             ToArray()));
            string eqlLanguage = String.Format("(Language = \"{0}\")", Language.ToUpper());
            string eqlTypeKey = "(TypeKey = \"R\")";
            Term = System.Threading.Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(Term.ToLower());
            string eqlMatchesTerm = String.Format("(endeca:matches(., \"SuggestFull\", \"{0}*\", \"all\"))",
                                                  Term.Replace(" ", "-"));
            
            //just in case we will want to start from begining...
            string eqlMatchesForExactBeg = GetSuggestEQLExpression(Term);
            string eqlLimitByRegion = "";

            //CUSTOM LOGIC to limit returned result to location VALUES FOR REGION IDs ARE HARDCODED 
            //BHHSNJ -- PRE-FILTER LOCATION SUGGESTION LIMITING TO NEW JERSEY 
            if(IdWebsite==514)
            {
                eqlLimitByRegion = String.Format(" and (IdRegionState = \"{0}\")", "200037");
            }
            //DECKER BULLOCK -- PRE-FILTER LOCATION SUGGESTION LIMITING TO MARIN COUNTY
            if (IdWebsite == 288)
            {
                eqlLimitByRegion = String.Format(" and (IdRegionState = \"{0}\")", "200006");
            }
            //WARBURG REALTY -- PRE-FILTER LOCATION SUGGESTION LIMITING TO NYC
            if(IdWebsite == 533)
            {
                eqlLimitByRegion = String.Format(" and (IdRegionState = \"{0}\")", "200040");
            }
            //END CUSTOM LOGIC

            string eqlExpression = String.Format("collection()/record[{0} and {1} and {2} and {3} and {4} {5}]", eqlLevels,
                                                 eqlLanguage, eqlMatchesTerm, eqlMatchesForExactBeg, eqlTypeKey, eqlLimitByRegion);
            
            try
            {
                 ENEQuery eneQuery = new ENEQuery
                        {
                            NavRecordStructureExpr = eqlExpression,
                            NavDescriptors = new DimValIdList(),
                            NavNumERecs = 50
                        };

                        eneQuery.NavDescriptors.AddDimValueId(0);
                        eneQuery.Selection = SetIncludedRecordAttributes(new List<string> { "SuggestFull", "Level", "DimValId", "IdRegion" });
                        HttpENEConnection httpEneConnection = SetConnection(OverrideIdWebsite(IdWebsite), PipelineType);
                        ENEQueryResults eneQueryResults = httpEneConnection.Query(eneQuery);
                            if (eneQueryResults == null)
                            {
                                return recList;
                            }
                            if (!eneQueryResults.ContainsNavigation())
                            {
                                return recList;
                            }
                            if (eneQueryResults.Navigation.ERecs == null) { return recList; }
                            ERecList records = eneQueryResults.Navigation.ERecs;
                            recList.AddRange(from ERec rec in records select new KeyValuePair<string, string>(rec.Properties["SuggestFull"].ToString(), String.Format("{0}:{1}", rec.Properties["DimValId"].ToString(), rec.Properties["IdRegion"].ToString())));
            }
            catch(Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("GetSuggestList {0}", eqlExpression), ex));

            }

            return recList;

        }
        
        /// <summary>
        /// Returnes cached refinemntes for search filters
        /// </summary>
        /// <param name="IdWebsite"></param>
        /// <param name="Refinements"></param>
        /// <returns></returns>
        public static Dictionary<string, List<KeyValuePair<string, string>>> GetWebsiteFilters(int IdWebsite, int IdAccount, int IdAccountGroup)
        {
            //we should not pass refinements but define it here. as we are cashing them...
            IdWebsite = OverrideIdWebsite(IdWebsite);
            IEnumerable<string> refinements = new List<string>
                                                  {
                                                      "PropertyType",
                                                      "Channel",
                                                      "LifeStyle",
                                                      "Open_House",
                                                      "DataSourceType",
                                                      "PetPolicy",
                                                      "Areas",
                                                      "Parking",
                                                      "Lot_Acreage"
                                                  };
            if (!RefinementsLookup.ContainsKey(IdWebsite) || RefinementsLookup[IdWebsite] == null)
            {
                List<KeyValuePair<string, string>> agents = new List<KeyValuePair<string, string>>();
                List<KeyValuePair<string, string>> offices = new List<KeyValuePair<string, string>>();
                SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAgent", null),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccount)
                                            };
                try
                {
                    DataSet agentslist = DbHelperSQL.RunProcedure("usp_CRM_GetAgents", parameters, "agents");
                    if (agentslist != null)
                    {
                        foreach(DataRow record in agentslist.Tables[0].Rows )
                        {
                           string agentName = (record.Table.Columns.Contains("AgentNameFirst")) ? Convert.ToString(record["AgentNameFirst"]) : "";
                            agentName +=  (record.Table.Columns.Contains("AgentNameLast")) ? " " + Convert.ToString(record["AgentNameLast"]) : "";
                            agentName = agentName.Trim();

                            string agentId = (record.Table.Columns.Contains("IdAgent")) ? Convert.ToString(record["IdAgent"]) : "";
                            agents.Add(new KeyValuePair<string, string>(agentName, agentId + "|" + agentName));
                        }
                    }

                    DataSet officelist = DbHelperSQL.RunProcedure("usp_CRM_GetClientOffice", new SqlParameter[]
                                            {
                                                new SqlParameter("@IdWebsite", IdWebsite)
                                            }, "offices");
                    if (officelist != null)
                    {
                        foreach (DataRow record in officelist.Tables[0].Rows)
                        {
                            string officeName =String.Format( "{0} ({1})", Convert.ToString(record["AccountName"]), Convert.ToString(record["IdAccount"]));
                            string officeId = Convert.ToString(record["IdAccount"]);
                            offices.Add(new KeyValuePair<string, string>(officeName, officeId + "|" + officeName));
                        }
                    }


                }
                catch (Exception ex)
                {
                    ExceptionLogger.LogException(
                        new CRMException(String.Format("EndecaUtility: CRM GetDBAgents for WebsiteFilters   {0} Error ", IdAccount), ex));

                }

                //get custom neighborhoods
                List<KeyValuePair<string, string>> customNeihgborhood = new List<KeyValuePair<string, string>>();
                parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdWebsite", IdWebsite)
                                            };
                try
                {
                    DataSet customneighlist = DbHelperSQL.RunProcedure("usp_CRM_GetCustomNeighborhoods", parameters, "customeneighborhoods");
                    if (customneighlist != null)
                    {
                        foreach (DataRow record in customneighlist.Tables[0].Rows)
                        {
                            string nName = Convert.ToString(record["Name"]);
                            string nValue = String.Format("{0}:{1}|{0}", Convert.ToString(record["Name"]), Convert.ToString(record["RegionId"]));
                            customNeihgborhood.Add(new KeyValuePair<string, string>(nName, nValue));
                        }
                    }

                }
                catch (Exception ex)
                {
                    ExceptionLogger.LogException(
                        new CRMException(String.Format("EndecaUtility: CRM usp_CRM_GetCustomNeighborhoods for WebsiteFilters   {0} Error ", IdWebsite), ex));

                }

                /*customNeihgborhood.Add(new KeyValuePair<string, string>("Debordieu Colony", "Debordieu Colony:2000470000125.001|Debordieu Colony"));*/
                

                Dictionary<string, List<KeyValuePair<string, string>>> filters = GetSearchFilters(IdWebsite, IdAccount, IdAccountGroup, refinements);
                if(filters!=null)
                {
                    filters.Add("agents", agents);
                    filters.Add("offices", offices);
                    filters.Add("neighborhood", customNeihgborhood);
                    RefinementsLookup.Add(IdWebsite, filters);                    
                }
                
            }
            return RefinementsLookup[IdWebsite];
            
        }
        

        /// <summary>
        /// Used to get record/records by search term
        /// </summary>
        /// <param name="SearchId"></param>
        /// <param name="Term"></param>
        /// <param name="RecordType"></param>
        /// <param name="RecordAttributes"></param>
        /// <returns></returns>
        public static List<Dictionary<string, string>> GetRecordsBySearchTerm(int IdWebsite, 
            string SearchId, 
            string Term, 
            RecordType RecordType = RecordType.Undefined, 
            List<string> RecordAttributes = null, 
            Pipeline PipelineType = Pipeline.ActiveListings)
        {
            IdWebsite = OverrideIdWebsite(IdWebsite);
            List<Dictionary<string, string>> recList = new List<Dictionary<string, string>>();
            if (String.IsNullOrEmpty(SearchId))
            {
                return recList;
            }
            string type = "";
            switch (RecordType)
            {
                case RecordType.Listing:
                    type = "L";
                    break;
                case RecordType.Agent:
                    type = "A";
                    break;
                case RecordType.Broker:
                    type = "B";
                    break;
            }

           

            ENEQuery eneQuery = new ENEQuery
            {
                NavRecordStructureExpr = (!string.IsNullOrEmpty(type)) ? String.Format("collection()/record[RecordType=\"{0}\" and IdClient={1}]", type, IdWebsite) : "",
                NavDescriptors = new DimValIdList(),
                NavRangeFilters = new RangeFilterList(),
                NavNumERecs = 500,
                NavERecSearches = new ERecSearchList()
            };
            //that will create a navigation query?
            eneQuery.NavDescriptors.AddDimValueId(0);

            ERecSearchList erecSearchList = new ERecSearchList { { 0, new ERecSearch(Term, SearchId) } };
            eneQuery.NavERecSearches = erecSearchList;
            try
            {
                if (RecordAttributes != null && RecordAttributes.Any())
                {
                    eneQuery.Selection = SetIncludedRecordAttributes(RecordAttributes);
                }
                HttpENEConnection httpEneConnection = SetConnection(IdWebsite, PipelineType);
                ENEQueryResults eneQueryResults = httpEneConnection.Query(eneQuery);
                if (eneQueryResults == null)
                {
                    return recList;
                }
                if (!eneQueryResults.ContainsNavigation())
                {
                    return recList;
                }
                if (eneQueryResults.Navigation.ERecs == null) { return recList; }
                ERecList records = eneQueryResults.Navigation.ERecs;
                recList.AddRange(from ERec rec in records
                                 select
                                     rec.Properties.Keys.Cast<string>().ToDictionary(Key => Key, Key => rec.Properties[Key].ToString()));
                return recList;

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Querying Endeca GetRecordsBySearchTerm {0}{1}", SearchId, Term)));
                return recList;
            }

        }

        #region LEGACY CODE - NOT USED
        ///// <summary>
        ///// Gets the list of agents for Broker
        ///// </summary>
        ///// <param name="BrokerId">Endeca Broker Id</param>
        ///// <param name="RecordAttributes">Endeca record properties</param>
        ///// <returns></returns> 
        //public static IEnumerable<Dictionary<string, string>> GetBrokerAgents(int IdWebsite, string BrokerId,  List<string> RecordAttributes = null)
        //{
        //    return GetRecordsBySearchTerm(IdWebsite, BrokerId, "IdBroker", RecordType.Agent, RecordAttributes);
        //}
      

        ///// <summary>
        ///// Gets the list of agents for Website
        ///// </summary>
        ///// <param name="IdWebsite">Endeca Broker Id</param>
        ///// <param name="RecordAttributes">Endeca record properties</param>
        ///// <returns></returns> 
        //public static IEnumerable<Dictionary<string, string>> GetWebsiteAgents(int IdWebsite, List<string> RecordAttributes = null)
        //{
        //    return GetRecordsBySearchTerm(IdWebsite, IdWebsite.ToString(),  "Client", RecordType.Agent, RecordAttributes);
        //}
        #endregion


        #region GetRecord and GetRecords
        /// <summary>
        /// used to get the list of enerecords as Dictionary from Endeca
        /// </summary>
        /// <param name="Ids"></param>
        /// <param name="RecordAttributes"></param>
        /// <returns></returns>
        public static List<Dictionary<string, string>> GetRecords(int IdWebsite, List<string> Ids, List<string> RecordAttributes = null, Pipeline PipelineType = Pipeline.ActiveListings)
        {

            List<Dictionary<string, string>> recList = new List<Dictionary<string, string>>();
            if (Ids.Count == 0)
            {
                return recList;
            }
            return GetRecords(IdWebsite, Ids.ToArray(), RecordAttributes);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="IdWebsite"></param>
        /// <param name="ErecsIds"></param>
        /// <param name="RecordAttributes"></param>
        /// <param name="PipelineType"></param>
        /// <returns></returns>
        public static List<Dictionary<string, string>> GetRecords(int IdWebsite, string[] Ids, List<string> RecordAttributes = null, Pipeline PipelineType = Pipeline.ActiveListings)
        {
            IdWebsite = OverrideIdWebsite(IdWebsite);
            // TODO: lets think of property list that we are not bringing heavy data
            List<Dictionary<string, string>> recList = new List<Dictionary<string, string>>();
            if (Ids == null || !Ids.Any())
            {

                return recList;

            }
            ENEQuery eneQuery = new ENEQuery
            {
                NavDescriptors = new DimValIdList(),
                NavNumERecs = 100,
                NavRecordStructureExpr = String.Format("collection()/record[{0}]", String.Join(" or ", Ids.Select(S => String.Format("IdListing=\"{0}\"", S)).ToList())),
                NavERecSearches = new ERecSearchList(),
                NavRangeFilters = new RangeFilterList()
            };
            eneQuery.NavDescriptors.AddDimValueId(0);
            
            
            ENEQueryResults eneQueryResults;
            try
            {
                if(RecordAttributes!=null && RecordAttributes.Any())
                {
                    eneQuery.Selection = SetIncludedRecordAttributes(RecordAttributes);
                }
                HttpENEConnection httpEneConnection = SetConnection(IdWebsite, PipelineType);
                eneQueryResults = httpEneConnection.Query(eneQuery);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Querying Endeca {0}", Ids)));
                return recList;
            }

            if (eneQueryResults == null)
            {
                return recList;
            }

            ERecList records = eneQueryResults.Navigation.ERecs;
            if (eneQueryResults.Navigation.ERecs == null) { return recList; }
            recList.AddRange(from ERec rec in records
                             select
                                 rec.Properties.Keys.Cast<string>().ToDictionary(Key => Key, Key => rec.Properties[Key].ToString()));

            return recList;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="IdWebsite"></param>
        /// <param name="Id"></param>
        /// <param name="RecordAttributes"></param>
        /// <param name="PipelineType"></param>
        /// <returns></returns>
        public static Dictionary<string, string> GetRecord(int IdWebsite, string Id, List<string> RecordAttributes = null, Pipeline  PipelineType = Pipeline.ActiveListings)
        {
            if(String.IsNullOrEmpty(Id))
            {
                return new Dictionary<string, string>();
            }
            List<Dictionary<string, string>> records = GetRecords(IdWebsite, new List<string> { Id }.ToArray() , RecordAttributes, PipelineType);

            if (records.Count == 0) return new Dictionary<string, string>();
            return records[0];
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="IdWebsite"></param>
        /// <param name="SearchId"></param>
        /// <param name="Term"></param>
        /// <param name="RecordType"></param>
        /// <param name="RecordAttributes"></param>
        /// <returns></returns>
        public static Dictionary<string, string> GetRecord(int IdWebsite, string SearchId, string Term, BusinessLayer.Entities.Enums.RecordType RecordType = BusinessLayer.Entities.Enums.RecordType.Undefined, List<string> RecordAttributes = null, Pipeline PipelineInfo = Pipeline.ActiveListings)
        {
            Dictionary<string, string> result = new Dictionary<string, string>();
            List<Dictionary<string, string>> recList = GetRecordsBySearchTerm(IdWebsite, SearchId, Term, RecordType, RecordAttributes);

            if (recList.Count == 1)
                result = recList[0];
            
            return result;
        }
        #endregion

        #region Expired Listings
        /// <summary>
        /// 
        /// </summary>
        /// <param name="IdWebsite"></param>
        /// <param name="SearchId"></param>
        /// <param name="Term"></param>
        /// <param name="RecordAttributes"></param>
        /// <returns></returns>
        public static List<Dictionary<string, string>> GetExpiredListingsBySearchTerm(
            int IdWebsite, 
            string SearchId, 
            string Term, 
            string IdOffice,            
            string IdAgent,
            out Int64 TotalRecords,
            int loadedDaysAgo, 
            List<string> RecordAttributes = null)
        {
            List<Dictionary<string, string>> recList = new List<Dictionary<string, string>>();
            IdWebsite = OverrideIdWebsite(IdWebsite);
            string eqlMatchSelectedIdAccounts = String.IsNullOrEmpty(IdOffice) ? "" : String.Format(" and ({0})", String.Join(" or ", IdOffice.Split(',').Select(S => String.Format("IdAccount={0}", S)).ToList()));

            TotalRecords = 0;
            ENEQuery eneQuery = new ENEQuery
            {
                NavRecordStructureExpr = "",
                NavDescriptors = new DimValIdList(),
                NavRangeFilters = new RangeFilterList(),
                NavNumERecs = 500

            };
            //that will create a navigation query?
            eneQuery.NavDescriptors.AddDimValueId(0);
            ERecSortKeyList sort = new ERecSortKeyList();
            sort.Add(0, new ERecSortKey("DateLastLoaded", false));
            eneQuery.SetNavActiveSortKeys(sort);

            ERecSearchList erecSearchList = new ERecSearchList ();
            int i = 0;
            if (!String.IsNullOrEmpty(IdAgent))
            {
                erecSearchList.Add(i, new ERecSearch("IdAgent", IdAgent));
                i++;
            }

            if (!String.IsNullOrEmpty(SearchId))
            {
                erecSearchList.Add(i, new ERecSearch(Term, SearchId ));
            }

            if (loadedDaysAgo > 0 )
            {
                DateTime DaysAgo = DateTime.Now.AddDays(loadedDaysAgo * -1);
                double sevenDaysAgoLoaded = DaysAgo.ToUniversalTime().Subtract(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
                eneQuery.NavRangeFilters.Add(0, new RangeFilter(String.Format("DateLastLoaded|LTEQ {0}", Math.Round(sevenDaysAgoLoaded).ToString())));
            }
                
            
            eneQuery.NavRecordStructureExpr = String.Format("collection()/record[IdWebsite={0} {1}]", IdWebsite.ToString(), eqlMatchSelectedIdAccounts);
            eneQuery.NavERecSearches = erecSearchList;
            try
            {
                if (RecordAttributes != null && RecordAttributes.Any())
                {
                    eneQuery.Selection = SetIncludedRecordAttributes(RecordAttributes);
                }
                HttpENEConnection httpEneConnection = SetConnection(IdWebsite, Pipeline.ExpiredListings);
                ENEQueryResults eneQueryResults = httpEneConnection.Query(eneQuery);
                if (eneQueryResults == null)
                {
                    return recList;
                }
                if (!eneQueryResults.ContainsNavigation())
                {
                    return recList;
                }
                if (eneQueryResults.Navigation.ERecs == null) { return recList; }
                ERecList records = eneQueryResults.Navigation.ERecs;
                TotalRecords = eneQueryResults.Navigation.TotalNumERecs;
                recList.AddRange(from ERec rec in records
                                 select
                                     rec.Properties.Keys.Cast<string>().ToDictionary(Key => Key, Key => rec.Properties[Key].ToString()));
                return recList;

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Querying Endeca GetExpiredListingsBySearchTerm {0}{1}", SearchId, Term)));
                return recList;
            }

        }

        #endregion

        #region Offline Listings
        public static IEnumerable< Dictionary< string, string>> GetOfflineListings(int IdWebsite, out Int64 TotalRecords, List<string> RecordAttributes = null)
        {
            IdWebsite = OverrideIdWebsite(IdWebsite);
            List<Dictionary<string, string>> recList = new List<Dictionary<string, string>>();
            TotalRecords = 0;
            ENEQuery eneQuery = new ENEQuery
            {
                NavRecordStructureExpr = String.Format("collection()/record[RecordType=\"L\" and IdClient={0}]", IdWebsite.ToString()),
                NavDescriptors = new DimValIdList(),
                NavNumERecs = 500,

            };
            eneQuery.NavDescriptors.AddDimValueId(0);
            try
            {
                if (RecordAttributes != null && RecordAttributes.Any())
                {
                    eneQuery.Selection = SetIncludedRecordAttributes(RecordAttributes);
                }
                var watch1 = Stopwatch.StartNew();
                HttpENEConnection httpEneConnection = SetConnection(IdWebsite, Pipeline.OfflineListings);
                ENEQueryResults eneQueryResults = httpEneConnection.Query(eneQuery);
                watch1.Stop();
                var elapsedMs1 = watch1.ElapsedMilliseconds;
                if (eneQueryResults == null)
                {
                    return recList;
                }
                if (!eneQueryResults.ContainsNavigation())
                {
                    return recList;
                }
                if (eneQueryResults.Navigation.ERecs == null) { return recList; }
                ERecList records = eneQueryResults.Navigation.ERecs;
                TotalRecords = eneQueryResults.Navigation.TotalNumERecs;

                var watch2 = Stopwatch.StartNew();
                recList.AddRange(from ERec rec in records
                                 select
                                     rec.Properties.Keys.Cast<string>().ToDictionary(Key => Key, Key => rec.Properties[Key].ToString()));
                watch2.Stop();
                var elapsedMs2 = watch2.ElapsedMilliseconds;
                ExceptionLogger.LogException(new CRMException(String.Format("querying endeca - {0}; casting to return result - {1}", elapsedMs1, elapsedMs2)));

                return recList;

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Querying Endeca GetFilteredListings IdWebsite = {0}", IdWebsite)));
                TotalRecords = 0;
                return recList;
            }
        }
        #endregion

        #region Filtered Listings
        public static IEnumerable<Dictionary<string, string>> GetFilteredListings(int IdWebsite, 
            IEnumerable<long> Refinements, 
            string IdOffice,
            string Keyword, 
            string CustomNeighborhood,
            double PriceMin, 
            double PriceMax, 
            double SqFeetMin,
            double SqFeetMax,
            out Int64 TotalRecords, 
            int Bedroom = 0, 
            int BathsFul = 0, 
            List<string> RecordAttributes = null, 
            string CustomFilters = null, 
            bool IncludeRecentSales = false,
            Pipeline PipelineType = Pipeline.ActiveListings, 
            string SearchInterface = null,
            string IdAgent = null,
            bool ShowBrokerListingsOnly = false,
            string Ids = null,
            bool UsePriceLocal = false,
            long NavNumERecs = 500)
           {
            List<Dictionary<string, string>> recList = new List<Dictionary<string, string>>();
            TotalRecords = 0;
            string eqlMatchSelectedIds = "";
            string eqlRecordType = "RecordType=\"L\"";
            //master accounts having 0 as idaccount - should not be passed, there are no listings with IdAccount=0 in endeca       
            string eqlMatchSelectedIdAccounts = String.IsNullOrEmpty(IdOffice) || Convert.ToInt16(IdOffice)== 0 ? "": String.Format(" and ({0})", String.Join(" or ", IdOffice.Split(',').Select(S => String.Format("IdAccount={0}", S)).ToList()));
            string eqlMatchKeyword = "";
            

            if (!String.IsNullOrEmpty(Ids))
            {
                eqlMatchSelectedIds = String.Format(" and endeca:matches(., \"IdSearch\", \"{0}\" , \"any\")", Ids);
            }
            if(IncludeRecentSales)
            {
                eqlRecordType = "RecordType=\"R\"";
            }
            ENEQuery eneQuery = new ENEQuery
            {

                NavRecordStructureExpr = "", //String.Format("collection()/record[{0} and IdClient={1} {2}]", eqlRecordType, OverrideIdWebsite(IdWebsite).ToString(), eqlMatchSelectedIds),
                NavDescriptors = new DimValIdList(),
                NavRangeFilters = new RangeFilterList(),
                NavERecSearches = new ERecSearchList(),
                NavNumERecs = NavNumERecs
            };
            
             
            if (Refinements != null && Refinements.Any())
            {
                foreach (long refinement in Refinements)
                {
                    eneQuery.NavDescriptors.AddDimValueId(refinement);
                }

            }
            eneQuery.NavDescriptors.AddDimValueId(0);

            //max value of the price ?
            int ind = 0;
            if (PriceMax != 999000000 || PriceMin != 0)
            {
                if (PriceMax >= PriceMin) //valid filter values
                {

                    eneQuery.NavRangeFilters.Add(ind,
                        new RangeFilter(String.Format("{0}|BTWN {1} {2}", (UsePriceLocal? "PriceLocal" : "Price"),PriceMin.ToString(),
                                                                               PriceMax.ToString())));
                    ind++;

                }
            }

            if (SqFeetMax != 999000000 || SqFeetMin != 0)
            {
                if (SqFeetMax >= SqFeetMin) //valid filter values
                {

                    eneQuery.NavRangeFilters.Add(ind,
                                                 new RangeFilter(String.Format("SqFeetInterior|BTWN {0} {1}", SqFeetMin.ToString(),
                                                                               SqFeetMax.ToString())));
                    ind++;

                }
            }
            

            if(Bedroom > 0)
            {
                eneQuery.NavRangeFilters.Add(ind,
                                                new RangeFilter(String.Format("Bedroom|GTEQ {0}", Bedroom.ToString())));
                ind++;
            }
            if(BathsFul > 0)
            {
                eneQuery.NavRangeFilters.Add(ind,
                                               new RangeFilter(String.Format("BathsFull|GTEQ {0}", BathsFul.ToString())));
            }
            ERecSearchList erecSearchList = new ERecSearchList();
            int i = 0;
            //let's keep an exact search if search interface is passed
            List<string> si_lookup = new List<string> { "address", "idmls", "keyword" };

            if (!string.IsNullOrEmpty(Keyword))
            {
                if (si_lookup.Contains(SearchInterface))
                {
                    switch (SearchInterface)
                    {
                        case "address":
                            SearchInterface = "SI_AddressFullSearch";
                            break;
                        case "idmls":
                            SearchInterface = "IdMLS";
                            break;
                        case "keyword":
                            SearchInterface = "SI_Keyword";
                            break;
                        default:                            
                            break;
                    }

                    erecSearchList.Add(i, new ERecSearch(SearchInterface, Keyword));
                    i++;
                }else
                {
                    eqlMatchKeyword = String.Format(" and (endeca:matches(., \"SI_AddressFullSearch\", \"{0}\" , \"all\") or endeca:matches(., \"IdMLS\", \"{0}\" , \"all\") or endeca:matches(., \"SI_Keyword\", \"{0}\" , \"all\"))", Keyword);
                }
                              
            }
            /*if (!string.IsNullOrEmpty(IdOffice))
            {
                erecSearchList.Add(i, new ERecSearch("IdAccount", IdOffice));
                i++;
            }*/

            if (!String.IsNullOrEmpty(CustomNeighborhood))
            {
                
                erecSearchList.Add(i, new ERecSearch("AddrNeighborhoodPrimary", CustomNeighborhood));
                i++;                
                
            }

            if(!String.IsNullOrEmpty(IdAgent))
            {
                erecSearchList.Add(i, new ERecSearch("IdAgents", string.Format("{0}-a-{1}", OverrideIdWebsite(IdWebsite).ToString(), IdAgent)));
                i++;
            }

            if (ShowBrokerListingsOnly)
            {
                erecSearchList.Add(i, new ERecSearch("IdBroker", string.Format("{0}-b", OverrideIdWebsite(IdWebsite).ToString())));
            }


            /*if (Ids!=null)
            {
                foreach(string idlisting in Ids)
                {
                    erecSearchList.Add(i, new ERecSearch("IdListing", string.Format("{0}-l-{1}", IdWebsite, idlisting),));
                    i++;
                }
                
            }*/

            eneQuery.NavERecSearches = erecSearchList;
            //last step - custom filters
            eneQuery.NavRecordStructureExpr = String.Format("collection()/record[{0} and IdClient={1} {2} {3} {4}]", eqlRecordType, OverrideIdWebsite(IdWebsite).ToString(), eqlMatchSelectedIds, eqlMatchSelectedIdAccounts, eqlMatchKeyword);
            eneQuery = CustomFilterHelper.SetCustomFiltersToENEQuery(CustomFilters, eneQuery);

            try
            {
                if (RecordAttributes != null && RecordAttributes.Any())
                {
                    eneQuery.Selection = SetIncludedRecordAttributes(RecordAttributes);
                }
                var watch1 = Stopwatch.StartNew();
                HttpENEConnection httpEneConnection = SetConnection(OverrideIdWebsite(IdWebsite), PipelineType);
                ENEQueryResults eneQueryResults = httpEneConnection.Query(eneQuery);
                watch1.Stop();
                var elapsedMs1 = watch1.ElapsedMilliseconds;
                if (eneQueryResults == null)
                {
                    return recList;
                }
                if (!eneQueryResults.ContainsNavigation())
                {
                    return recList;
                }
                if (eneQueryResults.Navigation.ERecs == null) { return recList; }
                ERecList records = eneQueryResults.Navigation.ERecs;
                TotalRecords = eneQueryResults.Navigation.TotalNumERecs;

                var watch2 = Stopwatch.StartNew();
                recList.AddRange(from ERec rec in records
                                 select
                                     rec.Properties.Keys.Cast<string>().ToDictionary(Key => Key, Key => rec.Properties[Key].ToString()));
                watch2.Stop();
                var elapsedMs2 = watch2.ElapsedMilliseconds;
                ExceptionLogger.LogException(new CRMException(String.Format("querying endeca - {0}; casting to return result - {1}", elapsedMs1 , elapsedMs2 )));
                
                return recList;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Querying Endeca GetFilteredListings IdWebsite = {0}", IdWebsite)));
                TotalRecords = 0;
                return recList;
            }
        }
        #endregion

       
        #region Helper Methods
        //used on listing to check isbrokerlisting 
        public static int OverrideIdWebsite(int IdWebsite)
        {
            if (WebsiteOverrideLookup.ContainsKey(IdWebsite))
            {
                return WebsiteOverrideLookup[IdWebsite];
            }

            return IdWebsite;
        }
        private static HttpENEConnection SetConnection(int IdWebsite, Pipeline PipelineType)
        {
            if (PipelinesInfoLookup == null)
            {
                PipelinesInfoLookup = GetPipelinesLookup();
            }

            KeyValuePair<int, List<ConnectionInfo>> websitePipeline = PipelinesInfoLookup.FindAll(A => A.Key == IdWebsite).FirstOrDefault();
            if (websitePipeline.Equals(default(KeyValuePair<int, List<ConnectionInfo>>)))
            {
                ExceptionLogger.LogException(new CRMException(String.Format("EneConnection data is not available for IdWebsite {0}", IdWebsite)));
                return null;
            }
            List<ConnectionInfo> listConnectionInfo = websitePipeline.Value;
            ConnectionInfo connectionInfo = listConnectionInfo.FindAll(C => C.Type == PipelineType).FirstOrDefault();
            if (connectionInfo != null && !String.IsNullOrEmpty(connectionInfo.Host))
            {
                return new HttpENEConnection(connectionInfo.Host, connectionInfo.Port);
            }
            return null;
        }
        private static Dictionary<string, List<KeyValuePair<string, string>>> GetSearchFilters(int IdWebsite, int IdAccount, int IdAccountGroup, IEnumerable<string> Refinements = null, Pipeline PipelineType = Pipeline.ActiveListings )
        {

            Dictionary<string, List<KeyValuePair<string, string>>> filters =
                new Dictionary<string, List<KeyValuePair<string, string>>>();

            //List<Refinement> filters = new List<Refinement>();
            ENEQuery eneQuery = new ENEQuery
            {
                NavRecordStructureExpr = "collection()/record[RecordType=\"L\"]",
                NavDescriptors = new DimValIdList(),
                NavNumERecs = 0,
                NavAllRefinements = true

            };
            //we dont need results we just need refinements for basic listing search of the site listings
            eneQuery.NavDescriptors.AddDimValueId(0);
            ERecSearchList erecSearchList = new ERecSearchList { { 0, new ERecSearch("IdClient", IdWebsite.ToString()) } };
            eneQuery.NavERecSearches = erecSearchList;
            try
            {
                HttpENEConnection httpEneConnection = SetConnection(IdWebsite, PipelineType);
                ENEQueryResults eneQueryResults = httpEneConnection.Query(eneQuery);
                if (eneQueryResults == null)
                {
                    return null;
                }
                if (!eneQueryResults.ContainsNavigation())
                {
                    return null;
                }

                if (eneQueryResults.Navigation.RefinementDimensions == null) { return null; }

                DimensionList dl = eneQueryResults.Navigation.RefinementDimensions;

                foreach (string refinementName in Refinements)
                {
                    List<KeyValuePair<string, string>> refFilter = new List<KeyValuePair<string, string>>();
                    Dimension d = dl.GetDimension(refinementName);
                    
                    if(d!=null)
                    {
                        DimValList dvl = d.Refinements;
                        if(refinementName == "Areas")
                        {
                            refFilter.AddRange(from DimVal dimVal in dvl select new KeyValuePair<string, string>(dimVal.Name.Split(':')[0], String.Format("{0}:{1}", Convert.ToString(dimVal.Id), dimVal.Name.Split(':')[1]) + "|" + dimVal.Name));
                       
                        }else
                        {
                            refFilter.AddRange(from DimVal dimVal in dvl select new KeyValuePair<string, string>(dimVal.Name, Convert.ToString(dimVal.Id) + "|" + dimVal.Name));
                            if(refinementName == "Lot_Acreage")
                                refFilter.Sort((x, y) => 
                                {
                                    string tempx = x.Key.Split(' ')[0];

                                    decimal sizex;
                                    decimal valuex = -1;
                                    if(decimal.TryParse(tempx, out sizex))
                                    {
                                        valuex = sizex;
                                    }else
                                    {
                                        try
                                        {
                                            valuex = decimal.Parse(tempx.Split('/')[0]) / decimal.Parse(tempx.Split('/')[1]);
                                        }catch
                                        {
                                            valuex = -1;
                                        }
                                        
                                    }
                                    string tempy = y.Key.Split(' ')[0];

                                    decimal sizey;
                                    decimal valuey = -1;
                                    if (decimal.TryParse(tempy, out sizey))
                                    {
                                        valuey = sizey;
                                    }
                                    else
                                    {
                                        try
                                        {
                                            valuey = decimal.Parse(tempy.Split('/')[0]) / decimal.Parse(tempy.Split('/')[1]);
                                        }
                                        catch
                                        {
                                            valuey = -1;
                                        }

                                    }
                                    return valuex.CompareTo(valuey);                                   
                                });

                        }
                        filters.Add(refinementName, refFilter);
                    }                   
                }
                
                List<KeyValuePair<string, string>> customFilters = CustomFilterHelper.GetCustomFilters(IdAccount,
                                                                                                       IdAccountGroup);
                if(customFilters.Count>0)
                {
                    filters.Add("Custom Filters", customFilters);
                }

                
                return filters;

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Querying Endeca GetSearchFilters {0}", IdWebsite.ToString())));
                return null;
            }

        }
        private static FieldList SetIncludedRecordAttributes(IEnumerable<string> Attributes)
        {
            FieldList fieldList = new FieldList();
            foreach (string attr in Attributes)
                fieldList.AddField(attr);
            return fieldList;
        }
        private static string GetSuggestEQLExpression(String SearchTerm)
        {
            //const string suggestStub = @"Suggest{0}=""{1}""";
            //the fix added for CLM-4016
            const string suggestStub = @"(endeca:matches(., ""Suggest{0}"", ""{1}"", ""all""))";
            const int maxLength = 5;
            const char space = ' ';

            Int32 suggestIndex = Math.Min(SearchTerm.Length, maxLength);
            String suggestTerm = SearchTerm.Substring(0, suggestIndex);

            //GTSRENO-7241 special case when search term contains two words 
            //first of which is 4 character long - 
            //even though the space is added during data processing Endeca enternally truncates the space

            if (SearchTerm.Length > maxLength - 1 && SearchTerm[maxLength - 1] == space)
            {
                return String.Format(suggestStub, maxLength - 1, suggestTerm.Trim());
            }

            return String.Format(suggestStub, suggestIndex, suggestTerm);
        }
        #endregion
    }


}
