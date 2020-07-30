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
		Task<ServiceProviderInfo> GetServiceProviderById(int idAppUser, int idServiceProvider);

		Task<IEnumerable<ServiceProviderInfo>> GetServiceProviders(int idAppUser, int? idServiceProviderCategory = null);

		Task<IEnumerable<ServiceProviderCategoryInfo>> GetServiceProviderCategories(int idAppUser);

		Task<int> AddServiceProvider(int idAppUser, int idServiceProviderCategory,
			string name,
			string email,
			string phone,
			string company,
			string extraInfo,
			string website,
			string tags = null
		);

		Task<int> UpdateServiceProvider(int idServiceProvider,
			int? idServiceProviderCategory,
			string name,
			string email,
			string phone,
			string company,
			string extraInfo,
			string website,
			string tags,
			string active);

		Task<int> ReviewServiceProvider(int idServiceProvider, string idAgent, int rating, string comments);

		Task<IEnumerable<ServiceProviderReviewInfo>> GetServiceProviderReviews(int idServiceProvider);
	}
}
