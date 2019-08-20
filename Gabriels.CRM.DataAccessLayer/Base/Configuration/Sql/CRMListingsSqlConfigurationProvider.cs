using System;
using System.Configuration;
using System.Threading;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;

namespace Gabriels.CRM.DataAccessLayer.Base.Configuration.Sql
{
	public class CRMListingsSqlConfigurationProvider : ICRMListingsSqlConfigurationProvider
	{
		private readonly Lazy<string> ConnectionStringProvider = new Lazy<string>(() => ConfigurationManager.ConnectionStrings["CRMListingsConnectionString"].ConnectionString, LazyThreadSafetyMode.ExecutionAndPublication);

		private  readonly Lazy<int> SqlTimeoutProvider = new Lazy<int>(() => int.Parse(ConfigurationManager.AppSettings["SqlTimeout"]), LazyThreadSafetyMode.ExecutionAndPublication);

		public string ConnectionString
		{
			get { return ConnectionStringProvider.Value; }
		}

		public int SqlTimeout
		{
			get { return SqlTimeoutProvider.Value; }
		}
	}
}
