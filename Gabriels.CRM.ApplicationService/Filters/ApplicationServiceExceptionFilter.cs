using System.Net;
using System.Net.Http;
using System.Web.Http.Filters;
using Gabriels.CRM.Common.Logging;

namespace Gabriels.CRM.ApplicationService.Filters
{
	public class ApplicationServiceExceptionFilter : ExceptionFilterAttribute
	{
		public override void OnException(HttpActionExecutedContext actionExecutedContext)
		{
			ExceptionLogger.LogException(new CRMException(actionExecutedContext.Exception));

			actionExecutedContext.Response = new HttpResponseMessage()
			{
				Content = new StringContent("Internal Server Error", System.Text.Encoding.UTF8, "text/plain"),
				StatusCode = HttpStatusCode.InternalServerError
			};

			base.OnException(actionExecutedContext);
		}
	}
}