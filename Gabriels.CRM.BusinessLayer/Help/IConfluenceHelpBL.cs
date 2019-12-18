using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Help
{
	[Intercept(InterceptorService.Caching)]

	public interface IConfluenceHelpBL
	{
		Task<IEnumerable<Tuple<string, string>>> GetAllTooltipsAsync(string pageTitle);

		Task<string> GetTooltipAsync(string pageTitle, string tooltip);
	}
}