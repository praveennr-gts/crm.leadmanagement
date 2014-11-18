using System;
using System.Configuration;


namespace Gabriels.CRM.LeadManagement
{
    public static class BaseConfiguration
    {
        public static string CRMConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString; }
        }
        public static string SmtpHost
        {
            get { return ConfigurationManager.AppSettings["SmtpHost"]; }
        }

        public static string SmtpSenderEmail
        {
            get { return ConfigurationManager.AppSettings["SmtpSenderEmail"]; }
        }
        public static string GTSSupportEmail
        {
            get { return ConfigurationManager.AppSettings["GTSSupportEmail"]; }
        }

        public static string OfflineListingsEneHost
        {
            get { return ConfigurationManager.AppSettings["OfflineListingsEneHost"]; }
        }
        public static int OfflineListingsEnePort
        {
            get { return Convert.ToInt32(ConfigurationManager.AppSettings["OfflineListingsEnePort"]); }
        }
        public static string SmtpPort
        {
            get { return ConfigurationManager.AppSettings["SmtpPort"]; }
        }

        public static string LocalTestEmail
        {
            get { return ConfigurationManager.AppSettings["LocalTestEmail"]; }
        }

        public static string Version
        {
            get { return ConfigurationManager.AppSettings["Version"]; }
        }

       
    }
}