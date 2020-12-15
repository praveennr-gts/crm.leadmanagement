using System.Threading.Tasks;

namespace Gabriels.CRM.ESUp.MigrationCore
{
	public interface IMigrationCode
	{
		Task RollOut();

		Task Rollback();
	}
}
