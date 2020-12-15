using Autofac;
using Gabriels.CRM.ESUp.MigrationCore;
using Gabriels.CRM.ModuleContainer;
using LeadManagement;
using log4net.Config;
using Nito.AsyncEx;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.ESUp
{
	class Program
	{
		static void Main()
		{
			XmlConfigurator.Configure();

			TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
			AsyncContext.Run(MainAsync);
		}

		static void TaskScheduler_UnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
		{
		}

		static async Task MainAsync()
		{
			Container.Initialize(new List<Module> {new ESUpModule()});

			var migrationHandler = Container.Resolve<IMigrationHandler>();
			var success = await migrationHandler.RollOut();
			if (!success)
			{
				await migrationHandler.Rollback();
			}
		}
	}
}