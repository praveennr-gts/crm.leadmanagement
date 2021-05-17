using Gabriels.CRM.Common.HttpContextInfo;

namespace Gabriels.CRM.Common.ContextDataProvider.HttpContext
{
	public class HttpContextRemover : IContextRemover
	{
		private readonly IHttpContextInfoProvider _httpContextInfoProvider;

		public HttpContextRemover(IHttpContextInfoProvider httpContextInfoProvider)
		{
			_httpContextInfoProvider = httpContextInfoProvider;
		}

		public bool RemoveData(string key)
		{
			if (_httpContextInfoProvider.Current == null || !_httpContextInfoProvider.Current.Items.ContainsKey(key)) return false;

			_httpContextInfoProvider.Current.Items.Remove(key);

			return true;
		}
	}
}
