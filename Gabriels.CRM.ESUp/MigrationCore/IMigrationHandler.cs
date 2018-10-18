using System.Collections.Generic;

namespace Gabriels.CRM.ESUp.MigrationCore
{
	public interface IMigrationHandler
	{
		bool PerformMigration();

		IEnumerable<IMigrationCode> GetMigrationCodes();

		void MarkMigrationCode(IMigrationCode migrationCode);
	}
}
