using System;
using System.Web;

namespace LeadManagement.sso
{
	/// <summary>
	/// Summary description for SAMLHandler
	/// </summary>
	public class SAMLHandler : IHttpAsyncHandler
	{
		public IAsyncResult BeginProcessRequest(HttpContext context, AsyncCallback cb, object extraData)
		{
			throw new NotImplementedException();
		}

		public void EndProcessRequest(IAsyncResult result)
		{
			throw new NotImplementedException();
		}

		public void ProcessRequest(HttpContext context)
		{
			throw new NotImplementedException();
		}

		public bool IsReusable
		{
			get
			{
				return true;
			}
		}
	}
}