using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Saml;

namespace Gabriels.CRM.DataAccessLayer.Saml
{
	internal class IdentityProviderLoggerDAL : BaseDataAccessLayer, IIdentityProviderLoggerDAL
	{
		public IdentityProviderLoggerDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		/// <inheritdoc />
		public async void LogLoginRequest(int idAppUser, int identityProviderId)
		{
			await ExecuteAsync("usp_CRM_LogIdentityProviderLoginRequest",
				new {IdAppUser = idAppUser, IdIdentityProvider = identityProviderId});
		}
	}
}