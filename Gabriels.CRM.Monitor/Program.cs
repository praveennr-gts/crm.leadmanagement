using System;
using Autofac;
using log4net;
using log4net.Config;
using Nito.AsyncEx;
using System.Collections.Generic;
using System.Configuration;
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

			//TODO - Refactor ConfigurationManager.AppSettings usage: This needs to be moved in a Configuration Provider => see CRMListingsSqlConfigurationProvider as an example

			var serviceId = ConfigurationManager.AppSettings["ServiceId"];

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

				x.SetDescription($"CRM - Contact Monitor {serviceId}");                   
				x.SetDisplayName($"CRM - Contact Monitor {serviceId}");                                  
				x.SetServiceName($"CRM - Contact Monitor {serviceId}");                                 
			});                                                             

			var exitCode = (int)Convert.ChangeType(rc, rc.GetTypeCode());  
			Environment.ExitCode = exitCode;
		}
	}
}