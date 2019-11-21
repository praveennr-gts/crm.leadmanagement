using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	[Intercept(InterceptorService.Security)]
	public interface IContactStatusBulkHandlerBL
	{
		Task BulkUpdateContactStatusAsync(IEnumerable<IntValue> idContacts, int idContactStatus);
	}
}
