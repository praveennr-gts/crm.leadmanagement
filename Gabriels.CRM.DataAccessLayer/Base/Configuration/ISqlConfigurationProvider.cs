namespace Gabriels.CRM.DataAccessLayer.Base.Configuration
{
	public interface ISqlConfigurationProvider
	{
		string CRMConnectionString { get; }

		int SqlTimeout { get; }
	}
}
