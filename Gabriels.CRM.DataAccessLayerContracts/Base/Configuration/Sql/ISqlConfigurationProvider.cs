namespace Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql
{
	public interface ISqlConfigurationProvider
	{
		string ConnectionString { get; }

		int SqlTimeout { get; }
	}
}
	