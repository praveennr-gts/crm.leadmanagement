namespace Gabriels.CRM.BusinessLayer.ContextDataProvider
{
	public interface IDynamicDataProviderFactory
	{
		dynamic DynamicCacheDataProvider { get; set; }
		dynamic DynamicHttpDataProvider { get; set; }
		dynamic DynamicSessionDataProvider { get; set; }
		dynamic DynamicStaticDataProvider { get; set; }
	}
}