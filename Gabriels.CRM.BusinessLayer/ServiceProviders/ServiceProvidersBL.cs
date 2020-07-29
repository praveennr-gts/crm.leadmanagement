using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.ServiceProviders;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.ServiceProviders;

namespace Gabriels.CRM.BusinessLayer.ServiceProviders
{
	public class ServiceProvidersBL : BaseBL, IServiceProvidersBL
	{
		private readonly IServiceProvidersDAL _serviceProvidersDAL;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly ITimeZoneBL _timeZoneBL;

		public ServiceProvidersBL(IServiceProvidersDAL serviceProvidersDAL)
		{
			_serviceProvidersDAL = serviceProvidersDAL;
		}

		public ServiceProvidersBL(IServiceProvidersDAL serviceProvidersDAL, IApplicationUserProvider applicationUserProvider, ITimeZoneBL timeZoneBL)
		{
			_serviceProvidersDAL = serviceProvidersDAL;
			_applicationUserProvider = applicationUserProvider;
			_timeZoneBL = timeZoneBL;
		}

		public async Task<ServiceProvider> GetServiceProviderById(int idServiceProvider)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var serviceProviderInfo =
				await _serviceProvidersDAL.GetServiceProviderById(user.IdAppUser, idServiceProvider);
			return Mapper.Map<ServiceProvider>(serviceProviderInfo);
		}

		public async Task<IEnumerable<ServiceProvider>> GetServiceProviders(int? idServiceProviderCategory = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var serviceProvidersInfo =
				await _serviceProvidersDAL.GetServiceProviders(user.IdAppUser, idServiceProviderCategory);
			return Mapper.Map<IEnumerable<ServiceProvider>>(serviceProvidersInfo);
		}

		public async Task<IEnumerable<ServiceProviderCategory>> GetServiceProviderCategories()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var serviceProviderCategoriesInfo =
				await _serviceProvidersDAL.GetServiceProviderCategories(user.IdAppUser);
			return Mapper.Map<IEnumerable<ServiceProviderCategory>>(serviceProviderCategoriesInfo);
		}

		public async Task<bool> AddServiceProvider(int idServiceProviderCategory,
			string name,
			string email,
			string phone,
			string company,
			string extraInfo,
			string website,
			string tag = null
		)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var result = await _serviceProvidersDAL.AddServiceProvider(user.IdAppUser, idServiceProviderCategory, name,
				email, phone, company, extraInfo, website, tag);
			return result > 0;
		}

		public async Task<int> UpdateServiceProvider(int idServiceProvider,
			int idServiceProviderCategory,
			string name,
			string email,
			string phone,
			string company,
			string extraInfo,
			string website,
			string tag = null)
		{

		}

		public async Task<int> ReviewServiceProvider(int idServiceProvider, int rating, string comments)
		{

		}

		public async Task<IEnumerable<ServiceProviderReview>> GetServiceProviderReviews(int idServiceProvider)
		{
			var serviceProviderReviewsInfo =
				await _serviceProvidersDAL.GetServiceProviderReviews(idServiceProvider);
			return Mapper.Map<IEnumerable<ServiceProviderReview>>(serviceProviderReviewsInfo);
		}
	}
}
