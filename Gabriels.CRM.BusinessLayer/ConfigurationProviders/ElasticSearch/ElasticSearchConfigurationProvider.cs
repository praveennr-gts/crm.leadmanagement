using Gabriels.CRM.BusinessLayer.ContextDataProvider;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;
using Gabriels.CRM.DataAccessLayerContracts.Configuration;

namespace Gabriels.CRM.BusinessLayer.ConfigurationProviders.ElasticSearch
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

		private string CacheKey
		{
			get { return string.Format(ElasticSearchConfigurationInfoCacheKeyFormat, IdWebsite); }
		}

		private ElasticSearchConfigurationInfo ElasticSearchConfigurationInformation
		{
			get {
				return _dynamicDataProviderFactory.StaticDataProvider[CacheKey] ??
						(_dynamicDataProviderFactory.StaticDataProvider[CacheKey] = _configurationDAL.GetElasticSearchConfigurationInfoByIdWebsite(IdWebsite));
			}
		}
	}
}