using Gabriels.CRM.BusinessLayer.WebsiteSettings;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadManagement;
using System;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.SessionState;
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



	public class ServiceProxy : IHttpAsyncHandler, IReadOnlySessionState
	{
		public IWebsiteSettingsBL WebsiteSettingsBL { get; set; }

		public bool IsReusable
		{
			get
			{
				// ReSharper disable once ConvertPropertyToExpressionBody
				return true;
			}
		}

		public IAsyncResult BeginProcessRequest(HttpContext context, AsyncCallback cb, object extraData)
		{
			var curLoginUser = AuthenticationManager.CurrentUser;
			var httpRequest = context.Request;
			var httpMethod = httpRequest.HttpMethod;
			var pService = context.Request["service"];
			var pMethod = context.Request["method"];

			// ByPass User authentication for new agent registration integration with Affinity
			// same bypass for Affinity Website Preview
			if (!(pService.Equals("adminapi", StringComparison.OrdinalIgnoreCase) &&
			      pMethod.Equals("api/agent", StringComparison.OrdinalIgnoreCase) &&
			      httpMethod.Equals("POST", StringComparison.OrdinalIgnoreCase)) &&
			    !(pService.Equals("adminpreview", StringComparison.OrdinalIgnoreCase) &&
			      httpMethod.Equals("POST", StringComparison.OrdinalIgnoreCase)))
			{
				try
				{
					if (curLoginUser == null)
					{
						throw new CRMException("User not authenticated");
					}
				}
				catch (Exception ex)
				{
					var exception = ex is CRMException
						? ex
						: new CRMException("Service Proxy Handler: getting user session error.", ex);
					return new Action(() => { }).BeginInvoke(cb,
						new BeginProcessExecutionData(false, exception, 403, context, null));
				}
			}

			string uriString;
			var siteSettings = WebsiteSettingsBL.GetWebsiteSettingsAsync().Result;
			try
			{
				switch (pService.ToLower())
				{
					case "awsservice":
						uriString = $"{LeadManagementHelper.FileServiceUrl}/{pMethod}?IdAppUser={curLoginUser.IdAppUser}&Token={curLoginUser.Token}&IdAppUserContext={curLoginUser.CurrentContext.IdAppUserContext}&";
						break;
					case "mailer":
						uriString = $"{siteSettings.EmailServiceUrl}/{pMethod}?IdAppUser={curLoginUser.IdAppUser}&Token={curLoginUser.Token}&IdAppUserContext={curLoginUser.CurrentContext.IdAppUserContext}&";
						break;
					case "adminapi":
						uriString = $"{LeadManagementHelper.AdminAPIUrl}/{pMethod}?";
						break;
					case "adminpreview":
						uriString = $"{LeadManagementHelper.AdminPreviewUrl}/{pMethod}?";
						break;
					default:
						throw new Exception("Wrong Service Parameter");
				}
			}
			catch (Exception ex)
			{
				var exception = new CRMException($"Service Proxy Handler BeginProcessRequest: {pService}", ex);
				return new Action(() => { }).BeginInvoke(cb,
					new BeginProcessExecutionData(false, exception, 400, context, null));
			}

			// if the request contains query string parameters, we need to add them to the utility proxy URL call
			var queryStringKeys = httpRequest.QueryString.AllKeys.Where(key =>
				!key.Equals("idappuser", StringComparison.CurrentCultureIgnoreCase) &&
				!key.Equals("token", StringComparison.CurrentCultureIgnoreCase) &&
				!key.Equals("method", StringComparison.CurrentCultureIgnoreCase) &&
				!key.Equals("service", StringComparison.CurrentCultureIgnoreCase)).ToList();

			if (queryStringKeys.Any())
			{
				uriString += $"{string.Join("&", queryStringKeys.Select(key => $"{key}={httpRequest.QueryString[key]}"))}";
			}

			// create an HttpWebRequest to send the URL on the utility and process results.
			var utilityProxyRequest = (HttpWebRequest) WebRequest.Create(uriString);
			// use the same method
			utilityProxyRequest.Method = httpMethod;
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
			catch (Exception ex)
			{
				var exception = new CRMException("Error generating proxy request.", ex);
				return new Action(() => { }).BeginInvoke(cb,
					new BeginProcessExecutionData(false, exception, 500, context, utilityProxyRequest));
			}

			// begin get response from the request to NodeJs
			return utilityProxyRequest.BeginGetResponse(cb,
				new BeginProcessExecutionData(true, null, null, context, utilityProxyRequest));
		}


		public void EndProcessRequest(IAsyncResult result)
		{
			var beginProcessExecutionData = (BeginProcessExecutionData)result.AsyncState;
			var httpResponse = beginProcessExecutionData.RequestContext.Response;
			var utilityProxyRequest = beginProcessExecutionData.UtilityProxyRequest;

			// if any errors encountered
			if (!beginProcessExecutionData.Success)
			{
				// if any exception reported, log it
				if (beginProcessExecutionData.Exception != null)
				{
					ExceptionLogger.LogInfo(new CRMException(utilityProxyRequest != null
						? $"Service Proxy Handler Uri: {utilityProxyRequest.RequestUri.AbsoluteUri}"
						: null, beginProcessExecutionData.Exception));
				}

				// send the response back to the client
				httpResponse.StatusCode = beginProcessExecutionData.StatusCode ?? 500;
				httpResponse.Write(beginProcessExecutionData.Exception == null
					? "There was an error with the request"
					: beginProcessExecutionData.Exception.Message);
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

					// remove "Transfer-Encoding" from response headers
					utilityProxyCallResponse.Headers.Remove(HttpResponseHeader.TransferEncoding);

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
			catch (WebException webException)
			{
				var exceptionText = $"Service Proxy Handler Uri: {utilityProxyRequest.RequestUri.AbsoluteUri}";

				var responseStream = webException.Response?.GetResponseStream();
				if (responseStream != null)
				{
					string pageContent = new StreamReader(responseStream).ReadToEnd();
					exceptionText += " :: " + Environment.NewLine + pageContent;
				}

				ExceptionLogger.LogException(new CRMException(exceptionText, webException));

				httpResponse.StatusCode = 500;
				httpResponse.Write(webException.Message);
				httpResponse.End();
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException($"Service Proxy Handler Uri: {utilityProxyRequest.RequestUri.AbsoluteUri}", ex));

				httpResponse.StatusCode = 500;
				httpResponse.Write(ex.Message);
				httpResponse.End();
			}
		}

		public void ProcessRequest(HttpContext context)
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