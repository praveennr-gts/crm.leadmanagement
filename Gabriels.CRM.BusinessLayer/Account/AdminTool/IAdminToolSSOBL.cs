using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Account.AdminTool
{
	[Intercept(InterceptorService.Security)]
	[Intercept(InterceptorService.Logging)]
	public interface IAdminToolSSOBL
	{
		Task<string> GetSSORedirectUrlForHomepageCarouselAsync(string adminV4SSOUrl);
		Task<string> GetSSORedirectUrlForRealEstateListingsAsync(string adminV4SSOUrl);
	}
}