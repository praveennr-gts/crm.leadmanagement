using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac;
using Gabriels.CRM.ESUp.MigrationCore;
using Gabriels.CRM.ModuleContainer;
using LeadManagement;
using Nito.AsyncEx;

namespace Gabriels.CRM.ESUp
{
	class Program
	{
		static void Main(string[] args)
		{
			TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
			AsyncContext.Run(() => MainAsync());
		}

		static void TaskScheduler_UnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
		{
			
		}

		static async Task MainAsync()
		{
			Container.Initialize(new List<Module> { new ESUpModule() });

			var migrationHandler = Container.Resolve<IMigrationHandler>();

			var success = await migrationHandler.Rollout();

			if (!success)
			{
				await migrationHandler.Rollback();
			}

		}
	}
}
