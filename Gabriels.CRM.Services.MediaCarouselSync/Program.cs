using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Services.MediaCarouselSync.Hosting;
using log4net.Config;
using System;
using System.Linq;
using System.ServiceProcess;

namespace Gabriels.CRM.Services.MediaCarouselSync
{
	internal static class Program
	{
		/// <summary>
		/// Entry point. The SCM starts the exe with no arguments; --console runs it interactively
		/// for development without installing it.
		/// </summary>
		private static int Main(string[] args)
		{
			// log4net first, so anything thrown during startup is recorded.
			XmlConfigurator.Configure();

			try
			{
				var runAsConsole = args.Any(argument =>
					                   string.Equals(argument, "--console", StringComparison.OrdinalIgnoreCase)
					                   || string.Equals(argument, "-c", StringComparison.OrdinalIgnoreCase))
				                   || Environment.UserInteractive;

				if (runAsConsole)
				{
					RunAsConsole();
				}
				else
				{
					ServiceBase.Run(new ServiceBase[] { new MediaCarouselSyncService() });
				}

				return 0;
			}
			catch (Exception exception)
			{
				ExceptionLogger.LogException(new CRMException("MediaCarouselSync: fatal error in Main.", exception));
				return 1;
			}
		}

		private static void RunAsConsole()
		{
			Console.WriteLine("MediaCarouselSync running in console mode. Ctrl+C to stop.");
			var service = new MediaCarouselSyncService();

			// OnStart and OnStop are protected on ServiceBase.
			InvokeProtected(service, "OnStart", new object[] { new string[0] });

			var stopRequested = new System.Threading.ManualResetEventSlim(false);
			Console.CancelKeyPress += (sender, eventArgs) =>
			{
				eventArgs.Cancel = true;
				stopRequested.Set();
			};

			stopRequested.Wait();

			Console.WriteLine("Stopping...");
			InvokeProtected(service, "OnStop", null);
			Console.WriteLine("Stopped.");
		}

		private static void InvokeProtected(object instance, string methodName, object[] parameters)
		{
			var method = instance.GetType().GetMethod(methodName,
				System.Reflection.BindingFlags.Instance
				| System.Reflection.BindingFlags.NonPublic
				| System.Reflection.BindingFlags.Public);
			method?.Invoke(instance, parameters);
		}
	}
}
