using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	[Intercept(InterceptorService.Security)]
	public interface IContactTypesBulkHandlerBL
	{
		
		Task BulkUpdateContactTypesAsync(IEnumerable<IntValue> idContacts, IEnumerable<ContactType> contactTypes);
	}
}
