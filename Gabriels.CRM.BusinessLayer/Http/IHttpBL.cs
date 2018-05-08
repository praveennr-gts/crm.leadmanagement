using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Saml.XpressDocs
{
	public interface IHttpBL
	{
		Task<string> GetPostResponseContentsAsync(string requestUri, string postData);
	}
}