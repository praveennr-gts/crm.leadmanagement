using System.Collections.Generic;

namespace Gabriels.CRM.ESUp.MigrationCore
{
	public interface IMigrationHandler
	{
		bool Rollout();

		bool Rollback();

		IEnumerable<IMigrationCode> GetMigrationCodes();

		void MarkMigrationCode(IMigrationCode migrationCode);
	}
}
