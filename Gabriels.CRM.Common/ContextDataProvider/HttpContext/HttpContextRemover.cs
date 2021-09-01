using System.Collections.Generic;

namespace Gabriels.CRM.Common.ContextDataProvider.HttpContext
{
	public class HttpContextRemover : IContextRemover
	{
		public bool RemoveData(string key)
		{
			if (System.Web.HttpContext.Current == null || !System.Web.HttpContext.Current.Items.Contains(key)) return false;

			System.Web.HttpContext.Current.Items.Remove(key);

			return true;
		}

		public IEnumerable<string> GetAllKeys()
		{
			var keys = new List<string>();

			var enumerator = System.Web.HttpContext.Current.Items.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Key != null) keys.Add(enumerator.Key.ToString());
			}

			return keys;
		}
	}
}
