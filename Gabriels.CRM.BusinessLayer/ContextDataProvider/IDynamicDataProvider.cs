using System.Collections.Generic;
using System.Dynamic;

namespace Gabriels.CRM.BusinessLayer.ContextDataProvider
{
	public interface IDynamicDataProvider
	{
		object GetData(string key);
		void SetData(string key, object value);
		IEnumerable<string> GetDynamicMemberNames();

		bool TryGetMember(GetMemberBinder binder, out object result);
		bool TrySetMember(SetMemberBinder binder, object value);
		object this[string key] { get; set; }
	}
}