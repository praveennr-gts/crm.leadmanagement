//using Gabriels.CRM.ESUp.Migration._4._10._0;
//using Gabriels.CRM.ESUp.Migration._4._11._0;
//using Gabriels.CRM.ESUp.Migration._4._12._0;
//using Gabriels.CRM.ESUp.Migration._4._13._0;
//using Gabriels.CRM.ESUp.Migration._4._21._1;
//using Gabriels.CRM.ESUp.Migration._4._44._0;
//using Gabriels.CRM.ESUp.Migration._4._7._0;
//using Gabriels.CRM.ESUp.Migration._6._6._0;
using Gabriels.CRM.ESUp.Migration._6._9._0;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.ESUp.Migration._4._7._0;

namespace Gabriels.CRM.ESUp.MigrationCore
{
	public class MigrationHandler : IMigrationHandler
	{
		public async Task<bool> RollOut()
		{
			var result = true;
			var migrationCodes = GetMigrationCodes();

			foreach (var migrationCode in migrationCodes)
			{
				try
				{
					await migrationCode.RollOut();

					MarkMigrationCode(migrationCode);

				}
				catch (Exception ex)
				{
					await migrationCode.Rollback();
					result = false;
				}
			}
			return result;
		}

		public async Task<bool> Rollback()
		{
			throw new NotImplementedException();
		}

		public IEnumerable<IMigrationCode> GetMigrationCodes()
		{
			return new List<IMigrationCode>
			{
				new _20181018_01_migrate_all_contacts_to_es()
				//new _20190225_01_migrate_dateassigned()
				//new _20190422_01_migrate_external_sync_info()
				//new _20190520_01_migrate_idcompany(),
				//new _20190529_01_migrate_tags()
				//new _20190618_01_migrate_various_fields()
				//new _20190703_01_migrate_contact_notes()
				//new _20191024_01_migrate_accounthierarchy()
				//new _20191121_01_migrate_familymemberfirstlastnames()
				//new _20200331_01_migrate_secondaryowners_and_routing()
				//new _20201130_01_update_all_contacts_with_preferences()
				//new _20201217_01_update_all_contacts_with_missing_date_modified()
			};

		}

		public void MarkMigrationCode(IMigrationCode migrationCode)
		{
		}
	}
}