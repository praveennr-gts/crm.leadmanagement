using System;
using System.Text;
using log4net;

namespace Gabriels.CRM.Common.Logging
{
	public class ExceptionLogger
	{
		#region Fields

		private static readonly ILog Log;

		#endregion

		#region Constructor
		static ExceptionLogger()
		{
			Log = LogManager.GetLogger("CRMExceptionLogger");
		}
		#endregion

		#region Log Exception
		public static string BuildExceptionMessage(CRMException CRMException)
		{
			var sb = new StringBuilder(FormatExceptionDetails(CRMException));

			return sb.ToString();
		}

		public static void LogException(CRMException CRMException)
		{
			if (!Log.IsErrorEnabled) return;

			var message = BuildExceptionMessage(CRMException);

			Log.Error(message);
		}

		public static void LogDebugError(CRMException CMSException)
		{
			if (!Log.IsDebugEnabled) return;

			var message = BuildExceptionMessage(CMSException);

			Log.Debug(message);
		}

		public static void LogInfo(CRMException CRMException)
		{
			if (!Log.IsInfoEnabled) return;

			var message = BuildExceptionMessage(CRMException);

			Log.Info(message);
		}

		public static void LogInfo(Func<string> messageFunc)
		{
			if (!Log.IsInfoEnabled || messageFunc == null) return;

			var message = BuildExceptionMessage(new CRMException(messageFunc()));

			Log.Info(message);
		}

		#endregion

		#region FormatExceptionDetails
		public static string FormatExceptionDetails(CRMException CRMException)
		{
			var sb = new StringBuilder();

			CRMException.PopulateFields();

			sb.AppendLine(CRMException.ExceptionMessage);

			return sb.ToString();
		}
		#endregion
	}
}