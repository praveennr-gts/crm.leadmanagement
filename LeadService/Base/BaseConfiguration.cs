using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadService
{
    public static class BaseConfiguration
    {
        public static string CRMConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString; }
        }

        private static string _Sites { get; set; }
        public static string Sites { 
            get
            {
                if(String.IsNullOrEmpty(_Sites))
                {
                    _Sites = GetActiveWebsites();
                    return _Sites;
                }
                else
                {
                    return _Sites;
                }
            }   
     
        }
        private static string GetActiveWebsites()
        {
            string result = "";
            try
            {
                SqlDataReader dataReader = DbHelperSQL.ExecuteReader("usp_CRM_GetActiveIdWebsite");
                List<string> arr = new List<string>();
                while (dataReader.Read())
                {
                    arr.Add(dataReader["IdWebSite"].ToString());
                }
                result = "|" + String.Join("|", arr) + "|";
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Application Initialization GetActiveWebsites error", ex));
            }
            return result;

        }

        public static string SmtpHost
        {
            get { return ConfigurationManager.AppSettings["SmtpHost"]; }
        }

        public static string SmtpSenderEmail
        {
            get { return ConfigurationManager.AppSettings["SmtpSenderEmail"]; }
        }

        public static string SmtpPort
        {
            get { return ConfigurationManager.AppSettings["SmtpPort"]; }
        }

        public static string LocalTestEmail
        {
            get { return ConfigurationManager.AppSettings["LocalTestEmail"]; }
        }
    }
}