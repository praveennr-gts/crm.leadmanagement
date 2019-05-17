using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Configuration;

namespace Gabriels.CRM.DataAccessLayer.Base.Configuration.ElasticSearch
{
	public class ElasticSearchConfigurationProvider : IElasticSearchConfigurationProvider
	{
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IConfigurationDAL _configurationDAL;
		private readonly IDynamicDataProviderFactory _dynamicDataProviderFactory;
		private const string ElasticSearchConfigurationInfoCacheKeyFormat = "ElasticSearchConfigurationInfo_{0}";

		public ElasticSearchConfigurationProvider(IApplicationUserProvider applicationUserProvider, IDynamicDataProviderFactory dynamicDataProviderFactory, IConfigurationDAL configurationDAL)
		{
			_applicationUserProvider = applicationUserProvider;
			_dynamicDataProviderFactory = dynamicDataProviderFactory;
			_configurationDAL = configurationDAL;
		}

		public int IdWebsite
		{
			get { return _applicationUserProvider.GetApplicationUser().Website.IdWebsite; }
		}

		public string Uri
		{
			get { return ElasticSearchConfigurationInformation.Uri; }
		}

		public string Alias
		{
			get { return ElasticSearchConfigurationInformation.Alias; }
		}

		public bool Enabled
		{
			get { return ElasticSearchConfigurationInformation.Enabled; }
		}

		private string CacheKey
		{
			get { return string.Format(ElasticSearchConfigurationInfoCacheKeyFormat, IdWebsite); }
		}

		private ElasticSearchConfigurationInfo ElasticSearchConfigurationInformation
		{
			get
			{
				var configInfo = _dynamicDataProviderFactory.StaticDataProvider[CacheKey];

				if (configInfo == null)
				{
					configInfo = _configurationDAL.GetElasticSearchConfigurationInfoByIdWebsite(IdWebsite);
					_dynamicDataProviderFactory.StaticDataProvider[CacheKey] = configInfo;
				}

				return configInfo;
			}
		}

		public string GetAlias(string type)
		{
			return ElasticSearchConfigurationInformation.Alias;
		}
	}
}