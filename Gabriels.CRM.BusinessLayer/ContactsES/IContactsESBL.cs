using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;

namespace Gabriels.CRM.BusinessLayer.ContactsES
{
	[Intercept(InterceptorService.Security)]
	public interface IContactsESBL
	{
		Task<IEnumerable<int>> GetAllContactsIdsAsync();

		Task<ContactESInfo> GetContactESInfoFromDbByIdContact(int idContact);
	}
}