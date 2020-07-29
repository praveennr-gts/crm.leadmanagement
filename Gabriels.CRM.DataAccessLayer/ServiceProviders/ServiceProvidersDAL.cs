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

		public async Task<ServiceProviderInfo> GetServiceProviderById(int idAppUser, int idServiceProvider)
		{
			return await QueryFirstOrDefaultAsync<ServiceProviderInfo>("usp_CRM_GetServiceProviderById", new
			{
				IdAppUser = idAppUser,
				IdServiceProvider = idServiceProvider
			});
		}

		public async Task<IEnumerable<ServiceProviderInfo>> GetServiceProviders(int idAppUser,
			int? idServiceProviderCategory = null)
		{
			return await QueryAsync<ServiceProviderInfo>("usp_CRM_GetServiceProvider", new
			{
				IdAppUser = idAppUser,
				IdServiceProviderCategory = idServiceProviderCategory
			});
		}

		public async Task<IEnumerable<ServiceProviderCategoryInfo>> GetServiceProviderCategories(int idAppUser)
		{
			return await QueryAsync<ServiceProviderCategoryInfo>("usp_CRM_GetServiceProviderCategory", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> AddServiceProvider(int idAppUser, int idServiceProviderCategory,
			string name,
			string email,
			string phone,
			string company,
			string extraInfo,
			string website,
			string tags = null
		)
		{
			return await ExecuteAsync("usp_CRM_UpdateServiceProvider", new
			{
				IdAppUser = idAppUser,
				IdServiceProviderCategory = idServiceProviderCategory,
				Name = name,
				Email = email,
				Phone = phone,
				Company = company,
				ExtraInfo = string.IsNullOrEmpty(extraInfo) ? "{}" : extraInfo,
				Website = website,
				Tag = tags
			});
		}

		public async Task<int> UpdateServiceProvider(int idServiceProvider,
			int? idServiceProviderCategory = null,
			string name = null,
			string email = null,
			string phone = null,
			string company = null,
			string extraInfo = null,
			string website = null,
			string tags = null,
			string active = null)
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
				Tag = !string.IsNullOrEmpty(tags) ? string.Join(",", tags.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim())) : null,
				Active = active
			});
		}

		public async Task<int> ReviewServiceProvider(int idServiceProvider, string idAgent, int rating, string comments)
		{
			return await ExecuteAsync("usp_CRM_AppendServiceProviderReview", new
			{
				IdServiceProvider = idServiceProvider,
				IdAgent = idAgent,
				Rating = rating,
				Comments = comments
			});
		}

		public async Task<IEnumerable<ServiceProviderReviewInfo>> GetServiceProviderReviews(int idServiceProvider)
		{
			return await QueryAsync<ServiceProviderReviewInfo>("usp_CRM_GetServiceProviderReview", new
			{
				IdServiceProvider = idServiceProvider
			});
		}
	}
}
