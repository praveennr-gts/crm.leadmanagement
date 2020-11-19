using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.PropertyWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.PropertyWebsite;
using Gabriels.CRM.Common.Enums;

namespace Gabriels.CRM.DataAccessLayer.PropertyWebsite
{
	class PropertyWebsiteDAL: BaseDataAccessLayer, IPropertyWebsiteDAL
	{
		public PropertyWebsiteDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<PropertyWebsiteDataInfo> GetPropertyWebsiteAsync(string idListing)
		{
			return await QueryFirstOrDefaultAsync<PropertyWebsiteDataInfo>("usp_Listing_GetPropertyWebsite", new { IdListing = idListing });
		}

		public async Task<IEnumerable<PropertyWebsiteThemeInfo>> GetPropertyWebsiteThemesAsync(int idWebsite)
		{
			return await QueryAsync<PropertyWebsiteThemeInfo>("usp_Listing_GetPropertyWebsiteTheme", new { IdWebsite = idWebsite });
		}

		public async Task<PropertyWebsiteDataInfo> CreatePropertyWebsiteRequestAsync(PropertyWebsiteRequestType requestType, int idAppUser, string idListing, string listingAddress, 
			string domainName, int idTemplate)
		{
			return await QueryFirstOrDefaultAsync<PropertyWebsiteDataInfo>("usp_Listing_CreatePropertyWebsiteRequest", new { 
				RequestType = (int) requestType, 
				IdAppUser = idAppUser, 
				IdListing = idListing, 
				ListingAddress = listingAddress,  
				DomainName = domainName, 
				IdTemplate = idTemplate
			});
		}

		public async Task UpdatePropertyWebsiteSiteSettingsAsync(int idPropertyWebsite, int processStatus, string siteSettings)
		{
			await ExecuteAsync("usp_Listing_UpdatePropertyWebsite",
				new
				{
					IdPropertyWebsite = idPropertyWebsite,
					ProcessStatus = processStatus,
					SiteSettings = siteSettings
				});
		}

		public async Task<PropertyWebsiteDataInfo> ExtendPropertyWebsiteExpirationDateAsync(int idAppUserContext, int idPropertyWebsite)
		{
			return await QueryFirstOrDefaultAsync<PropertyWebsiteDataInfo>("usp_Listing_ExtendPropertyWebsiteExpirationDate", new
			{
				IdAppUserContext = idAppUserContext,
				IdPropertyWebsite = idPropertyWebsite				
			});
		}

	}
}
