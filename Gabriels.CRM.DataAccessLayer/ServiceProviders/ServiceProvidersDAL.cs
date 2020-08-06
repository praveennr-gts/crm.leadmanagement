using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.ServiceProviders;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.ServiceProviders;

namespace Gabriels.CRM.DataAccessLayer.ServiceProviders
{
	class ServiceProvidersDAL : BaseDataAccessLayer, IServiceProvidersDAL
	{
		public ServiceProvidersDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<ServiceProviderInfo> GetServiceProviderByIdAsync(int idServiceProvider)
		{
			return await QueryFirstOrDefaultAsync<ServiceProviderInfo>("usp_CRM_GetServiceProviderById", new
			{
				IdServiceProvider = idServiceProvider
			});
		}

		public async Task<IEnumerable<ServiceProviderInfo>> GetServiceProvidersAsync(int idAppUserContext,
			int? idServiceProviderCategory)
		{
			return await QueryAsync<ServiceProviderInfo>("usp_CRM_GetServiceProvider", new
			{
				IdAppUserContext = idAppUserContext,
				IdServiceProviderCategory = idServiceProviderCategory
			});
		}

		public async Task<IEnumerable<ServiceProviderCategoryInfo>> GetServiceProviderCategoriesAsync(int idAppUserContext)
		{
			return await QueryAsync<ServiceProviderCategoryInfo>("usp_CRM_GetServiceProviderCategory", new
			{
				IdAppUserContext = idAppUserContext
			});
		}

		public async Task<int> AddServiceProviderAsync(int idAppUserContext, int idServiceProviderCategory,
			string name,
			string email,
			string phone,
			string company,
			string extraInfo,
			string website,
			string tags
		)
		{
			return await QueryFirstOrDefaultAsync<int>("usp_CRM_CreateServiceProvider", new
			{
				IdAppUserContext = idAppUserContext,
				IdServiceProviderCategory = idServiceProviderCategory,
				Name = name,
				Email = email,
				Phone = phone,
				Company = company,
				ExtraInfo = extraInfo,
				Website = website,
				Tag = tags
			});
		}

		public async Task<int> UpdateServiceProviderAsync(int idServiceProvider,
			int? idServiceProviderCategory,
			string name,
			string email,
			string phone,
			string company,
			string extraInfo,
			string website,
			string tags,
			string active)
		{
			return await ExecuteAsync("usp_CRM_UpdateServiceProvider", new
			{
				IdServiceProvider = idServiceProvider,
				IdServiceProviderCategory = idServiceProviderCategory,
				Name = name,
				Email = email,
				Phone = phone,
				Company = company,
				ExtraInfo = string.IsNullOrEmpty(extraInfo) ? "{}" : extraInfo,
				Website = website,
				Tag = tags,
				Active = active
			});
		}

		public async Task<int> ReviewServiceProviderAsync(int idServiceProvider, string idAgent, int rating, string comments)
		{
			return await ExecuteAsync("usp_CRM_AppendServiceProviderReview", new
			{
				IdServiceProvider = idServiceProvider,
				IdAgent = idAgent,
				Rating = rating,
				Comments = comments
			});
		}

		public async Task<IEnumerable<ServiceProviderReviewInfo>> GetServiceProviderReviewsAsync(int idServiceProvider)
		{
			return await QueryAsync<ServiceProviderReviewInfo>("usp_CRM_GetServiceProviderReview", new
			{
				IdServiceProvider = idServiceProvider
			});
		}
	}
}
