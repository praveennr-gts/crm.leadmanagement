using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.DataAccessLayerContracts.ListingDocuments
{
	[Intercept(InterceptorService.Security)]
	public interface IListingDocumentsDAL
	{
		Task<int> DeleteMkAutomationListingDocumentsAsync(int idMkAutomationPackage);

	}
}