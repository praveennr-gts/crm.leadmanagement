using System;
using System.Collections.Generic;
using Gabriels.CRM.ESUp.Migration._4._7._0;

namespace Gabriels.CRM.ESUp.MigrationCore
{
	public class MigrationHandler : IMigrationHandler
	{
		public bool PerformMigration()
		{
			var migrationCodes = GetMigrationCodes();

			foreach (var migrationCode in migrationCodes)
			{
				try
				{
					migrationCode.Rollout();

					MarkMigrationCode(migrationCode);

				}
				catch (Exception)
				{
					migrationCode.Rollback();
					return false;
				}
			}
			return true;
		}

		public IEnumerable<IMigrationCode> GetMigrationCodes()
		{
			return new List<IMigrationCode> { new _20181018_01_migrate_all_contacts_to_es() };
		}

		public void MarkMigrationCode(IMigrationCode migrationCode)
		{
		}
	}
}