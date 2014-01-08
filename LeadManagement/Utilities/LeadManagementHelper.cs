using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Gabriels.CRM.LeadCore.Utilities;
using System.Data;
using System.Data.SqlClient;
using System.Web.Script.Serialization;

namespace Gabriels.CRM.LeadManagement
{
    public class Website
    {
        public int IdWebsite;
        public string WebsiteUrl;
    }

    public static class LeadManagementHelper
    {
        public static Dictionary<int,string> GetActiveAccountGroups()
        {
            Dictionary<int, string> dict = new Dictionary<int, string>();
            DataSet ds = DbHelperSQL.Query("SELECT IdAccountGroup, Description FROM dbo.Cache_AccountGroup");

            foreach (DataRow row in ds.Tables[0].Rows)
                dict.Add(int.Parse(row["IdAccountGroup"].ToString()), row["Description"].ToString());

            return dict;
        }

        public static Website GetAccountWebsite(int idAccountGroup, int idAccount)
        {
            Website result = null;

            SqlParameter[] parameters = new SqlParameter[]{
                new SqlParameter("@IdAccountGroup", idAccountGroup),
                new SqlParameter("@IdAccount", idAccount)
            };

            DataSet ds = DbHelperSQL.RunProcedure("usp_CRM_GetAccountWebsite", parameters, "Website");

            if (ds.Tables[0].Rows.Count > 0)
            {
                DataRow row = ds.Tables[0].Rows[0];
                result = new Website()
                {
                    IdWebsite = int.Parse(row["IdWebsite"].ToString()),
                    WebsiteUrl = row["WebsiteUrl"].ToString()
                };
            }

            return result;            
        }

        public static KeyValuePair<string, string> AgentLookupById(List<KeyValuePair<string, string>> AgentLookup, string IdAgent)
        {
            return AgentLookup.FindAll(A => A.Key == IdAgent).FirstOrDefault();
        }
        public static KeyValuePair<string, string> AgentLookupByName(List<KeyValuePair<string, string>> AgentLookup, string AgentName)
        {
            return AgentLookup.FindAll(A => A.Value.ToLower() == AgentName.ToLower()).FirstOrDefault(); // or should I say contains
        }

        public static string Serialize(Object obj)
        {
            return new JavaScriptSerializer().Serialize(obj);
        }
        public static object Deserialize(string JsonString, Type ObjectType)
        {
            return new JavaScriptSerializer().Deserialize(JsonString, ObjectType);
        }
       
    }
}