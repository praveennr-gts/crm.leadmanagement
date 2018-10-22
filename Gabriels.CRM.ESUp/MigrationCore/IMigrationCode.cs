using System.Threading.Tasks;

namespace Gabriels.CRM.ESUp.MigrationCore
{
	public interface IMigrationCode
	{
		Task Rollout();

		Task Rollback();
	}
}
