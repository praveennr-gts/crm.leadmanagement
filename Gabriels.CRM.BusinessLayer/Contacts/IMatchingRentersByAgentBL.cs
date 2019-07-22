using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	[Intercept(InterceptorService.Security)]
	public interface IMatchingRentersByAgentBL
	{
		Task<IEnumerable<Contact>> GetMatchingRentersByAgentAsync(int idAppUser, int idContact);
	}
}