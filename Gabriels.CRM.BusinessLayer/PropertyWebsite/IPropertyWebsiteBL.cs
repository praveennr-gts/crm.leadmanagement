using System;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.BusinessLayer.Entities.PropertyWebsite;
using Gabriels.CRM.Common.Interceptors.Setup;

namespace Gabriels.CRM.BusinessLayer.PropertyWebsite
{
	[Intercept(InterceptorService.Security)]
	public interface IPropertyWebsiteBL
	{
		Task<PropertyWebsiteData> GetPropertyWebsiteAsync(string idListing);
	}
}