using System.ServiceModel.Channels;
using System.Net.Http;
using System.Web;


namespace Gabriels.CRM.Common.Utilities
{
	public static class ClientIP
	{
		public static string Get(HttpRequestMessage request = null)
		{
			if (request == null)
			{
				string ipAddress = GetClientIPFromServerVariables();
				if (!string.IsNullOrWhiteSpace(ipAddress))
				{
					return ipAddress;
				}

				return HttpContext.Current?.Request.UserHostAddress;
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

		public static string GetClientIPFromServerVariables()
		{
			string _ipList = HttpContext.Current?.Request.Headers["CF-CONNECTING-IP"];
			if (!string.IsNullOrWhiteSpace(_ipList))
			{
				return _ipList.Split(',')[0].Trim();
			}
			else
			{
				_ipList = HttpContext.Current?.Request.ServerVariables["HTTP_X_CLUSTER_CLIENT_IP"];
				if (!string.IsNullOrWhiteSpace(_ipList))
				{
					return _ipList.Split(',')[0].Trim();
				}
				else
				{
					_ipList = HttpContext.Current?.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
					if (!string.IsNullOrWhiteSpace(_ipList))
					{
						return _ipList.Split(',')[0].Trim();
					}
					else
					{
						return HttpContext.Current?.Request.ServerVariables["REMOTE_ADDR"].ToString().Trim();
					}
				}
			}
		}
	}
}
