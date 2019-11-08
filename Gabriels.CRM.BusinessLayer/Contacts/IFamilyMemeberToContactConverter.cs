using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	[Intercept(InterceptorService.Security)]
	public interface IFamilyMemeberToContactConverter
	{
		Task<ContactFamilyMember> ConvertContactFamilyMemberToContactAsync(int idContactFamilyMember, int idContact, string firstName, string lastName,
			string email, IEnumerable<ContactType> contactTypes);
	}
}
