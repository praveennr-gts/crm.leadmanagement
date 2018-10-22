using System;
using System.Collections.Generic;
using Gabriels.CRM.ESUp.Migration._4._7._0;

namespace Gabriels.CRM.ESUp.MigrationCore
{
	public class MigrationHandler : IMigrationHandler
	{
		public bool Rollout()
		{
			var result = true;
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
					result = false;
				}
			}
			return result;
		}

		public bool Rollback()
		{
			throw new NotImplementedException();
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