using System.Collections.Generic;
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

			var serviceProviders = Mapper.Map<IEnumerable<ServiceProvider>>(serviceProvidersInfo);
			foreach (var serviceProvider in serviceProviders)
			{
				var dateCreated = _timeZoneBL.ConvertToLocalDateTime(serviceProvider.DateCreated, user.UTCOffsetMinutes);
				serviceProvider.DateCreated = _timeZoneBL.ConvertDateTimeToString(dateCreated);
			}

			return serviceProviders;
		}

		public async Task<IEnumerable<ServiceProviderCategory>> GetServiceProviderCategories()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var serviceProviderCategoriesInfo =
				await _serviceProvidersDAL.GetServiceProviderCategories(user.IdAppUser);
			return Mapper.Map<IEnumerable<ServiceProviderCategory>>(serviceProviderCategoriesInfo);
		}

		public async Task<int> AddServiceProvider(int idServiceProviderCategory,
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

			return await _serviceProvidersDAL.AddServiceProvider(user.IdAppUser, idServiceProviderCategory, name,
				email, phone, company, extraInfo, website, tag);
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
			return await _serviceProvidersDAL.UpdateServiceProvider(idServiceProvider, idServiceProviderCategory, name,
				email, phone, company, extraInfo, website, tags, active);
		}

		public async Task<int> ReviewServiceProvider(int idServiceProvider, int rating, string comments)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			return await _serviceProvidersDAL.ReviewServiceProvider(idServiceProvider, user.IdUser, rating, comments);
		}

		public async Task<IEnumerable<ServiceProviderReview>> GetServiceProviderReviews(int idServiceProvider)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var serviceProviderReviewsInfo =
				await _serviceProvidersDAL.GetServiceProviderReviews(idServiceProvider);

			var serviceProviderReviews = Mapper.Map<IEnumerable<ServiceProviderReview>>(serviceProviderReviewsInfo);
			foreach (var serviceProviderReview in serviceProviderReviews)
			{
				var dateCreated = _timeZoneBL.ConvertToLocalDateTime(serviceProviderReview.DateCreated, user.UTCOffsetMinutes);
				serviceProviderReview.DateCreated = _timeZoneBL.ConvertDateTimeToString(dateCreated);
			}

			return serviceProviderReviews;
		}
	}
}
