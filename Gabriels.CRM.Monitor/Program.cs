using System;
using Autofac;
using log4net;
using log4net.Config;
using Nito.AsyncEx;
using System.Collections.Generic;
using System.ServiceProcess;
using System.Threading.Tasks;
using Topshelf;

namespace Gabriels.CRM.Monitor
{
	static class Program
	{
		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		static void Main()
		{
			XmlConfigurator.Configure();

			ModuleContainer.Container.Initialize(new List<Module> { new MonitorModule() });

			var rc = HostFactory.Run(x =>                                  
			{
				x.Service<ContactMonitorService>(s =>                                   
				{
					s.ConstructUsing(name => new ContactMonitorService());                
					s.WhenStarted(tc => tc.Start());                         
					s.WhenStopped(tc => tc.Stop());                          
				});
				x.RunAsLocalSystem();                                       

				x.SetDescription("CRM - Contact Monitor");                   
				x.SetDisplayName("CRM - Contact Monitor");                                  
				x.SetServiceName("CRM - Contact Monitor");                                 
			});                                                             

			var exitCode = (int)Convert.ChangeType(rc, rc.GetTypeCode());  
			Environment.ExitCode = exitCode;
		}
	}
}