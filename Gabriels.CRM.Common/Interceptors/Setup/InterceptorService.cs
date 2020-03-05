using Castle.DynamicProxy;

namespace Gabriels.CRM.Common.Interceptors.Setup
{
	public class InterceptorService
	{
		public const string Security = "security";
		public const string Tracing = "tracing";
		public const string Caching = "caching";

		public static readonly ProxyGenerationOptions ProxyGenerationOptions = new ProxyGenerationOptions(new ProxyGenerationHook())
		{
			Selector = new InterceptorSelector()
		};
	}
}
