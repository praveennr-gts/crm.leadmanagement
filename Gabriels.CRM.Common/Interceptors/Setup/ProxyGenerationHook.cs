using System;
using System.Reflection;
using Castle.DynamicProxy;

namespace Gabriels.CRM.Common.Interceptors.Setup
{
	[Serializable]
	public class ProxyGenerationHook : IProxyGenerationHook
	{
		public void MethodsInspected()
		{
		}

		public bool ShouldInterceptMethod(Type type, MethodInfo methodInfo)
		{
			return true;
		}

		public void NonProxyableMemberNotification(Type type, MemberInfo memberInfo)
		{
		}

		public override int GetHashCode()
		{
			return -1;
		}

		public override bool Equals(object obj)
		{
			return obj is ProxyGenerationHook;
		}
	}
}
