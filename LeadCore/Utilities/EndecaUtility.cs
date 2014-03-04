 using System;
 using System.Collections.Generic;
 using System.Configuration;
 using System.Data.SqlClient;
 using System.Linq;
 using Endeca.Navigation;
 using Gabriels.CRM.LeadCore.Exceptions;

namespace Gabriels.CRM.LeadCore.Utilities
{
    public static class EndecaUtility
    {
        #region Private Members
        /// <summary>
        /// Gets the underlying connection's MdexPort
        /// </summary>
        private static int MdexPort { get; set; }

        /// <summary>
        /// Gets the underlying connection's MdexHostName
        /// </summary>
        private static string MdexHostName { get; set; }

        /// <summary>
        /// The underlying HttpENEConnection.
        /// </summary>
        private static HttpENEConnection _httpEneConnection;

       

        /// <summary>
        /// the lookup to get Pipeline info by idwebsite
        /// </summary>
        private static List<KeyValuePair<int, string>> PipelineInfoLookup { get; set; }

        private static Dictionary<int, Dictionary<string, List<KeyValuePair<string, long>>>> RefinementsLookup = new Dictionary<int, Dictionary<string, List<KeyValuePair<string, long>>>>();


        private static List<KeyValuePair<int, string>> GetPipelineLookup()
        {
            List<KeyValuePair<int, string>> lookup = new List<KeyValuePair<int, string>>();
            try
            {
                SqlDataReader dataReader = DbHelperSQL.ExecuteReader("usp_CRM_GetPipelineConnectionString");
                while (dataReader.Read())
                {
                    lookup.Add(new KeyValuePair<int, string>(Convert.ToInt32(dataReader["IdWebSite"]), dataReader["ConnectionString"].ToString()));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("EndecaUtility Initialization GetPipelineLookup error", ex));
            }

            return lookup;
        }
        #endregion

        /// <summary>
        /// Set the underlying connection.
        /// </summary>
        /// <param name="HostName">The MdexHostName</param>
        /// <param name="Port">The MdexPort</param>
        public static void SetConnection(string HostName, int Port)
        {
            MdexPort = Port;
            MdexHostName = HostName;
            _httpEneConnection = new HttpENEConnection(MdexHostName, MdexPort);
        }

        /// <summary>
        /// Set the underlying connection.
        /// </summary>
        /// <param name="IdWebsite">Pass IdWebsite to get Pipeline info</param>
        public static void SetConnection(int IdWebsite)
        {
            if(PipelineInfoLookup == null)
            {
                PipelineInfoLookup = GetPipelineLookup();
            }

            KeyValuePair <int, string> websitePipeline = PipelineInfoLookup.FindAll(A => A.Key == IdWebsite).FirstOrDefault();
            string[] pipelineInfo = websitePipeline.Value.Split(':');
            string host = pipelineInfo[0];
            int port = Convert.ToInt32(pipelineInfo[1]);
            SetConnection(host, port);
        }

        /// <summary>
        /// used to get the list of enerecords as Dictionary from Endeca
        /// </summary>
        /// <param name="Ids"></param>
        /// <param name="RecordAttributes"></param>
        /// <returns></returns>
        public static List<Dictionary<string, string>> GetRecords(List<string> Ids, List<string> RecordAttributes = null)
        {
            List<Dictionary<string, string>> recList = new List<Dictionary<string, string>>();
            if (Ids.Count == 0)
            {
                return recList;
            }
            string erecsIds = String.Join(" ", Ids.ToArray());
            return GetRecords(erecsIds,  RecordAttributes);
        }
        public static Dictionary<string, List<KeyValuePair<string, long>>> GetWebsiteFilters(int IdWebsite, IEnumerable<string> Refinements)
        {
            if (!RefinementsLookup.ContainsKey(IdWebsite) || RefinementsLookup[IdWebsite] == null)
            {
                Dictionary<string, List<KeyValuePair<string, long>>> filters = GetSearchFilters(IdWebsite, Refinements);
                if(filters!=null)
                {
                    RefinementsLookup.Add(IdWebsite, filters);
                    
                }
                
            }
            return RefinementsLookup[IdWebsite];
            
        }

        public static Dictionary<string, List<KeyValuePair<string, long>>> GetSearchFilters(int IdWebsite, IEnumerable<string> Refinements)
        {


            Dictionary<string, List<KeyValuePair<string, long>>> filters =
                new Dictionary<string, List<KeyValuePair<string, long>>>();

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
                ENEQueryResults eneQueryResults = _httpEneConnection.Query(eneQuery);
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
                
                foreach(string refinementName in Refinements )
                {
                     List<KeyValuePair<string, long>> refFilter = new List<KeyValuePair<string, long>>();
                     Dimension d = dl.GetDimension(refinementName);
                     DimValList dvl = d.Refinements;
                     refFilter.AddRange(from DimVal dimVal in dvl select new KeyValuePair<string, long>(dimVal.Name, dimVal.Id));
                     filters.Add(refinementName, refFilter);
                   
                }

                return filters; 

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Querying Endeca GetSearchFilters {0}",IdWebsite.ToString())));
                return null;
            }

        }

        /// <summary>
        /// used to get the list of enerecords as Dictionary from Endeca
        /// </summary>
        /// <param name="ErecsIds">space separated list of strings</param>
        /// <param name="RecordAttributes"> </param>
        /// <returns></returns>
        public static List<Dictionary<string, string>> GetRecords(string ErecsIds, List<string> RecordAttributes = null)
        {
            // TODO: lets think of property list that we are not bringing heavy data
            List<Dictionary<string, string>> recList = new List<Dictionary<string, string>>();
            ENEQuery eneQuery = new ENEQuery {ERecs = new ERecIdList(ErecsIds)};
            ENEQueryResults eneQueryResults;
            try
            {
                if(RecordAttributes!=null && RecordAttributes.Any())
                {
                    eneQuery.Selection = SetIncludedRecordAttributes(RecordAttributes);
                }
                eneQueryResults = _httpEneConnection.Query(eneQuery);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Querying Endeca {0}", ErecsIds)));
                return recList;
            }

            if (eneQueryResults == null)
            {
                return recList;
            }

            ERecList records = eneQueryResults.ERecs;
            if (eneQueryResults.ERecs == null) { return recList; }
            recList.AddRange(from ERec rec in records
                             select
                                 rec.Properties.Keys.Cast<string>().ToDictionary(Key => Key, Key => rec.Properties[Key].ToString()));

            return recList;
        }



        /// <summary>
        /// used to get a Dictionary Record from Endeca
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="RecordAttributes"></param>
        /// <returns></returns>
        public static Dictionary<string, string> GetRecord(string Id, List<string> RecordAttributes = null)
        {
            if(String.IsNullOrEmpty(Id))
            {
                return new Dictionary<string, string>();
            }
            List<Dictionary<string, string>> records = GetRecords(Id, RecordAttributes);

            if (records.Count == 0) return new Dictionary<string, string>();
            return records[0];
        }

        /// <summary>
        /// used to return the record if the search uniquely defines the result
        /// </summary>
        /// <param name="SearchId"></param>
        /// <param name="Term"></param>
        /// <param name="RecordType"></param>
        /// <param name="RecordAttributes"></param>
        /// <returns></returns>
        public static Dictionary<string, string> GetRecord(string SearchId, string Term, RecordType RecordType = RecordType.Undefined, List<string> RecordAttributes = null)
        {
            List<Dictionary<string, string>> recList = GetRecordsBySearchTerm(SearchId, Term, RecordType,
                                                                              RecordAttributes);
            if(recList.Count == 1)
            {
                return recList[0];
            }
            return new Dictionary<string, string>();
        }
        private static IEnumerable<Dictionary<string, string>> GetFilteredListings(string SearchId, string Term, IEnumerable<long> Refinements, string Keyword, double PriceMin, double PriceMax, List<string> RecordAttributes = null)
        {

            List<Dictionary<string, string>> recList = new List<Dictionary<string, string>>();
            if (String.IsNullOrEmpty(SearchId))
            {
                return recList;
            }
            ENEQuery eneQuery = new ENEQuery
            {
                NavRecordStructureExpr = "collection()/record[RecordType=\"L\"]",
                NavDescriptors = new DimValIdList(),
                NavRangeFilters = new RangeFilterList() ,
                NavNumERecs = 5000
            };
            //that will create a navigation query?
            if(Refinements != null && Refinements.Any())
            {
                foreach(long refinement in Refinements)
                {
                    eneQuery.NavDescriptors.AddDimValueId(refinement);
                }
                
            }
            eneQuery.NavDescriptors.AddDimValueId(0);
            
            //max value of the price ?
            if (PriceMax != 999000000 || PriceMin!=0 )
            {
                if (PriceMax > PriceMin) //valid filter values
                {

                    eneQuery.NavRangeFilters.Add(0,
                                                 new RangeFilter(String.Format("Price|BTWN {0} {1}", PriceMin.ToString(),
                                                                               PriceMax.ToString())));


                }
            }
            
            ERecSearchList erecSearchList = new ERecSearchList { { 0, new ERecSearch(Term, SearchId) } };
            if (!string.IsNullOrEmpty(Keyword))
            {
                erecSearchList.Add(1, new ERecSearch("SI_AddrSearch", Keyword));
            }
            eneQuery.NavERecSearches = erecSearchList;
            try
            {
                if (RecordAttributes != null && RecordAttributes.Any())
                {
                    eneQuery.Selection = SetIncludedRecordAttributes(RecordAttributes);
                }
                ENEQueryResults eneQueryResults = _httpEneConnection.Query(eneQuery);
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
                ExceptionLogger.LogException(new CRMException(String.Format("Querying Endeca GetFilteredListings {0}{1}", SearchId, Term)));
                return recList;
            }
        }
        public static IEnumerable<Dictionary<string, string>> GetBrokerFilteredListings(string BrokerId, IEnumerable<long> Refinements, string Keyword, double PriceMin, double PriceMax, List<string> RecordAttributes = null)
        {
            return GetFilteredListings(BrokerId, "IdBroker", Refinements, Keyword, PriceMin, PriceMax, RecordAttributes);
        }

        public static IEnumerable<Dictionary< string, string>> GetAgentFilteredListings(string AgentId, IEnumerable<long> Refinements, string Keyword, double PriceMin, double PriceMax, List<string> RecordAttributes = null)
        {
            return GetFilteredListings(AgentId, "IdAgents", Refinements, Keyword, PriceMin, PriceMax, RecordAttributes);
        }

        /// <summary>
        /// Used to get record/records by search term
        /// </summary>
        /// <param name="SearchId"></param>
        /// <param name="Term"></param>
        /// <param name="RecordType"></param>
        /// <param name="RecordAttributes"></param>
        /// <returns></returns>
        public static List<Dictionary<string, string>> GetRecordsBySearchTerm(string SearchId, string Term, RecordType RecordType = RecordType.Undefined, List<string> RecordAttributes = null)
        {
            List<Dictionary<string, string>> recList = new List<Dictionary<string, string>>();
            if (String.IsNullOrEmpty(SearchId))
            {
                return recList;
            }
            string type = "";
            switch (RecordType)
            {
                case RecordType.Listing :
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
                NavRecordStructureExpr = (!string.IsNullOrEmpty(type))? String.Format("collection()/record[RecordType=\"{0}\"]", type):"",
                NavDescriptors = new DimValIdList(),
                NavRangeFilters = new RangeFilterList(),
                NavNumERecs = 5000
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
                ENEQueryResults eneQueryResults = _httpEneConnection.Query(eneQuery);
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

        /// <summary>
        /// used to get all active listings from endeca by AgentId
        /// </summary>
        /// <param name="AgentId">Agent Id</param>
        /// <param name="RecordAttributes">optional RecordAttributes</param>
        /// <returns></returns>
        public static List<Dictionary<string, string>> GetAgentActiveListings(string AgentId, List<string> RecordAttributes = null)
        {
            return GetRecordsBySearchTerm(AgentId, "IdAgents", RecordType.Listing, RecordAttributes);
        }
        /// <summary>
        /// uset to get all active listings from endeca by id broker
        /// </summary>
        /// <param name="BrokerId"></param>
        /// <param name="RecordAttributes"></param>
        /// <returns></returns>
        public static List<Dictionary<string, string>> GetBrokerActiveListings(string BrokerId, List<string> RecordAttributes = null)
        {
            return GetRecordsBySearchTerm(BrokerId, "IdBroker", RecordType.Listing, RecordAttributes);
        }
        /// <summary>
        /// Gets the list of agents for Broker
        /// </summary>
        /// <param name="BrokerId"></param>
        /// <param name="RecordAttributes"></param>
        /// <returns></returns>
        public static List<Dictionary<string, string>> GetBrokerAgents(string BrokerId, List<string> RecordAttributes = null)
        {
            return GetRecordsBySearchTerm(BrokerId, "IdBroker", RecordType.Agent, RecordAttributes);
        }
        private static FieldList SetIncludedRecordAttributes(IEnumerable<string> Attributes)
        {
            FieldList fieldList = new FieldList();
            foreach (string attr in Attributes)
                fieldList.AddField(attr);
            return fieldList;
        }
        
    }


}
