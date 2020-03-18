using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters
{
	[Intercept(InterceptorService.Security)]
	public interface ITagsContactsCountGetter
	{
		Task<IDictionary<string, long?>> GetAsync(string accountHierarchy, string idAgent, string leadFlag, IEnumerable<int> idAppUserConsultants, IEnumerable<string> teamMemberIdAgents);
	}
}
