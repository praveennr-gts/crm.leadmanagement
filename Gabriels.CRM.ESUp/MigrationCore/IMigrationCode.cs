namespace Gabriels.CRM.ESUp.MigrationCore
{
	public interface IMigrationCode
	{
		void Rollout();

		void Rollback();
	}
}
