using System.Collections.Generic;
using System.Linq;

namespace Gabriels.CRM.Common.ContextDataProvider.SessionContext
{
	public class SessionContextRemover : IContextRemover
	{
		public bool RemoveData(string key)
		{
			if (System.Web.HttpContext.Current == null || System.Web.HttpContext.Current.Session == null) return false;

			System.Web.HttpContext.Current.Session.Remove(key);

			return true;
		}

		public IEnumerable<string> GetAllKeys()
		{
			if (System.Web.HttpContext.Current == null || System.Web.HttpContext.Current.Session == null)
			{
				return new List<string>();
			}

			var keys = new List<string>();

			var enumerator = System.Web.HttpContext.Current.Session.Keys.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current != null) keys.Add(enumerator.Current.ToString());
			}

			return keys;
		}
	}
}
