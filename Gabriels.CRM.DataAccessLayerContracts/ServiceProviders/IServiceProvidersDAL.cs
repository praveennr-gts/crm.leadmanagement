using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.ServiceProviders;

namespace Gabriels.CRM.DataAccessLayerContracts.ServiceProviders
{
	[Intercept(InterceptorService.Security)]
	public interface IServiceProvidersDAL
	{
		Task<ServiceProviderInfo> GetServiceProviderByIdAsync(int idServiceProvider);

		Task<IEnumerable<ServiceProviderInfo>> GetServiceProvidersAsync(int idAppUserContext, int? idServiceProviderCategory);

		Task<IEnumerable<ServiceProviderCategoryInfo>> GetServiceProviderCategoriesAsync(int idAppUserContext);

		Task<int> AddServiceProviderAsync(int idAppUserContext, int idServiceProviderCategory,
			string name,
			string email,
			string phone,
			string company,
			string extraInfo,
			string website,
			string tags
		);

		Task<int> UpdateServiceProviderAsync(int idServiceProvider,
			int? idServiceProviderCategory,
			string name,
			string email,
			string phone,
			string company,
			string extraInfo,
			string website,
			string tags,
			string active);

		Task<int> ReviewServiceProviderAsync(int idServiceProvider, string idAgent, int rating, string comments);

		Task<IEnumerable<ServiceProviderReviewInfo>> GetServiceProviderReviewsAsync(int idServiceProvider);
	}
}
