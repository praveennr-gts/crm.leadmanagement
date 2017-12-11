using System.Web;
using Gabriels.PerformanceTools.PhotoProxy;

namespace LeadManagement.Utilities
{
	public class LocalImageReader: PhotoProxyPage
	{
		public override void ProcessRequest(HttpContext context)
		{
			string x = "1";
			x += "1";
			string y = x;

			base.ProcessRequest(context);
		}
	}
}