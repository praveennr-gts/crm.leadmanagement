namespace Gabriels.CRM.Common.ContextDataProvider
{
	public interface IDynamicDataProviderFactory
	{
		dynamic CacheDataProvider { get; set; }
		dynamic HttpDataProvider { get; set; }
		dynamic SessionDataProvider { get; set; }
		dynamic StaticDataProvider { get; set; }
	}
}