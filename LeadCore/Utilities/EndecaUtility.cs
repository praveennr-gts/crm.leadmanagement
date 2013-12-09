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
        /// <returns></returns>
        public static List<Dictionary<string, string>> GetRecords (List<string> Ids )
        {
            List<Dictionary<string, string>> recList = new List<Dictionary<string, string>>();
            if (Ids.Count == 0)
            {
                return recList;
            }

            string erecsIds = String.Join(" ", Ids.ToArray());
            return GetRecords(erecsIds);
        }

        /// <summary>
        /// used to get the list of enerecords as Dictionary from Endeca
        /// </summary>
        /// <param name="erecsIds">space separated list of strings</param>
        /// <returns></returns>
        public static List<Dictionary<string, string>> GetRecords(string erecsIds)
        {
            // TODO: lets think of property list that we are not bringing heavy data
            List<Dictionary<string, string>> recList = new List<Dictionary<string, string>>();
            ENEQuery eneQuery = new ENEQuery {ERecs = new ERecIdList(erecsIds)};
            ENEQueryResults eneQueryResults;
            try
            {
                eneQueryResults = _httpEneConnection.Query(eneQuery);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Querying Endeca {0}", erecsIds)));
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
        /// <returns></returns>
        public static Dictionary<string, string> GetRecord (string Id)
        {
            if(String.IsNullOrEmpty(Id))
            {
                return new Dictionary<string, string>();
            }
            List<Dictionary<string, string>> records = GetRecords(Id);

            if (records.Count == 0) return new Dictionary<string, string>();
            return records[0];
        }
        
    }


}
