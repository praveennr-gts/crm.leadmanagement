using System.Collections.Generic;
using System.Linq;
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
			if (_httpContextInfoProvider.Current == null || _httpContextInfoProvider.Current.Session == null) return false;

			_httpContextInfoProvider.Current.Session.Remove(key);

			return true;
		}

		public IEnumerable<string> GetAllKeys()
		{
			if (_httpContextInfoProvider.Current == null || _httpContextInfoProvider.Current.Session == null)
			{
				return new List<string>();
			}

			var keys = new List<string>();

			var enumerator = _httpContextInfoProvider.Current.Session.Keys.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current != null) keys.Add(enumerator.Current.ToString());
			}

			return keys;
		}
	}
}
