using System;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.WebsiteSettings;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadManagement;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;

namespace LeadManagement
{
	public class BeginProcessExecutionData
	{
		public readonly bool Success;
		public readonly int? StatusCode;

		public readonly Exception Exception;

		public readonly HttpContext RequestContext;
		public readonly HttpWebRequest UtilityProxyRequest;

		public BeginProcessExecutionData(bool success, Exception exception, int? statusCode, HttpContext requestContext, HttpWebRequest utilityProxyRequest)
		{
			Success = success;
			StatusCode = statusCode;

			Exception = exception;
			RequestContext = requestContext;
			UtilityProxyRequest = utilityProxyRequest;
		}
	}

    public class ServiceProxy : HttpTaskAsyncHandler, IReadOnlySessionState
    {
		public IWebsiteSettingsBL WebsiteSettingsBL { get; set; }

		/// <summary>
		/// When overridden in a derived class, gets a value that indicates whether the task handler class instance can be reused for another asynchronous task.
		/// </summary>
		/// <returns>true if the handler can be reused; otherwise, false.  The default is false.</returns>
		public override bool IsReusable => true;

		protected void HandleError(BeginProcessExecutionData data)
		{
			HttpContext.Current.Response.Clear();
			HttpContext.Current.Response.ClearContent();
			HttpContext.Current.Response.ClearHeaders();

			HttpContext.Current.Response.StatusCode = (int)data.StatusCode;
			HttpContext.Current.Response.ContentType = "application/json";
			HttpContext.Current.Response.Write(LeadManagementHelper.Serialize(data));
			HttpContext.Current.Response.End();
		}

		public override async Task ProcessRequestAsync(HttpContext context)
		{
			ApplicationUser curLoginUser;
			var httpRequest = context.Request;

	        try
	        {
		        curLoginUser = AuthenticationManager.CurrentUser;
				
		        if (curLoginUser == null)
			        throw new CRMException("User not authenticated");
	        }
			catch (Exception ex)
	        {
				var exception = ex is CRMException ? ex : new CRMException("Service Proxy Handler: getting user session error.", ex);
				HandleError(new BeginProcessExecutionData(false, exception, 403, context, null));
				return;
			}

	        string uriString;

			try
			{
                switch (context.Request["service"].ToLower())
                {
	                case "awsservice":
		                uriString = string.Format("{0}/{1}?IdAppUser={2}&Token={3}&IdAppUserContext={4}", LeadManagementHelper.FileServiceUrl, context.Request["method"], curLoginUser.IdAppUser, curLoginUser.Token, curLoginUser.CurrentContext.IdAppUserContext);
		                break;
	                case "mailer":
						var websiteSettings = await WebsiteSettingsBL.GetWebsiteSettingsAsync();
						uriString = string.Format("{0}/{1}?IdAppUser={2}&Token={3}&IdAppUserContext={4}", websiteSettings.EmailServiceUrl, context.Request["method"], curLoginUser.IdAppUser, curLoginUser.Token, curLoginUser.CurrentContext.IdAppUserContext);
		                break;
	                default:
		                throw new Exception("Wrong Service Parameter");
                }
            }
            catch (Exception ex)
            {
				var exception = new CRMException($"Service Proxy Handler BeginProcessRequest: {context.Request["service"]}", ex);
				HandleError(new BeginProcessExecutionData(false, exception, 400, context, null));
				return;
			}

			// if the request contains query string parameters, we need to add them to the utility proxy URL call
			uriString += httpRequest.QueryString.Count > 0
		        ? "&" + string.Join("&", httpRequest.QueryString.AllKeys.Select(key =>
					{
						// do not allow idappuser and token query string parameters from the incoming request (these are added based on the currently logged in user)
						if (key.Equals("idappuser", StringComparison.CurrentCultureIgnoreCase) ||
							key.Equals("token", StringComparison.CurrentCultureIgnoreCase) ||
							key.Equals("method", StringComparison.CurrentCultureIgnoreCase) ||
							key.Equals("service", StringComparison.CurrentCultureIgnoreCase))
							return "";

						return key + "=" + httpRequest.QueryString[key];
					}))
		        : "";

            // create an HttpWebRequest to send the URL on the utility and process results.
            var utilityProxyRequest = (HttpWebRequest)WebRequest.Create(uriString);
			// use the same method
            utilityProxyRequest.Method = httpRequest.HttpMethod;
			// apply the same headers
	        utilityProxyRequest.SetProxyHeadersFromCollection(httpRequest.Headers);

			// set the body of ProxyRequest for POST requests to the proxy.
			try
            {
				// set content length
				utilityProxyRequest.ContentLength = httpRequest.InputStream.Length;
				
				//bypass certificate errors as GTS is in control of the services
				utilityProxyRequest.ServerCertificateValidationCallback = (sender, certificate, chain, errors) => true;
				
				// if any contents in the input stream
				if (httpRequest.InputStream.Length > 0)
                {
					// copy the request stream from the current request to the proxy request
                    using (var utilityProxyRequestStream = utilityProxyRequest.GetRequestStream())
                    {
						httpRequest.InputStream.CopyTo(utilityProxyRequestStream);
                    }
                }
            }
			catch(Exception ex)
            {
				var exception = new CRMException("Error generating proxy request.", ex);
				HandleError(new BeginProcessExecutionData(false, exception, 500, context, utilityProxyRequest));
				return;
			}

			string result;
			try
			{
				using (var response = utilityProxyRequest.GetResponse())
				{
					using (var reader = new StreamReader(response.GetResponseStream()))
					{
						result = reader.ReadToEnd();
					}
				}
			}
			catch (Exception ex)
			{
				var exception = new CRMException("Error getting the response from proxy request.", ex);
				HandleError(new BeginProcessExecutionData(false, exception, 500, context, utilityProxyRequest));
				return;
			}

			context.Response.Write(result);
			context.Response.End();
		}


		public void EndProcessRequest(IAsyncResult result)
		{
			var beginProcessExecutionData = (BeginProcessExecutionData) result.AsyncState;
			var httpResponse = beginProcessExecutionData.RequestContext.Response;
			var utilityProxyRequest = beginProcessExecutionData.UtilityProxyRequest;


			// if any errors encountered
			if (!beginProcessExecutionData.Success)
			{
				// if any exception reported, log it
				if (beginProcessExecutionData.Exception != null)
					ExceptionLogger.LogInfo(new CRMException(utilityProxyRequest != null ? $"Service Proxy Handler Uri: {utilityProxyRequest.RequestUri.AbsoluteUri}" : null, beginProcessExecutionData.Exception));

				// send the response back to the client
				httpResponse.StatusCode = beginProcessExecutionData.StatusCode ?? 500;
				httpResponse.Write(beginProcessExecutionData.Exception == null ? "There was an error with the request" : beginProcessExecutionData.Exception.Message);
				httpResponse.End();

				return;
			}

			try
			{
				// get the response from the NodeJS call
				using (var utilityProxyCallResponse = (HttpWebResponse) utilityProxyRequest.EndGetResponse(result))
				{
					// set the response values based on received values
					httpResponse.StatusCode = (int) utilityProxyCallResponse.StatusCode;
					httpResponse.StatusDescription = utilityProxyCallResponse.StatusDescription;
					httpResponse.ContentType = utilityProxyCallResponse.ContentType;

					// get all other headers
					httpResponse.Headers.Add(utilityProxyCallResponse.Headers);

					// write the response
					using (var responseStream = utilityProxyCallResponse.GetResponseStream())
					{
						// ReSharper disable once UseNullPropagation
						if (responseStream != null) 
							responseStream.CopyTo(httpResponse.OutputStream);
					}

					// close the response
					utilityProxyCallResponse.Close();
				}

				// close the response
				httpResponse.End();
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException($"Service Proxy Handler Uri: {utilityProxyRequest.RequestUri.AbsoluteUri}", ex));
				
				httpResponse.StatusCode = 500;
				httpResponse.Write(ex.Message);
				httpResponse.End();
            }
        }

		public override void ProcessRequest(HttpContext context)
        {
            throw new NotImplementedException();
        }
    }



	public static class ServiceProxyHelpers
	{
		public static void SetProxyHeadersFromCollection(this HttpWebRequest request, NameValueCollection headers)
		{
			foreach (string headerName in headers)
			{
				var headerValue = headers[headerName];
				
				// based on the header name, check if this is a restricted header in which case we need to set it
				// using the property, or if this is a regular header in which case we add it directly to the headers collection
				switch (headerName)
				{
					case "Accept":
						request.Accept = headerValue;
						break;
					case "Connection":
						// skip
						break;
					case "Content-Length":
						// skip
						break;
					case "Content-Type":
						request.ContentType = headerValue;
						break;
					case "Date":
						// skip
						break;
					case "Expect":
						request.Expect = headerValue;
						break;
					case "Host":
						// skip
						break;
					case "If-Modified-Since":
						// skip
						break;
					case "Keep-Alive":
						// skip
						break;
					case "Proxy-Connection":
						// skip
						break;
					case "Range":
						// skip
						break;
					case "Referer":
						request.Referer = headerValue;
						break;
					case "Transfer-Encoding":
						request.TransferEncoding = headerValue;
						break;
					case "User-Agent":
						request.UserAgent = headerValue;
						break;
					default:
						// if this is not a restricted header, go ahead and add it directly
						request.Headers.Add(headerName, headerValue);
						break;
				}
			}
		}
	}
}