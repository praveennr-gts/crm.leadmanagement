using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Billings;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Billing;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Billings
{
	class BillingDAL : BaseDataAccessLayer, IBillingDAL
	{
		public BillingDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider) :
			base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<IEnumerable<BillingInfo>> GetContractTermsAsync(int idContact)
		{
			return await QueryAsync<BillingInfo>("usp_GTS_Billing_GetContractTerms", new { IdContact = idContact });
		}

		public async Task<int> PurgeContractTermsAsync(int idContact)
		{
			return await ExecuteAsync("usp_GTS_Billing_PurgeContractTerms", new { IdContact = idContact });
		}

		public async Task<int> SetCustomerBillingsDataAsync(int idContact, BillingInfo billingInfo)
		{
			return await ExecuteAsync("usp_GTS_Billing_AppendContractTerms", new 
			{
				IdContact = idContact,
				FieldName = billingInfo.FieldName,
				FieldLabel = billingInfo.FieldLabel,
				FieldValue = billingInfo.FieldValue,
				FeeSetup = billingInfo.FeeSetup,
				FeeMonthly = billingInfo.FeeMonthly,
				Note = billingInfo.Note
			});
		}
	}
}