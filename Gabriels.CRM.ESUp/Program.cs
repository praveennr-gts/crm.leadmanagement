using System.Collections.Generic;
using Autofac;
using Gabriels.CRM.ESUp.MigrationCore;
using Gabriels.CRM.ModuleContainer;
using LeadManagement;

namespace Gabriels.CRM.ESUp
{
	class Program
	{
		static void Main(string[] args)
		{
			Container.Initialize(new List<Module> { new ESUpModule() });

			var migrationHandler = Container.Resolve<IMigrationHandler>();

			var success =  migrationHandler.Rollout().Result;

			if (!success)
			{
				migrationHandler.Rollback();
			}
		}
	}
}
