using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.ServiceProviders;

namespace Gabriels.CRM.BusinessLayer.ServiceProviders
{
	public interface IServiceProvidersBL
	{
		Task<ServiceProvider> GetServiceProviderById(int idServiceProvider);

		Task<IEnumerable<ServiceProvider>> GetServiceProviders(int? idServiceProviderCategory = null);

		Task<IEnumerable<ServiceProviderCategory>> GetServiceProviderCategories();

		Task<int> AddServiceProvider(int idServiceProviderCategory,
			string name,
			string email,
			string phone,
			string company,
			string extraInfo,
			string website,
			string tag = null
		);

		Task<int> UpdateServiceProvider(int idServiceProvider,
			int? idServiceProviderCategory = null,
			string name = null,
			string email = null,
			string phone = null,
			string company = null,
			string extraInfo = null,
			string website = null,
			string tags = null,
			string active = null);

		Task<int> ReviewServiceProvider(int idServiceProvider, int rating, string comments);

		Task<IEnumerable<ServiceProviderReview>> GetServiceProviderReviews(int idServiceProvider);
	}
}
