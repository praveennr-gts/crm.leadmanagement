using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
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
            IdAgent = "180-a-" + ID;
            EndecaUtility.SetConnection(BaseConfiguration.ENEHostName, BaseConfiguration.ENEPort);
            _EneAgent = EndecaUtility.GetRecord(IdAgent);
        }
        public List<Lead> GetAgentLeads()
        {
            List<Lead> leads = new List<Lead>();
            SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdAgent", this.IdAgent)
                                        };
            try
            {
              DataSet agentLeads = DbHelperSQL.RunProcedure("usp_CRM_GetSavedLeads", parameters, "Leads");
              if(agentLeads!=null)
              {
                 leads.AddRange(from DataRow record in agentLeads.Tables[0].Rows select new Lead(record, View.Result));
              }
                
            }
            catch(Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM Agent Retrieving Leads for {0} Error ", this.IdAgent), ex));
             
            }

            return leads;

          } 

           

        }

    }
