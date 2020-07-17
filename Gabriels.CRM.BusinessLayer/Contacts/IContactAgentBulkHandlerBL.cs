using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	[Intercept(InterceptorService.Security)]
	public interface IContactAgentBulkHandlerBL
	{
		Task BulkUpdateContactAgentAsync(IEnumerable<IntValue> idContacts, string idAgent);
	}
}
