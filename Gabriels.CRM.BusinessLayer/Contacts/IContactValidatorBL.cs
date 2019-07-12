using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using FluentValidation;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
	[Intercept(InterceptorService.Security)]
	public interface IContactValidatorBL
	{
		Task<InlineValidator<Contact>> SetContactValidator();
	}
}
