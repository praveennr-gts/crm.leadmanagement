using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Gabriels.CRM.LeadManagement
{
    public static class BaseConfiguration
    {
        public static int ENEPort
        {
            get
            {
                return Convert.ToInt32(ConfigurationManager.AppSettings["endecaPort"]);
            }
        }
        public static string ENEHostName
        {
            get
            {
                return ConfigurationManager.AppSettings["endecaServer"];
            }
        }
        public static string CRMConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString; }
        }
        public static string RENOPersonalizationString
        {
            get { return ConfigurationManager.ConnectionStrings["RENOPersonalizationString"].ConnectionString; }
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
        
    }
}