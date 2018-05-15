namespace Gabriels.CRM.BusinessLayer.ContextDataProvider
{
	public interface IContextSetter
	{
		bool  SetData(string key, object value);
	}
}