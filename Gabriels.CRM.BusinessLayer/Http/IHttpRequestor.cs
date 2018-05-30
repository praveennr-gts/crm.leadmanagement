using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Http
{
	public interface IHttpRequestor
	{
		Task<string> GetPostResponseContentsAsync(string requestUri, string postData);
	}
}