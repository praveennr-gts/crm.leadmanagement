using System.Collections.Generic;
using Gabriels.CRM.Common.HttpContextInfo;
using System.Linq;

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

		public IEnumerable<string> GetAllKeys()
		{
			return _httpContextInfoProvider.Current.Items.Keys.ToList().ConvertAll(item => (string)item);
		}
	}
}
