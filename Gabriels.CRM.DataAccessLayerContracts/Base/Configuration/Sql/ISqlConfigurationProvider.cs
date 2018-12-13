namespace Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql
{
	public interface ISqlConfigurationProvider
	{
		string CRMConnectionString { get; }

		int SqlTimeout { get; }
	}
}
	