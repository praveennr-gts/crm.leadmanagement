using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadCore.Exceptions;


namespace Gabriels.CRM.LeadManagement
{
    public class Agent
    {
       public string IdAgent { get; set; }

        /// <summary>
        /// calls Endeca and checks if Agent exists in Endeca
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public bool Exists()
        {
          return _EneAgent.Count > 0;
        }

        /// <summary>
        /// 
        /// </summary>
        public String AgentName {
            get { return Convert.ToString(_EneAgent["Agent1Name"]); }   
        }

        private Dictionary<string, string> _EneAgent { get; set; }

        
        public Agent(string ID)
        {
            IdAgent = ID;
            EndecaUtility.SetConnection(BaseConfiguration.ENEHostName, BaseConfiguration.ENEPort);
            _EneAgent =  EndecaUtility.GetRecord(ID);
        }
        public List<Lead> GetAgentLeads()
        {
            List<Lead> leads = new List<Lead>();
            var connection = new SqlConnection(BaseConfiguration.CRMConnectionString);
            var command = new SqlCommand
            {
                CommandText = "usp_CRM_GetSavedLeads",
                CommandType = CommandType.StoredProcedure,
                Connection = connection
            };

            command.Parameters.Add("@IdAgent", SqlDbType.NVarChar).Value = this.IdAgent;

            SqlDataReader reader = null;
            //serializing the command for quick test in sql 
            //maybe comment it out later
            string parameters = "";
                foreach(SqlParameter p in command.Parameters)
                {
                    parameters += String.Format("{0}='{1}', ", p.ParameterName, p.Value);
                }
                string storedProcTextForTesting = string.Format("{0} {1}", command.CommandText, parameters);

            try
            {
                connection.Open();
                reader = command.ExecuteReader();
            
                while (reader.Read())
                {
                    Dictionary<string, object> record = new Dictionary<string, object>();
                    for(int col = 0; col < reader.FieldCount; col++)
                    {
                        record[reader.GetName(col)] = Convert.IsDBNull(reader[reader.GetName(col)])
                                                          ? ""
                                                          : reader[reader.GetName(col)];

                    }
                    
                    //we need to add 2 constructors and maybe define lead view so that 
                    //we can pass the lead view as results, details, etc...

                    leads.Add(new Lead(record, View.Result ));
                }

            }
            catch (Exception ex)
            {

                ExceptionLogger.LogException(new CRMException("Trying to open connection and execute usp_CRM_GetSavedLeads[" + storedProcTextForTesting + "]", ex));
            }
            finally
            {
                command.Dispose();
                connection.Close();
                if (reader != null)
                {
                    reader.Close();
                }
            }
            return leads;

        }

    }
}