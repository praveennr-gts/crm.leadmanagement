using System;
using System.Configuration;
using System.Threading;

namespace Gabriels.CRM.Common.Utilities
{
	public static class Configuration
	{
		private static readonly Lazy<string> CRMConnectionStringProvider = new Lazy<string>(() => ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString, LazyThreadSafetyMode.ExecutionAndPublication);

		private static readonly Lazy<int> SqlTimeoutProvider = new Lazy<int>(() => int.Parse(ConfigurationManager.AppSettings["SqlTimeout"]), LazyThreadSafetyMode.ExecutionAndPublication);


		public static string CRMConnectionString
		{
			get { return CRMConnectionStringProvider.Value; }
		}

		public static int SqlTimeout
		{
			get { return SqlTimeoutProvider.Value; }
		}
	}
}
