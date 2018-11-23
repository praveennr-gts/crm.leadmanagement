namespace Gabriels.CRM.Common.ContextDataProvider
{
	public interface IContextGetter
	{
		object GetData(string key);
	}
}