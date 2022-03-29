using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Collections.Generic;
using System.Threading.Tasks;
using ContactInfo = Gabriels.CRM.DataAccessLayer.Entities.ContactsAPI.ContactInfo;

namespace Gabriels.CRM.DataAccessLayer.Contacts
{
	public class ContactsApiDAL : BaseDataAccessLayer, IContactsApiDAL
	{

		public ContactsApiDAL(ICRMApiSqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider) : base(sqlConfigurationProvider,
			queryStatsMessageProvider)
		{
		}

		public ContactsApiDAL(ICRMApiSqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider,
			IElasticSearchClientProvider elasticSearchClientProvider,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider) : base(sqlConfigurationProvider,
			queryStatsMessageProvider, elasticSearchClientProvider, elasticSearchConfigurationProvider)
		{
		}

		public async Task<IEnumerable<ContactInfo>> GetContactsDetailsByIdContactsAsync(
			IEnumerable<IntValueInfo> idContacts)
		{
			return await QueryAsync<ContactInfo>("usp_CRM_GetContactsDetails_ES", new
			{
				IdContacts = (idContacts ?? new List<IntValueInfo>()).AsTableValuedParameter(
					TVPType.Int, TVPColumnDefinition.IntType)
			});
		}
	}
}
