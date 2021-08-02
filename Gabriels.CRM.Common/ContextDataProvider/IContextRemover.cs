using System.Collections.Generic;

namespace Gabriels.CRM.Common.ContextDataProvider
{
	public interface IContextRemover
	{
		bool RemoveData(string key);
		IEnumerable<string> GetAllKeys();
	}
}