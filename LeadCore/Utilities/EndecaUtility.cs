 using System;
 using System.Collections.Generic;
 using System.Configuration;
 using System.Linq;
 using Endeca.Navigation;
 using Gabriels.CRM.LeadCore.Exceptions;

namespace Gabriels.CRM.LeadCore.Utilities
{
    public static class EndecaUtility
    {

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
        public static Dictionary<string, string> GetRecordBySearchTerm(string SearchId, string Term, RecordType RecordType = RecordType.Undefined, List<string> RecordAttributes = null)
        {
            List<Dictionary<string, string>> recList = GetRecordsBySearchTerm(SearchId, Term, RecordType,
                                                                              RecordAttributes);
            if(recList.Count == 1)
            {
                return recList[0];
            }
            return new Dictionary<string, string>();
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
            List<Dictionary<string, string>> recList = new List<Dictionary<string, string>>();
            if (String.IsNullOrEmpty(AgentId))
            {
                return new List<Dictionary<string, string>>();
            }
            
            ENEQuery eneQuery = new ENEQuery
                                    {
                                        NavRecordStructureExpr = "collection()/record[RecordType=\"L\"]",
                                        NavDescriptors = new DimValIdList(),
                                        NavNumERecs = 5000
                                    };
            //that will create a navigation query?
            eneQuery.NavDescriptors.AddDimValueId(0);
            ERecSearchList erecSearchList = new ERecSearchList {{0, new ERecSearch("IdAgents", AgentId)}};
            eneQuery.NavERecSearches = erecSearchList;
            try
            {
                if(RecordAttributes!=null && RecordAttributes.Any())
                {
                    eneQuery.Selection = SetIncludedRecordAttributes(RecordAttributes);
                }
                ENEQueryResults eneQueryResults = _httpEneConnection.Query(eneQuery);
                if (eneQueryResults == null)
                {
                    return recList;
                }
                if(!eneQueryResults.ContainsNavigation())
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
                ExceptionLogger.LogException(new CRMException(String.Format("Querying Endeca GetAgentActiveListings {0}", AgentId)));
                return recList;
            }
            
        }
        /// <summary>
        /// Gets the list of agents for Broker
        /// </summary>
        /// <param name="BrokerId"></param>
        /// <param name="RecordAttributes"></param>
        /// <returns></returns>
        public static List<Dictionary<string, string>> GetBrokerAgents(string BrokerId, List<string> RecordAttributes = null)
        {
            List<Dictionary<string, string>> recList = new List<Dictionary<string, string>>();
            if (String.IsNullOrEmpty(BrokerId))
            {
                return new List<Dictionary<string, string>>();
            }
            ENEQuery eneQuery = new ENEQuery { NavRecordStructureExpr = "collection()/record[RecordType=\"A\"]" ,
                                       NavDescriptors = new DimValIdList(),
                                       NavNumERecs = 5000};
            eneQuery.NavDescriptors.AddDimValueId(0);
            ERecSearchList erecSearchList = new ERecSearchList { { 0, new ERecSearch("IdBroker", BrokerId) } };
            eneQuery.NavERecSearches = erecSearchList;
            
            if(RecordAttributes!=null && RecordAttributes.Any())
            {
                eneQuery.Selection = SetIncludedRecordAttributes(RecordAttributes);
            }
            try
            {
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
                ExceptionLogger.LogException(new CRMException(String.Format("Querying Endeca GetBrokerAgents {0}", BrokerId)));
                return recList;
            }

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
