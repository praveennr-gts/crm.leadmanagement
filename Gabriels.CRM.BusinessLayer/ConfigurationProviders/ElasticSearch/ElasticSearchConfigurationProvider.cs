using System.Collections.Concurrent;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;
using Gabriels.CRM.DataAccessLayerContracts.Configuration;

namespace Gabriels.CRM.BusinessLayer.ConfigurationProviders.ElasticSearch
{
	public class ElasticSearchConfigurationProvider : IElasticSearchConfigurationProvider
	{
		private IApplicationUserProvider _applicationUserProvider;
		private IConfigurationDAL _configurationDAL;

		//private static ConcurrentDictionary<int, ElasticSearchConfigurationInfo> 

		public string Uri { get; private set; }

		public string Alias { get; private set; }

		public ElasticSearchConfigurationProvider(IApplicationUserProvider applicationUserProvider, IConfigurationDAL configurationDAL)
		{
			_applicationUserProvider = applicationUserProvider;
			_configurationDAL = configurationDAL;
		}
	}
}