using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayer.Entities.EWS;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.EWS;
using Nest;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Enums;

namespace Gabriels.CRM.DataAccessLayer.EWS
{
	class EWSContactsDAL : BaseDataAccessLayer, IEWSContactsDAL
	{
		private readonly IContactSortDescriptorProvider _contactSortDescriptorProvider;
		private readonly IContactSearchFilterProvider _contactSearchFilterProvider;

		public EWSContactsDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider, IElasticSearchClientProvider elasticSearchClientProvider, IElasticSearchConfigurationProvider elasticSearchConfigurationProvider, IContactSortDescriptorProvider contactSortDescriptorProvider, IContactSearchFilterProvider contactSearchFilterProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider, elasticSearchConfigurationProvider)
		{
			_contactSortDescriptorProvider = contactSortDescriptorProvider;
			_contactSearchFilterProvider = contactSearchFilterProvider;
		}

		public async Task<IEnumerable<CrmContactInfo>> GetDeletedCrmContactsAsync(int idAppUserContext, int syncProviderType)
		{
			// Deleted contacts are going to be retreived from DB - we don't have deleted contacts in ES
			
			return await QueryAsync<CrmContactInfo>("usp_Utility_ProcessExchangeContact_Deleted", new { 
				IdAppUserContext = idAppUserContext,
				SyncProviderType = syncProviderType
			});
		}

		// debating whether to leave it here or move it to ContactsToSyncGetter.. 
		public async Task<bool> ShouldSyncXcelerateToExchange(
														string accountHierarchy,
														string idAgent,
														DateTime? startDateModified,
														DateTime endDateModidified)
		{
			try
			{
				var queryContainer =
					_contactSearchFilterProvider.GetAccountHierarchyFilter(accountHierarchy) && _contactSearchFilterProvider.GetRequiredAgentFilter(idAgent);

				queryContainer = queryContainer && _contactSearchFilterProvider.GetDateModifiedFilter(startDateModified, endDateModidified);

				var searchDescriptor = new SearchDescriptor<ContactESInfo>().From(0).Size(0)
										.Query(query => queryContainer);

				var elasticClient = ElasticSearchClientProvider.GetClient();

				var result = await elasticClient.SearchAsync<ContactESInfo>(search => searchDescriptor);

				if (!result.IsValid)
				{
					throw new CRMException(result.DebugInformation, result.OriginalException);
				}

				return (int)result.Total > 0;
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}

		}

		public async Task<bool> UpdateContactExternalSyncIdAsync(string authenticationToken, int idContact, string externalSyncId, int syncProviderType)
        {
			var result = await ExecuteAsync("usp_CRM_UpdateContactExternalSyncId", new { 
				IdContact = idContact,
				AuthenticationToken = authenticationToken,
				SyncProviderType = syncProviderType,
				ExternalSyncId = externalSyncId
			});

			return result > 0;

		}

		public async Task<bool> UpdateContactAsync(int idAppUserContext,
									int idContact,
									DateTime? dateModified,
									int syncProviderType,
									string name = null,
									string email = null,
									string phone = null)
        {
			var result = await ExecuteAsync("usp_CRM_EWS_UpdateContact", new
			{
				IdAppUserContext = idAppUserContext,
				IdContact = idContact,
				DateModified = dateModified,
				SyncProviderType = syncProviderType,
				Name = name,
				Email = email,
				Phone = phone
			});

			return result > 0;
		}

		public async Task<int> AddContactAsync(string idAgent,
									int idAccount,
									int idAccountGroup,
									int idAppUser,
									string name,
									string email,
									string phone,
									string externalSyncId,
									DateTime dateModified,
									int syncProviderType)
        {
			return await ExecuteAsync("usp_CRM_EWS_UpdateContact", new
			{
				IdAgent = idAgent,
				IdAccount = idAccount,
				IdAccountGroup = idAccountGroup,
				IdAppUser = idAppUser,
				Name = name,
				Email = email,
				Phone = phone,
				DateModified = dateModified,
				SyncProviderType = syncProviderType
			});

		}

		public async Task<bool> DeleteContactAsync(int idAppUserContext, int idContact, DateTime? dateModified, int syncProviderType)
        {
			var result = await ExecuteAsync("usp_CRM_EWS_DeleteContact", new
			{
				IdAppUserContext = idAppUserContext,
				IdContact = idContact,
				DateModified = dateModified,
				SyncProviderType = syncProviderType
			});

			return result > 0;
		}



	}
}

