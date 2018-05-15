using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Saml.XpressDocs
{
	public interface IHttpRequestor
	{
		Task<string> GetPostResponseContentsAsync(string requestUri, string postData);
	}
}