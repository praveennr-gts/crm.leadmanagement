using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using System;
using System.Configuration;
using System.Threading;

namespace Gabriels.CRM.DataAccessLayer.Base.Configuration.Sql
{
	public class CRMListingAlertSqlConfigurationProvider : ICRMListingAlertSqlConfigurationProvider
	{
		private readonly Lazy<string> _connectionStringProvider = new Lazy<string>(()
				=> ConfigurationManager.ConnectionStrings["CRMListingAlertConnectionString"].ConnectionString,
			LazyThreadSafetyMode.ExecutionAndPublication);

		private readonly Lazy<int> _sqlTimeoutProvider = new Lazy<int>(()
				=> int.Parse(ConfigurationManager.AppSettings["SqlTimeout"]),
			LazyThreadSafetyMode.ExecutionAndPublication);

		public string ConnectionString => _connectionStringProvider.Value;

		public int SqlTimeout => _sqlTimeoutProvider.Value;
	}
}
