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
		private static ILog Logger;

		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		static void Main()
		{
			XmlConfigurator.Configure();
			Logger = LogManager.GetLogger("MonitorExceptionLogger");

			TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
			AsyncContext.Run(() => MainAsync());
			//Gabriels.CRM.ModuleContainer.Container.Initialize(new List<Module> { new MonitorModule() });

			//ServiceBase[] ServicesToRun;
			//ServicesToRun = new ServiceBase[]
			//{
			//	new ContactMonitorService()
			//};
			//ServiceBase.Run(ServicesToRun);
		}

		static void TaskScheduler_UnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
		{
			Logger.Error("UnobservedTaskException", e.Exception);
		}

		static async Task MainAsync()
		{
			await Task.Run(async () =>
			{
				Gabriels.CRM.ModuleContainer.Container.Initialize(new List<Module> { new MonitorModule() });

				ServiceBase[] ServicesToRun;
				ServicesToRun = new ServiceBase[]
				{
				new ContactMonitorService()
				};
				ServiceBase.Run(ServicesToRun);
				
				//var contactMonitorService = new ContactMonitorService();
				//contactMonitorService.Initialize();
				//await contactMonitorService.Execute();
			});
		}
	}
}
