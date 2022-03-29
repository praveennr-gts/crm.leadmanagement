using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsAPI;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Contacts
{
	[Intercept(InterceptorService.Security)]
	public partial interface IContactsApiDAL
	{
		Task<IEnumerable<ContactInfo>> GetContactsDetailsByIdContactsAsync(IEnumerable<IntValueInfo> idContacts);
	}
}
