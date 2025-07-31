using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.Common.Entities.DataMiddleware;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Configuration;

namespace Gabriels.CRM.DataAccessLayer.Base.Configuration.ElasticSearch
{
	using Gabriels.CRM.Common.Entities.Enums;

	public class ElasticSearchConfigurationProvider : IElasticSearchConfigurationProvider
	{
		private readonly IClientIdWebsiteProvider _clientIdWebsiteProvider;
		private readonly IConfigurationDAL _configurationDAL;
		private readonly IDynamicDataProviderFactory _dynamicDataProviderFactory;
		private const string ElasticSearchConfigurationInfoCacheKeyFormat = "ElasticSearchConfigurationInfo_{0}";

		public ElasticSearchConfigurationProvider(IClientIdWebsiteProvider clientIdWebsiteProvider,
			IDynamicDataProviderFactory dynamicDataProviderFactory, IConfigurationDAL configurationDAL)
		{
			_clientIdWebsiteProvider = clientIdWebsiteProvider;
			_dynamicDataProviderFactory = dynamicDataProviderFactory;
			_configurationDAL = configurationDAL;
		}

		private string CacheKey => string.Format(ElasticSearchConfigurationInfoCacheKeyFormat, _clientIdWebsiteProvider.GetClientIdWebsite());

		private ElasticSearchConfigurationInfo ElasticSearchConfigurationInformation
		{
			get
			{
				var configInfo = _dynamicDataProviderFactory.StaticDataProvider[CacheKey];

				if (configInfo == null)
				{
					configInfo = _configurationDAL.GetElasticSearchConfigurationInfoByIdWebsite(_clientIdWebsiteProvider.GetClientIdWebsite());
					_dynamicDataProviderFactory.StaticDataProvider[CacheKey] = configInfo;
				}

				return configInfo;
			}
		}

		public bool ClearCache()
		{
			_dynamicDataProviderFactory.StaticDataProvider.Remove(CacheKey);
			return true;
		}

		public string GetAlias(ElasticSearchType type)
		{
			switch (type)
			{
				case ElasticSearchType.Listings:
					return ElasticSearchConfigurationInformation.Alias_Listings;
				case ElasticSearchType.Agents:
					return ElasticSearchConfigurationInformation.Alias_Agents;
				case ElasticSearchType.OfflineListings:
					return ElasticSearchConfigurationInformation.Alias_OfflineListings;
				default:
					return ElasticSearchConfigurationInformation.Alias_Contacts;
			}
		}

		public string GetUri(ElasticSearchType type)
		{
			switch (type)
			{
				case ElasticSearchType.Listings:
					return ElasticSearchConfigurationInformation.Uri_Listings;
				case ElasticSearchType.Agents:
					return ElasticSearchConfigurationInformation.Uri_Agents;
				case ElasticSearchType.OfflineListings:
					return ElasticSearchConfigurationInformation.Uri_OfflineListings;
				default:
					return ElasticSearchConfigurationInformation.Uri_Contacts;
			}
		}

		public ConnectionDetails GetConnectionDetails(ElasticSearchType type)
		{
			return new ConnectionDetails
			{
				IdWebsite = _clientIdWebsiteProvider.GetClientIdWebsite(),
				Index = GetAlias(type),
				Host = GetUri(type)
			};
		}
	}
}
