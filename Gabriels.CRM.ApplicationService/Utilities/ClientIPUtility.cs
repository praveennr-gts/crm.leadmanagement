using System.Net.Http;
using System.ServiceModel.Channels;
using System.Web;

namespace Gabriels.CRM.ApplicationService.Utilities
{
	public static class ClientIPUtility
	{
		public static string GetClientIp(HttpRequestMessage request = null)
		{
			if (request == null)
			{
				return HttpContext.Current.Request.UserHostAddress;
			}

			if (request.Properties.ContainsKey("MS_HttpContext"))
			{
				var property = ((HttpContextWrapper)request.Properties["MS_HttpContext"]).Request;
				return property.UserHostAddress;
			}

			if (request.Properties.ContainsKey(RemoteEndpointMessageProperty.Name))
			{
				var property = (RemoteEndpointMessageProperty)request.Properties[RemoteEndpointMessageProperty.Name];
				return property.Address;
			}

			return null;
		}
	}
}