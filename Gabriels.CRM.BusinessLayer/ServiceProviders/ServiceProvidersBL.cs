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

		public async Task<ServiceProvider> GetServiceProviderByIdAsync(int idServiceProvider)
		{
			var serviceProviderInfo =
				await _serviceProvidersDAL.GetServiceProviderByIdAsync(idServiceProvider);
			return Mapper.Map<ServiceProvider>(serviceProviderInfo);
		}

		public async Task<IEnumerable<ServiceProvider>> GetServiceProvidersAsync(int? idServiceProviderCategory = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var serviceProvidersInfo =
				await _serviceProvidersDAL.GetServiceProvidersAsync(user.CurrentContext.IdAppUserContext, idServiceProviderCategory);

			var serviceProviders = Mapper.Map<IEnumerable<ServiceProvider>>(serviceProvidersInfo);
			foreach (var serviceProvider in serviceProviders)
			{
				var dateCreated = _timeZoneBL.ConvertToLocalDateTime(serviceProvider.DateCreated, user.UTCOffsetMinutes);
				serviceProvider.DateCreated = _timeZoneBL.ConvertDateTimeToString(dateCreated);
			}

			return serviceProviders;
		}

		public async Task<IEnumerable<ServiceProviderCategory>> GetServiceProviderCategoriesAsync()
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var serviceProviderCategoriesInfo =
				await _serviceProvidersDAL.GetServiceProviderCategoriesAsync(user.CurrentContext.IdAppUserContext);
			return Mapper.Map<IEnumerable<ServiceProviderCategory>>(serviceProviderCategoriesInfo);
		}

		public async Task<bool> AddServiceProviderAsync(int idServiceProviderCategory,
			string name,
			string email,
			string phone,
			string company,
			string extraInfo,
			string website,
			string tags
		)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var newIdServiceProvider = await _serviceProvidersDAL.AddServiceProviderAsync(user.CurrentContext.IdAppUserContext, idServiceProviderCategory, name,
				email, phone, company, extraInfo, website, tags);

			return newIdServiceProvider > -1;
		}

		public async Task<bool> UpdateServiceProviderAsync(int idServiceProvider,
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
			var rowsUpdated = await _serviceProvidersDAL.UpdateServiceProviderAsync(idServiceProvider, idServiceProviderCategory, name,
				email, phone, company, extraInfo, website, tags, active);

			return rowsUpdated > 0;
		}

		public async Task<bool> ReviewServiceProviderAsync(int idServiceProvider, int rating, string comments)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var rowsUpdated = await _serviceProvidersDAL.ReviewServiceProviderAsync(idServiceProvider, user.IdUser, rating, comments);
			return rowsUpdated > 0;
		}

		public async Task<IEnumerable<ServiceProviderReview>> GetServiceProviderReviewsAsync(int idServiceProvider)
		{
			var user = _applicationUserProvider.GetApplicationUser();
			var serviceProviderReviewsInfo =
				await _serviceProvidersDAL.GetServiceProviderReviewsAsync(idServiceProvider);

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
