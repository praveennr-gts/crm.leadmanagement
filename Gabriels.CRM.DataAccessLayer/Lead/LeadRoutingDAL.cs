using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Lead;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Lead;

namespace Gabriels.CRM.DataAccessLayer.Lead
{
	class LeadRoutingDAL : BaseDataAccessLayer, ILeadRoutingDAL
	{
		public LeadRoutingDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider) 
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<int> StartLeadRoutingAsync(int idLead)
		{
			return await ExecuteAsync("usp_Utility_StartLeadRouting", new {IdLead = idLead});
		}

		public async Task<int> ForwardLeadAsync(int idLead, string email, int idAppUserContext)
		{
			return await ExecuteAsync("usp_CRM_ForwardLead",
				new {Idlead = idLead, Email = email, IdAppUserContext = idAppUserContext});
		}

		public async Task<LeadRoutingInfo> GetLeadRoutingAsync(int idAccount, int idAccountGroup)
		{
			return await QueryFirstOrDefaultAsync<LeadRoutingInfo>("usp_CRM_GetLeadRoutingConfiguration", 
				new
				{
					IdAccount = idAccount,
					IdAccountGroup = idAccountGroup
				});
		}

		public async Task<IEnumerable<LeadRoutingTypeInfo>> GetLeadRoutingTypeAsync(int idAccount, int idAccountGroup)
		{
			return await QueryAsync<LeadRoutingTypeInfo>("usp_CRM_GetLeadRoutingType", new
			{
				IdAccount = idAccount,
				IdAccountGroup = idAccountGroup
			});
		}

		public async Task<int> UpdateLeadRoutingConfigurationAsync(bool active, IEnumerable<StringValueInfo> routingAgentList, int routingMode, int idAccount,
			int idAccountGroup, DateTime dateModified)
		{
			return await ExecuteAsync("usp_CRM_UpdateLeadRoutingConfiguration", new
			{
				Active = active ? "Y" : "N",
				RoutingAgentList = (routingAgentList ?? new List<StringValueInfo>()).AsTableValuedParameter(TVPType.String, TVPColumnDefinition.StringType),
				RoutingMode = routingMode,
				IdAccount = idAccount,
				IdAccountGroup = idAccountGroup,
				DateModified = dateModified
			});
		}

		public async Task<IEnumerable<FloorDutyInfo>> GetFloorDutyScheduleAsync(int idAccount, int idAccountGroup, DateTime? startDate, DateTime? endDate)
		{
			return await QueryAsync<FloorDutyInfo>("usp_CRM_GetLeadRoutingFloorDutySchedule", new
			{
				IdAccount = idAccount,
				IdAccountGroup = idAccountGroup,
				StartDate = startDate,
				EndDate = endDate
			});
		}

		public async Task<IEnumerable<AgentRankInfo>> GetAgentsRankedAsync(int idAccount, int idAccountGroup,
			string zip = null, string neighborhood = null, string city = null, string stateAbbr = null, string countryAbbr = null)
		{
			return await QueryAsync<AgentRankInfo>("usp_Report_AgentBenchmarking_Ranking", new
			{
				IdAccountGroup = idAccountGroup,
				IdAccount = idAccount,
				Zip = zip,
				Neighborhood = neighborhood,
				City = city,
				StateAbbr = stateAbbr,
				CountryAbbr = countryAbbr
			});
		}
	}
}
