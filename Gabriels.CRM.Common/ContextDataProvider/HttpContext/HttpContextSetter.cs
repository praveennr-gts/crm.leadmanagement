using Gabriels.CRM.Common.HttpContextInfo;

namespace Gabriels.CRM.Common.ContextDataProvider.HttpContext
{
	public class HttpContextSetter : IContextSetter
	{
		private readonly IHttpContextInfoProvider _httpContextInfoProvider;

		public HttpContextSetter(IHttpContextInfoProvider httpContextInfoProvider)
		{
			_httpContextInfoProvider = httpContextInfoProvider;
		}

		public bool SetData(string key, object value)
		{
			if (_httpContextInfoProvider.Current == null) return false;

			_httpContextInfoProvider.Current.Items[key] = value;
			
			return true;
		}
	}
}
