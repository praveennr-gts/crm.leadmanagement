 using System;
 using System.Collections.Generic;
 using System.Configuration;
 using System.Data;
 using System.Data.SqlClient;
 using System.Diagnostics;
 using System.Linq;
 using Endeca.Navigation;
 using Gabriels.CRM.LeadCore.Exceptions;

namespace Gabriels.CRM.LeadCore.Utilities
{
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

        private static Dictionary<int, Dictionary<string, List<KeyValuePair<string, string>>>> RefinementsLookup = new Dictionary<int, Dictionary<string, List<KeyValuePair<string, string>>>>();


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
        /// <param name="IdWebsite">Pass IdWebsite to get Pipeline info</param>
        public static void SetConnection(int IdWebsite)
        {
            if(PipelineInfoLookup == null)
            {
                PipelineInfoLookup = GetPipelineLookup();
            }

            KeyValuePair <int, string> websitePipeline = PipelineInfoLookup.FindAll(A => A.Key == IdWebsite).FirstOrDefault();
            if(websitePipeline.Equals(default(KeyValuePair<int, string>)))
            {
                ExceptionLogger.LogException(new CRMException(String.Format("EneConnection data is not available for IdWebsite {0}", IdWebsite)));
                return;
            }
            string[] pipelineInfo = websitePipeline.Value.Split(':');
            string host = pipelineInfo[0];
            int port = Convert.ToInt32(pipelineInfo[1]);
            SetConnection(host, port);
           
        }
        /// <summary>
        /// Set the offline listings  connection.
        /// </summary>
        /// <param name="host">offline host - see config file</param>
        /// <param name="port">offline port - see config file</param>
       
        public static void SetOfflineListingsConnection(string host, int port)
        {
            SetConnection(host, port);

        }
        /// <summary>
        /// queries DX for regions
        /// </summary>
        /// <param name="Term"> Searched Term passed from ajax</param>
        /// <param name="Levels"> List of searched levels - as state, city, neighboorhood, etc </param>
        /// <param name="CountryRegionId">The addrcountry of login user endeca record </param>
        /// <param name="Language"> </param>
        public static List<KeyValuePair<string, string>> GetSuggestList(string Term, IEnumerable<int> Levels, string CountryRegionId, string Language = "ENG")
        {
            List<KeyValuePair<string, string>> recList = new List<KeyValuePair<string, string>>();
            string eqlLevels = String.Format("({0})",
                                             String.Join(" or ",
                                                         Levels.Select(Level => String.Format("Level={0}", Level)).
                                                             ToArray()));
            string eqlLanguage = String.Format("(Language = \"{0}\")", Language.ToUpper());
            string eqlMatchesTerm = String.Format("(endeca:matches(., \"SuggestFull\", \"{0}*\", \"all\"))",
                                                  Term.ToUpper().Replace(" ", "-"));
            
            //just in case we will want to start from begining...
            string eqlMatchesForExactBeg = GetSuggestEQLExpression(Term.ToUpper());
            string eqlLimitByCountry = String.Format("(IdRegionCountry = \"{0}\")", CountryRegionId);
            string eqlExpression = String.Format("collection()/record[{0} and {1} and {2} and {3} and {4}]", eqlLevels,
                                                 eqlLanguage, eqlMatchesTerm, eqlMatchesForExactBeg, eqlLimitByCountry);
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
            IEnumerable<string> refinements = new List<string>
                                                  {
                                                      "Property Type",
                                                      "Channel",
                                                      "LifeStyle",
                                                      "Open House",
                                                      "DataSourceType"
                                                  };
            if (!RefinementsLookup.ContainsKey(IdWebsite) || RefinementsLookup[IdWebsite] == null)
            {
                Dictionary<string, List<KeyValuePair<string, string>>> filters = GetSearchFilters(IdWebsite, IdAccount, IdAccountGroup, refinements);
                if(filters!=null)
                {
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
                NavRecordStructureExpr = (!string.IsNullOrEmpty(type)) ? String.Format("collection()/record[RecordType=\"{0}\"]", type) : "",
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
        /// Gets the list of agents for Broker
        /// </summary>
        /// <param name="BrokerId">Endeca Broker Id</param>
        /// <param name="RecordAttributes">Endeca record properties</param>
        /// <returns></returns> 
        public static IEnumerable<Dictionary<string, string>> GetBrokerAgents(string BrokerId, List<string> RecordAttributes = null)
        {
            return GetRecordsBySearchTerm(BrokerId, "IdBroker", RecordType.Agent, RecordAttributes);
        }


        /// <summary>
        /// Gets the list of agents for Website
        /// </summary>
        /// <param name="IdWebsite">Endeca Broker Id</param>
        /// <param name="RecordAttributes">Endeca record properties</param>
        /// <returns></returns> 
        public static IEnumerable<Dictionary<string, string>> GetWebsiteAgents(string IdWebsite, List<string> RecordAttributes = null)
        {
            return GetRecordsBySearchTerm(IdWebsite, "Client", RecordType.Agent, RecordAttributes);
        }

        #region GetRecord and GetRecords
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
            return GetRecords(erecsIds, RecordAttributes);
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
            Dictionary<string, string> result = new Dictionary<string, string>();
            List<Dictionary<string, string>> recList = GetRecordsBySearchTerm(SearchId, Term, RecordType, RecordAttributes);

            if (recList.Count == 1)
                result = recList[0];
            
            return result;
        }
        #endregion
        #region Offline Listings

        public static List<Dictionary<string, string>> GetOfflineListingsBySearchTerm(string SearchId, string Term, string IdWebsite, List<string> RecordAttributes = null)
        {
            List<Dictionary<string, string>> recList = new List<Dictionary<string, string>>();
            if (String.IsNullOrEmpty(SearchId))
            {
                return recList;
            }
           
            

            ENEQuery eneQuery = new ENEQuery
            {
                NavDescriptors = new DimValIdList(),
                NavNumERecs = 500
            };
            //that will create a navigation query?
            eneQuery.NavDescriptors.AddDimValueId(0);

            ERecSearchList erecSearchList = new ERecSearchList { { 0, new ERecSearch(Term, SearchId) }, { 1, new ERecSearch("IdWebsite", IdWebsite) } };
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
                ExceptionLogger.LogException(new CRMException(String.Format("Querying Endeca GetOfflineListingsBySearchTerm {0}{1}", SearchId, Term)));
                return recList;
            }

        }

        #endregion
        #region Filtered Listings
        public static IEnumerable<Dictionary<string, string>> GetFilteredListings(int IdWebsite, IEnumerable<long> Refinements, string Keyword, double PriceMin, double PriceMax, out Int64 TotalRecords, int Bedroom = 0, int BathsFul = 0, List<string> RecordAttributes = null, string CustomFilters = null)
        {
            List<Dictionary<string, string>> recList = new List<Dictionary<string, string>>();
            TotalRecords = 0;
            ENEQuery eneQuery = new ENEQuery
            {
                NavRecordStructureExpr = String.Format("collection()/record[RecordType=\"L\" and IdClient={0}]", IdWebsite.ToString()),
                NavDescriptors = new DimValIdList(),
                NavRangeFilters = new RangeFilterList(),
                NavERecSearches = new ERecSearchList(),
                NavNumERecs = 500,
                
            };
            //that will create a navigation query?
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
                if (PriceMax > PriceMin) //valid filter values
                {

                    eneQuery.NavRangeFilters.Add(ind,
                                                 new RangeFilter(String.Format("Price|BTWN {0} {1}", PriceMin.ToString(),
                                                                               PriceMax.ToString())));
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

            if (!string.IsNullOrEmpty(Keyword))
            {
                ERecSearchList erecSearchList = new ERecSearchList { { 0, new ERecSearch("SI_AddrSearch", Keyword) } };
                
                eneQuery.NavERecSearches = erecSearchList;
            }


            //last step - custom filters
            eneQuery = CustomFilterHelper.SetCustomFiltersToENEQuery(CustomFilters, eneQuery);

            try
            {
                if (RecordAttributes != null && RecordAttributes.Any())
                {
                    eneQuery.Selection = SetIncludedRecordAttributes(RecordAttributes);
                }
                var watch1 = Stopwatch.StartNew();
                ENEQueryResults eneQueryResults = _httpEneConnection.Query(eneQuery);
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

        #region Active Listings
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
        #endregion
       


        #region Helper Methods
        public static void SetConnection(string HostName, int Port)
        {
            MdexPort = Port;
            MdexHostName = HostName;
            _httpEneConnection = new HttpENEConnection(MdexHostName, MdexPort);
        }
        private static Dictionary<string, List<KeyValuePair<string, string>>> GetSearchFilters(int IdWebsite, int IdAccount, int IdAccountGroup, IEnumerable<string> Refinements)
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

                foreach (string refinementName in Refinements)
                {
                    List<KeyValuePair<string, string>> refFilter = new List<KeyValuePair<string, string>>();
                    Dimension d = dl.GetDimension(refinementName);
                    
                    if(d!=null)
                    {
                        DimValList dvl = d.Refinements;
                        refFilter.AddRange(from DimVal dimVal in dvl select new KeyValuePair<string, string>(dimVal.Name, Convert.ToString(dimVal.Id) + "|" + dimVal.Name));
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
            const string suggestStub = @"Suggest{0}=""{1}""";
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
