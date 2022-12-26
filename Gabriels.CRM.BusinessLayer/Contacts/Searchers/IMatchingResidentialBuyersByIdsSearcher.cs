using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;

namespace Gabriels.CRM.BusinessLayer.Contacts.Searchers
{
	[Intercept(InterceptorService.Security)]
	public interface IMatchingResidentialBuyersByIdsSearcher
	{
		Task<IEnumerable<Contact>> GetAsync(IEnumerable<int> idContacts, SellerESInfo sellerESInfo, string[] propertyTypes = null);
	}
}