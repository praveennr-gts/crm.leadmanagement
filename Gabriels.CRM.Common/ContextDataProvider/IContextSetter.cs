namespace Gabriels.CRM.Common.ContextDataProvider
{
	public interface IContextSetter
	{
		bool  SetData(string key, object value);
		void RemoveData(string key);
	}
}