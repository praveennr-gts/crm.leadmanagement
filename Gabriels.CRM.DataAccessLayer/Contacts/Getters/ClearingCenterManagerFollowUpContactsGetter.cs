using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.Constants;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Contacts.Getters;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Nest;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Getters
{
	class ClearingCenterManagerFollowUpContactsGetter : BaseDataAccessLayer, IClearingCenterManagerFollowUpContactsGetter
	{
		private readonly IContactSortDescriptorProvider _contactSortDescriptorProvider;
		private readonly IContactSearchFilterProvider _contactSearchFilterProvider;

		public ClearingCenterManagerFollowUpContactsGetter(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider, IElasticSearchClientProvider elasticSearchClientProvider, IElasticSearchConfigurationProvider elasticSearchConfigurationProvider, IContactSortDescriptorProvider contactSortDescriptorProvider, IContactSearchFilterProvider contactSearchFilterProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider, elasticSearchConfigurationProvider)
		{
			_contactSortDescriptorProvider = contactSortDescriptorProvider;
			_contactSearchFilterProvider = contactSearchFilterProvider;
		}

		public async Task<Tuple<IEnumerable<ContactESInfo>, int>> GetAsync(string accountHierarchy, int idAppUser, DateTime? startLastActiveDate, DateTime endLastActiveDate, int recordsFrom, int? size, string orderBy, bool orderAscending, string contactStatus)
		{
			try
			{
				var queryContainer = _contactSearchFilterProvider.GetAccountHierarchyFilter(accountHierarchy) &&
									   _contactSearchFilterProvider.GetUnassignedAgentFilter() &&
									   _contactSearchFilterProvider.GetSecondaryOwnerFilter(idAppUser) &&
									   _contactSearchFilterProvider.GetNoConsultantsInSecondaryOwnerFilter() &&
									   _contactSearchFilterProvider.GetExcludeAssignmentTypeFromSecondaryOwnerFilter(SecondaryOwnerAssignmentType.CityRealty) &&
									   _contactSearchFilterProvider.GetLastActiveDateFilter(startLastActiveDate, endLastActiveDate) &&
									   _contactSearchFilterProvider.GetContactStatusesFilter(new List<string> { contactStatus });

				var sortDescriptor = _contactSortDescriptorProvider.GetSortDescriptor(orderBy, orderAscending);

				var searchDescriptor = new SearchDescriptor<ContactESInfo>().From(recordsFrom).Size(size ?? 15)
										.Source(s => s
											.Includes(i => i
												.Fields(
													f => f.Id,
													f => f.Date.LastActive,
													f => f.FirstName,
													f => f.LastName,
													f => f.Emails,
													f => f.Phones,
													f => f.Types,
													f => f.ContactStatus
												)
											)
										)
										.Query(query => queryContainer).Sort(sort => sortDescriptor);

				var elasticClient = ElasticSearchClientProvider.GetClient();

				var result = await elasticClient.SearchAsync<ContactESInfo>(search => searchDescriptor);

				if (!result.IsValid)
				{
					throw new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}", result.OriginalException);
				}

				ExceptionLogger.LogInfo(new CRMException($"ElasticSearch DebugInformation: {result.DebugInformation}"));

				return new Tuple<IEnumerable<ContactESInfo>, int>(result.Documents, (int)result.Total);
			}
			catch (Exception ex)
			{
				throw new CRMException(ex);
			}
		}
	}
}
