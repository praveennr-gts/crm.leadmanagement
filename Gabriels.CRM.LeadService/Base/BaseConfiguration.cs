using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadService.Base
{
	public static class BaseConfiguration
	{
		public static string CRMConnectionString
		{
			get { return ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString; }
		}

		private static IList<string> _Sites { get; set; }
		public static IList<string> Sites
		{
			get
			{
				if (_Sites == null)
				{
					_Sites = GetActiveWebsites();
				}

				return _Sites;
			}
		}
		private static IList<string> GetActiveWebsites() // TODO MOVE to a DAL layer
		{
			List<string> arr = new List<string>();

			try
			{
				SqlDataReader dataReader = DbHelperSQL.ExecuteReader("usp_CRM_GetActiveIdWebsite");
				while (dataReader.Read())
				{
					arr.Add(dataReader["IdWebSite"].ToString());
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("Application Initialization GetActiveWebsites error", ex));
			}

			return arr;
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

		public static string ErrorInfoEmail
		{
			get { return ConfigurationManager.AppSettings["ErrorInfoEmail"]; }
		}
	}
}