using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.Contacts.Searchers
{
	[Intercept(InterceptorService.Security)]
	public interface IMatchingResidentialBuyersSearcher
	{
		Task<IEnumerable<Contact>> GetAsync(int idAppUser, int idContact);

		Task<IEnumerable<Contact>> GetAsync(int idContact);

		Task<IEnumerable<Contact>> GetAsync(string idListing);

	}
}