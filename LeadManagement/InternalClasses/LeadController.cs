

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
                   leads.AddRange(from DataRow record in agentLeads.Tables[0].Rows select new Lead(record, View.Result));
               }

           }
           catch (Exception ex)
           {
               ExceptionLogger.LogException(new CRMException(String.Format("CRM Agent Retrieving Leads for {0} Error ", IdAgent), ex));

           }

           return leads;
          
       }
       public static string Serialize(List<Lead> Leads)
       {
           return new JavaScriptSerializer().Serialize(Leads.ToArray());
       }
    
    }

}