using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;

namespace Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters
{
	[Intercept(InterceptorService.Security)]
	public interface IMatchingResidentialBuyersByAgentResultsGetter
	{
		Task<IEnumerable<ContactESInfo>> GetAsync(int IdAccountGroup, int IdAccount, string IdAgent, SellerESInfo sellerESInfo);
	}
}