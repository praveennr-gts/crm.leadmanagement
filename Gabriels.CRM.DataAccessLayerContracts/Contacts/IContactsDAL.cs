using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;

namespace Gabriels.CRM.DataAccessLayerContracts.Contacts
{
	[Intercept(InterceptorService.Security)]
	public interface IContactsDAL
	{

		Task<ContactInfo> GetContactAsync(int idContact, string authenticationToken);

		Task<ContactResultInfo> CreateContactAsync(ContactInfo contactInfo, int idWebsite, int idAccountGroup, int idAccount, string idAgent, string authenticationToken);

		Task UpdateContactAsync(ContactInfo contactInfo, int idWebsite, string authenticationToken);
	}
}
