using Autofac;
using log4net;
using log4net.Config;
using Nito.AsyncEx;
using System.Collections.Generic;
using System.ServiceProcess;
using System.Threading.Tasks;

namespace Gabriels.CRM.Monitor
{
	static class Program
	{
		private static ILog _logger;

		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		static void Main()
		{
			XmlConfigurator.Configure();
			_logger = LogManager.GetLogger("MonitorExceptionLogger");

			TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
			AsyncContext.Run(MainAsync);
		}

		static void TaskScheduler_UnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
		{
			_logger.Error("UnobservedTaskException", e.Exception);
		}

		static async Task MainAsync()
		{
			await Task.Run(async () =>
			{
				ModuleContainer.Container.Initialize(new List<Module> {new MonitorModule()});

				var servicesToRun = new ServiceBase[]
				{
					new ContactMonitorService()
				};
				ServiceBase.Run(servicesToRun);
			});
		}
	}
}