namespace Gabriels.CRM.DataAccessLayer.Base.Configuration.Sql
{
	public interface ISqlConfigurationProvider
	{
		string CRMConnectionString { get; }

		int SqlTimeout { get; }
	}
}
