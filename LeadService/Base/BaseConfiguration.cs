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

        public static string Sites { get; set; }
    }
}