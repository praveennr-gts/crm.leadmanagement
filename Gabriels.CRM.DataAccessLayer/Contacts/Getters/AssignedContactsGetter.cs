using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Contacts.Metas;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Nest;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Getters
{
	internal class AssignedContactsGetter : BaseDataAccessLayer, IAssignedContactsGetter
	{
		private readonly IContactSortDescriptorProvider _contactSortDescriptorProvider;
		private readonly IContactSearchFilterProvider _contactSearchFilterProvider;

		public AssignedContactsGetter(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider, IElasticSearchClientProvider elasticSearchClientProvider, IElasticSearchConfigurationProvider elasticSearchConfigurationProvider, IContactSortDescriptorProvider contactSortDescriptorProvider, IContactSearchFilterProvider contactSearchFilterProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider, elasticSearchConfigurationProvider)
		{
			_contactSortDescriptorProvider = contactSortDescriptorProvider;
			_contactSearchFilterProvider = contactSearchFilterProvider;
		}
		public async Task<Tuple<IEnumerable<ContactESInfo>, int>> GetAsync(
			string accountHierarchy,
			string idAgent,
			IEnumerable<int> idAppUserConsultants,
			DateTime startAssignedServerDate,
			DateTime endAssignedServerDate,
			int recordsFrom,
			int? size,
			string orderBy,
			bool orderAscending,
			string searchTerm)
		{
			try
			{
				var accountFilter = _contactSearchFilterProvider.GetAccountHierarchyFilter(accountHierarchy);

				var secondaryOwnerFilter = _contactSearchFilterProvider.GetSecondaryOwnerFilter(accountHierarchy);

				var agentFilter = _contactSearchFilterProvider.GetOptionalAgentFilter(idAgent);

				var consultantsFilter = idAppUserConsultants.Contains(-1)
					? _contactSearchFilterProvider.GetUnassignedConsultantSecondaryOwnerFilter()
					: _contactSearchFilterProvider.GetConsultantsFilter(idAppUserConsultants, true);

				var miscFilter = _contactSearchFilterProvider.GetSearchTermFilter(searchTerm) &&
								_contactSearchFilterProvider.GetDateAssignedFilter(startAssignedServerDate, endAssignedServerDate) &&
								_contactSearchFilterProvider.GetIsAssignedThroughRoutingFilter();

				var queryContainer = (accountFilter || secondaryOwnerFilter) && agentFilter && consultantsFilter && miscFilter;

				var sortDescriptor = _contactSortDescriptorProvider.GetSortDescriptor(orderBy, orderAscending);

				var searchDescriptor = new SearchDescriptor<ContactESInfo>().From(recordsFrom)
					.Size(size ?? 15)
					.Source(s => s.Includes(
						i => i.Fields(
							f => f.Id,
							f => f.Date.DateCreated,
							f => f.FirstName,
							f => f.LastName,
							f => f.AgentName,
							f => f.Date.DateAssigned,
							f => f.Lead.Type,
							f => f.Date.LastActive,
							f => f.SecondaryOwners
						))).Query(query => queryContainer).Sort(sort => sortDescriptor);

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

		public async Task<Tuple<IEnumerable<ContactESInfo>, int>> GetForConsultantAsync(
			string accountHierarchy,
			string idAgent,
			IEnumerable<int> idAppUserConsultants,
			DateTime startAssignedServerDate,
			DateTime endAssignedServerDate,
			int recordsFrom,
			int? size,
			string orderBy,
			bool orderAscending,
			string searchTerm)
		{
			try
			{
				var accountFilter = _contactSearchFilterProvider.GetAccountHierarchyFilter(accountHierarchy);

				var secondaryOwnerFilter = _contactSearchFilterProvider.GetSecondaryOwnerFilter(accountHierarchy);

				var agentFilter = _contactSearchFilterProvider.GetOptionalAgentFilter(idAgent);

				var consultantsFilter = _contactSearchFilterProvider.GetConsultantsFilter(idAppUserConsultants, true);

				var miscFilter = _contactSearchFilterProvider.GetSearchTermFilter(searchTerm) &&
								_contactSearchFilterProvider.GetSecondaryOwnerDateAssignedFilter(startAssignedServerDate, endAssignedServerDate) &&
								_contactSearchFilterProvider.GetIsAssignedThroughRoutingFilter();

				var queryContainer = (accountFilter || secondaryOwnerFilter) && agentFilter && consultantsFilter && miscFilter;

				var sortDescriptor = _contactSortDescriptorProvider.GetSortDescriptor(orderBy, orderAscending);

				var searchDescriptor = new SearchDescriptor<ContactESInfo>().From(recordsFrom)
					.Size(size ?? 15)
					.Source(s => s.Includes(
						i => i.Fields(
							f => f.Id,
							f => f.Date.DateCreated,
							f => f.FirstName,
							f => f.LastName,
							f => f.AgentName,
							f => f.Date.DateAssigned,
							f => f.Lead.Type,
							f => f.Date.LastActive,
							f => f.SecondaryOwners
						))).Query(query => queryContainer).Sort(sort => sortDescriptor);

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

		public async Task<Tuple<IEnumerable<ContactESInfo>, int>> GetForCityRealtyManagerAsync(
			string accountHierarchy,
			string idAgent,
			IEnumerable<int> idAppUserConsultants,
			IEnumerable<int> idAppUserFilterConsultants,
			DateTime startAssignedServerDate,
			DateTime endAssignedServerDate,
			int recordsFrom,
			int? size,
			string orderBy,
			bool orderAscending,
			string searchTerm)
		{
			try
			{
				var accountFilter = _contactSearchFilterProvider.GetAccountHierarchyFilter(accountHierarchy);

				var secondaryOwnerFilter = _contactSearchFilterProvider.GetSecondaryOwnerFilter(accountHierarchy);

				var agentFilter = _contactSearchFilterProvider.GetOptionalAgentFilter(idAgent);

				var managerFilter = _contactSearchFilterProvider.GetConsultantsFilter(idAppUserConsultants, true);

				var consultantsFilter = idAppUserFilterConsultants != null && idAppUserFilterConsultants.Contains(-1)
					? _contactSearchFilterProvider.GetUnassignedConsultantSecondaryOwnerFilter()
					: _contactSearchFilterProvider.GetConsultantsFilter(idAppUserFilterConsultants, true);

				var miscFilter = _contactSearchFilterProvider.GetSearchTermFilter(searchTerm) &&
								_contactSearchFilterProvider.GetSecondaryOwnerDateAssignedFilter(startAssignedServerDate, endAssignedServerDate) &&
								_contactSearchFilterProvider.GetIsAssignedThroughRoutingFilter();

				var queryContainer = (accountFilter || secondaryOwnerFilter) && agentFilter && managerFilter && consultantsFilter && miscFilter;

				var sortDescriptor = _contactSortDescriptorProvider.GetSortDescriptor(orderBy, orderAscending);

				var searchDescriptor = new SearchDescriptor<ContactESInfo>().From(recordsFrom)
					.Size(size ?? 15)
					.Source(s => s.Includes(
						i => i.Fields(
							f => f.Id,
							f => f.Date.DateCreated,
							f => f.FirstName,
							f => f.LastName,
							f => f.AgentName,
							f => f.Date.DateAssigned,
							f => f.Lead.Type,
							f => f.Date.LastActive,
							f => f.SecondaryOwners
						))).Query(query => queryContainer).Sort(sort => sortDescriptor);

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

		public async Task<Tuple<IEnumerable<ContactESInfo>, int>> GetForClearingCenterManagerAsync(
			string accountHierarchy,
			string idAgent,
			IEnumerable<int> idAppUserManagers,
			IEnumerable<int> idAppUserConsultants,
			DateTime startAssignedServerDate,
			DateTime endAssignedServerDate,
			int recordsFrom,
			int? size,
			string orderBy,
			bool orderAscending,
			string searchTerm)
		{
			try
			{
				var accountFilter = _contactSearchFilterProvider.GetAccountHierarchyFilter(accountHierarchy);

				var secondaryOwnerFilter = _contactSearchFilterProvider.GetSecondaryOwnerFilter(accountHierarchy);

				var managerFilter = _contactSearchFilterProvider.GetCompanyLeadFlagFilter() ||
									_contactSearchFilterProvider.GetConsultantsFilter(idAppUserManagers, true);

				var agentFilter = _contactSearchFilterProvider.GetOptionalAgentFilter(idAgent);

				var consultantsFilter = idAppUserConsultants.Contains(-1)
					? _contactSearchFilterProvider.GetUnassignedConsultantSecondaryOwnerFilter()
					: _contactSearchFilterProvider.GetConsultantsFilter(idAppUserConsultants, true);

				var miscFilter = _contactSearchFilterProvider.GetSearchTermFilter(searchTerm) &&
								_contactSearchFilterProvider.GetSecondaryOwnerDateAssignedFilter(startAssignedServerDate, endAssignedServerDate) &&
								_contactSearchFilterProvider.GetIsAssignedThroughRoutingFilter();

				var queryContainer = (accountFilter || secondaryOwnerFilter) && agentFilter && managerFilter && consultantsFilter && miscFilter;

				var sortDescriptor = _contactSortDescriptorProvider.GetSortDescriptor(orderBy, orderAscending);

				var searchDescriptor = new SearchDescriptor<ContactESInfo>().From(recordsFrom)
					.Size(size ?? 15)
					.Source(s => s.Includes(
						i => i.Fields(
							f => f.Id,
							f => f.Date.DateCreated,
							f => f.FirstName,
							f => f.LastName,
							f => f.AgentName,
							f => f.Date.DateAssigned,
							f => f.Lead.Type,
							f => f.Date.LastActive,
							f => f.SecondaryOwners
						))).Query(query => queryContainer).Sort(sort => sortDescriptor);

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
