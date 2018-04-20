using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.Saml;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Saml
{
	[Intercept(InterceptorService.Security)]
	public interface IServiceProviderBL
	{
		string IssuerId { get; }

		IdentityProvider IdentityProvider { get; }

		Task ParseSamlResponseAsync(string rawSamlResponseString);

		Task<int> GetIdAppUserFromAssertionSubjectAsync(string samlAssertionSubject);

		void ValidateSaml2Assertion();

		string GetSaml2AssertionSubject();
	}
}
