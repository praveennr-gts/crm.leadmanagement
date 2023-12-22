using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.PropertyWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.PropertyWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.PropertyWebsite
{
	using Gabriels.CRM.Common.Entities.Enums;
	using Gabriels.CRM.DataAccessLayer.Entities.Common;
	using Gabriels.CRM.DataAccessLayer.Utilities;

	class PropertyWebsiteDAL : BaseDataAccessLayer, IPropertyWebsiteDAL
	{
		public PropertyWebsiteDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<PropertyWebsiteDataInfo> GetPropertyWebsiteAsync(string idListing)
		{
			return await QueryFirstOrDefaultAsync<PropertyWebsiteDataInfo>("usp_Listing_GetPropertyWebsite",
				new {IdListing = idListing});
		}

		public async Task<IEnumerable<PropertyWebsiteThemeInfo>> GetPropertyWebsiteThemesAsync(int idWebsite)
		{
			return await QueryAsync<PropertyWebsiteThemeInfo>("usp_Listing_GetPropertyWebsiteTheme",
				new {IdWebsite = idWebsite});
		}

		public async Task<PropertyWebsiteDataInfo> CreatePropertyWebsiteRequestAsync(
			PropertyWebsiteRequestType requestType, int idAppUser, string idListing, string listingAddress,
			string domainName, int idTemplate, string subscriptionId)
		{
			return await QueryFirstOrDefaultAsync<PropertyWebsiteDataInfo>("usp_Listing_CreatePropertyWebsiteRequest",
				new
				{
					RequestType = (int) requestType,
					IdAppUser = idAppUser,
					IdListing = idListing,
					ListingAddress = listingAddress,
					DomainName = domainName,
					IdTemplate = idTemplate,
                    SubscriptionId = subscriptionId
                });
		}

		public async Task<PropertyWebsiteDataInfo> ExtendPropertyWebsiteExpirationDateAsync(int idAppUserContext,
			int idPropertyWebsite)
		{
			return await QueryFirstOrDefaultAsync<PropertyWebsiteDataInfo>(
				"usp_Listing_ExtendPropertyWebsiteExpirationDate", new
				{
					IdAppUserContext = idAppUserContext,
					IdPropertyWebsite = idPropertyWebsite
				});
		}

		public async Task<IEnumerable<PWListingInfo>> GetPropertyWebsiteForMainNavAsync(IEnumerable<StringValueInfo> idListings)
		{
			return await QueryAsync<PWListingInfo>("usp_CRM_CheckIfPropertyWebsiteIsAvailableForListings",
				new { IdListings = (idListings ?? new List<StringValueInfo>()).AsTableValuedParameter(
						TVPType.String, TVPColumnDefinition.StringType)
				});
		}

	}
}
