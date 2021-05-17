using Gabriels.CRM.Common.HttpContextInfo;

namespace Gabriels.CRM.Common.ContextDataProvider.HttpContext
{
	public class HttpContextGetter : IContextGetter
	{
		private readonly IHttpContextInfoProvider _httpContextInfoProvider;

		public HttpContextGetter(IHttpContextInfoProvider httpContextInfoProvider)
		{
			_httpContextInfoProvider = httpContextInfoProvider;
		}

		public object GetData(string key)
		{
			return _httpContextInfoProvider.Current != null ? _httpContextInfoProvider.Current.Items.ContainsKey(key) ? _httpContextInfoProvider.Current.Items[key] : null : null;
		}
	}
}
