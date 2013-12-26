

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Script.Serialization;
using System.Xml.Serialization;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadManagement
{
    public static class LeadController
    {
       public static List<Lead> GetLeadsByAgentId(string IdAgent, int IdAccountGroup)
       {

           List<Lead> leads = new List<Lead>();
           SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdAgent", IdAgent),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup)
                                           };
           try
           {
               DataSet agentLeads = DbHelperSQL.RunProcedure("usp_CRM_GetSavedLeads", parameters, "Leads");
               if (agentLeads != null)
               {
                   leads.AddRange(from DataRow record in agentLeads.Tables[0].Rows select new Lead(record));
               }

           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("CRM Agent Retrieving Leads for {0} Error ", IdAgent), ex));

           }

           return leads;
          
       }

       public static List<Lead> GetLeadsByBrokerId(string IdBroker, int IdAccountGroup)
       {

           List<Lead> leads = new List<Lead>();
           SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdBroker", IdBroker),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup)
                                           };
           try
           {
               DataSet agentLeads = DbHelperSQL.RunProcedure("usp_CRM_GetSavedLeads", parameters, "Leads");
               if (agentLeads != null)
               {
                   leads.AddRange(from DataRow record in agentLeads.Tables[0].Rows select new Lead(record));
               }

           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("CRM Agent Retrieving Leads for {0} Error ", IdBroker), ex));

           }

           return leads;

       }
       public static Lead GetLead(int LeadId)
        {
            //get the lead by idlead
            //set it and call get savedentries for searches and listings
           
           SqlParameter[] parameters = new SqlParameter[]
                                        {
                                            new SqlParameter("@IdLead", LeadId)
                                        };
            try
            {
                DataSet leadset = DbHelperSQL.RunProcedure("usp_CRM_GetSavedLeadById", parameters,"Lead");
                if(leadset.Tables.Count>0)
                {
                    DataRowCollection rows = leadset.Tables[0].Rows;
                    //the id is unique identifier we should have one lead
                    if(rows.Count > 0)
                    {
                        DataRow record = rows[0];
                        return new Lead(record);
                        
                    }
                }
            }
            catch(Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM Lead {0}", LeadId), ex));
            }
            return new Lead();
        }

       public static string Serialize(List<Lead> Leads)
       {
           return new JavaScriptSerializer().Serialize(Leads.ToArray());
       }
       public static string Serialize(Lead lead)
       {
           return new JavaScriptSerializer().Serialize(new Lead[]{lead});
       }
    
    }

}