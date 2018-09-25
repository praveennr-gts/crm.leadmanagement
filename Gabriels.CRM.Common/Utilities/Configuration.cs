using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading;

namespace Gabriels.CRM.Common.Utilities
{
	public static class Config
	{
		private static readonly Lazy<Dictionary<int, int>> WebsiteOverrideLookup = new Lazy<Dictionary<int, int>>(() => new Dictionary<int, int>
		{
			{ 288, 561 },
			{ 398, 561 }
		});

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

		public static IReadOnlyDictionary<int, int> WebsiteOverrides
		{
			get { return WebsiteOverrideLookup.Value; }
		}

		public static int GetOverrideIdWebsite(int idWebsite)
		{
			return WebsiteOverrides.ContainsKey(idWebsite) ? WebsiteOverrides[idWebsite] : idWebsite;
		}
	}
}
