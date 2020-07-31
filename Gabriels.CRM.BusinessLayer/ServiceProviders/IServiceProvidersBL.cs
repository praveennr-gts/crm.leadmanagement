using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.ServiceProviders;

namespace Gabriels.CRM.BusinessLayer.ServiceProviders
{
	public interface IServiceProvidersBL
	{
		Task<ServiceProvider> GetServiceProviderByIdAsync(int idServiceProvider);

		Task<IEnumerable<ServiceProvider>> GetServiceProvidersAsync(int? idServiceProviderCategory = null);

		Task<IEnumerable<ServiceProviderCategory>> GetServiceProviderCategoriesAsync();

		Task<bool> AddServiceProviderAsync(int idServiceProviderCategory,
			string name,
			string email,
			string phone,
			string company,
			string extraInfo,
			string website,
			string tags
		);

		Task<bool> UpdateServiceProviderAsync(int idServiceProvider,
			int? idServiceProviderCategory = null,
			string name = null,
			string email = null,
			string phone = null,
			string company = null,
			string extraInfo = null,
			string website = null,
			string tags = null,
			string active = null);

		Task<bool> ReviewServiceProviderAsync(int idServiceProvider, int rating, string comments);

		Task<IEnumerable<ServiceProviderReview>> GetServiceProviderReviewsAsync(int idServiceProvider);
	}
}
