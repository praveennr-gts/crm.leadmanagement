using System;

namespace Gabriels.CRM.Common.Interceptors.Attributes
{
	[AttributeUsage(AttributeTargets.Method , AllowMultiple = false)]
	public class BypassCacheAttribute : Attribute
	{
		public BypassCacheAttribute() { }
	}
}
