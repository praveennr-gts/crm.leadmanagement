namespace Gabriels.CRM.Common.ContextDataProvider
{
	public interface IContextRemoverFactory
	{
		IContextRemover CacheDataRemover { get; set; }
		IContextRemover HttpDataRemover { get; set; }
		IContextRemover SessionDataRemover { get; set; }
		IContextRemover StaticDataRemover { get; set; }
	}
}