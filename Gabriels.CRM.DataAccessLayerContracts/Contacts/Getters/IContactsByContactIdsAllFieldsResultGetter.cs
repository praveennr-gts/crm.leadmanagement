using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;


namespace Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters
{
	[Intercept(InterceptorService.Security)]
	public interface IContactsByContactIdsAllFieldsResultGetter
	{
		Task<IEnumerable<ContactESInfo>> GetAsync(IEnumerable<int> idContacts);
	}
}
