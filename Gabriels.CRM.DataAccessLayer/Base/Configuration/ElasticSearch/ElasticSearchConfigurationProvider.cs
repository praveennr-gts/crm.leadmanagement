using System;
using Gabriels.CRM.BusinessLayer.Entities.DataMiddleware;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.DataAccessLayer.Entities.Configuration;
using Gabriels.CRM.Common.Enums;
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
			get { return _applicationUserProvider.GetApplicationUser().Website.ClientIdWebsite; }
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
			var uriParts = GetUri(type).Replace("http://", string.Empty).Split(':');
			if (uriParts.Length < 2 || !ushort.TryParse(uriParts[1], out var port))
			{
				return new ConnectionDetails();
			}

			return new ConnectionDetails
			{
				IdWebsite = IdWebsite,
				Index = GetAlias(type),
				Host = uriParts[0],
				ElasticSearchPort = port,
				DXPort = (ushort)ElasticSearchConfigurationInformation.Port
			};
		}
	}
}