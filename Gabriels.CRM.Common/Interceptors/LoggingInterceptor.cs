using System;
using Castle.DynamicProxy;
using Gabriels.CRM.Common.Logging;

namespace Gabriels.CRM.Common.Interceptors
{
	[Serializable]
	public class LoggingInterceptor : IInterceptor
	{
		public void Intercept(IInvocation invocation)
		{
			try
			{
				invocation.Proceed();
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(ex));
				throw;
			}
		}
	}
}
