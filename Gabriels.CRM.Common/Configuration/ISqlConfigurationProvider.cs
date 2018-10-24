namespace Gabriels.CRM.Common.Configuration
{
	public interface ISqlConfigurationProvider
	{
		string CRMConnectionString { get; }

		int SqlTimeout { get; }
	}
}
