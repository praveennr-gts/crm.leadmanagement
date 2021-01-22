using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Billings;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Billing
{
	[Intercept(InterceptorService.Security)]
	public interface IBillingDAL
	{
		Task<IEnumerable<BillingInfo>> GetContractTermsAsync(int idContact);
		Task<int> SetCustomerBillingsDataAsync(int idContact, BillingInfo billingInfo);
		Task<int> PurgeContractTermsAsync(int idContact);
	}
}
