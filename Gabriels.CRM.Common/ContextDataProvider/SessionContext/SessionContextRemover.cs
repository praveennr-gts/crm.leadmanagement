using Gabriels.CRM.Common.HttpContextInfo;

namespace Gabriels.CRM.Common.ContextDataProvider.SessionContext
{
	public class SessionContextRemover : IContextRemover
	{
		private readonly IHttpContextInfoProvider _httpContextInfoProvider;

		public SessionContextRemover(IHttpContextInfoProvider httpContextInfoProvider)
		{
			_httpContextInfoProvider = httpContextInfoProvider;
		}

		public bool RemoveData(string key)
		{
			if (_httpContextInfoProvider.Current?.Session == null) return false;

			_httpContextInfoProvider.Current.Session.Remove(key);

			return true;
		}
	}
}
