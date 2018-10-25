using System;
using System.Configuration;
using System.Threading;

namespace Gabriels.CRM.DataAccessLayer.Base.Configuration.Sql
{
	public class SqlConfigurationProvider : ISqlConfigurationProvider
	{
		private readonly Lazy<string> CRMConnectionStringProvider = new Lazy<string>(() => ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString, LazyThreadSafetyMode.ExecutionAndPublication);

		private  readonly Lazy<int> SqlTimeoutProvider = new Lazy<int>(() => int.Parse(ConfigurationManager.AppSettings["SqlTimeout"]), LazyThreadSafetyMode.ExecutionAndPublication);

		public string CRMConnectionString
		{
			get { return CRMConnectionStringProvider.Value; }
		}

		public int SqlTimeout
		{
			get { return SqlTimeoutProvider.Value; }
		}
	}
}
