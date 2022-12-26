using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;

namespace Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters
{
	[Intercept(InterceptorService.Security)]
	public interface IMatchingResidentialBuyersResultsGetter
	{
		Task<IEnumerable<ContactESInfo>> GetAsync(IEnumerable<int> idContacts, SellerESInfo sellerESInfo, string[] propertyTypes = null);
	}
}