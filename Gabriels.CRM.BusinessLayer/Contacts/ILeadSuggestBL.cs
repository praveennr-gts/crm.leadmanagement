using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	[Intercept(InterceptorService.Security)]
	public interface ILeadSuggestBL
	{
		Task<IEnumerable<LeadSuggestResult>> GetLeadSuggestAsync(string searchTerm = null, int resultCount = 50);
	}
}
