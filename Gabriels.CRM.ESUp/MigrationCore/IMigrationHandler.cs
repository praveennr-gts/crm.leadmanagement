using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.ESUp.MigrationCore
{
	public interface IMigrationHandler
	{
		Task<bool> RollOut();

		bool Rollback();

		IEnumerable<IMigrationCode> GetMigrationCodes();

		void MarkMigrationCode(IMigrationCode migrationCode);
	}
}
