namespace Gabriels.CRM.BusinessLayer.ContextDataProvider
{
	public interface IContextGetter
	{
		object GetData(string key);
	}
}