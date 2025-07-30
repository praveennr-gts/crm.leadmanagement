using System.Collections.Generic;
using System.Dynamic;

namespace Gabriels.CRM.Common.ContextDataProvider
{
	public class DynamicDataProvider : DynamicObject, IDynamicDataProvider
	{
		private readonly IContextSetter _contextSetter;
		private readonly IContextGetter _contextGetter;

		private readonly HashSet<string> keysSet;

		public DynamicDataProvider(IContextGetter contextGetter, IContextSetter contextSetter)
		{
			_contextGetter = contextGetter;
			_contextSetter = contextSetter;

			keysSet = new HashSet<string>();
		}

		public object GetData(string key)
		{
			return _contextGetter.GetData(key);
		}

		public void SetData(string key, object value)
		{
			_contextSetter.SetData(key, value);
		}

		public void Remove(string key)
		{
			_contextSetter.RemoveData(key);
			keysSet.Remove(key);
		}

		public override IEnumerable<string> GetDynamicMemberNames()
		{
			return keysSet;
		}

		public override bool TryGetMember(GetMemberBinder binder, out object result)
		{
			result = _contextGetter.GetData(binder.Name);
			return true;
		}

		public override bool TrySetMember(SetMemberBinder binder, object value)
		{
			var name = binder.Name;
			if (!keysSet.Contains(name)) keysSet.Add(name);

			_contextSetter.SetData(binder.Name, value);

			return true;
		}

		public object this[string key]
		{
			get
			{
				return GetData(key);
			}
			set
			{
				SetData(key, value);
			}
		}
	}
}
