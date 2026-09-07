using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.Services.MediaCarouselSync.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.Services.MediaCarouselSync.DAL
{
	public class MediaCarouselSyncDAL : BaseDataAccessLayer, IMediaCarouselSyncDAL
	{
		public MediaCarouselSyncDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<long> StartRunAsync(string triggerType, DateTime startedAt)
			=> await QueryFirstOrDefaultAsync<long>("usp_CRM_MediaCarouselSync_StartRun", new
			{
				TriggerType = triggerType,
				StartedAt = startedAt
			});

		public async Task<int> CompleteRunAsync(ProcessingRunInfo processingRunInfo)
			=> await ExecuteAsync("usp_CRM_MediaCarouselSync_CompleteRun", new
			{
				processingRunInfo.Id,
				processingRunInfo.CompletedAt,
				processingRunInfo.Status,
				processingRunInfo.UsersProcessed,
				processingRunInfo.UsersModified,
				processingRunInfo.UsersFailed,
				processingRunInfo.UsersSkipped,
				processingRunInfo.ModifiedUsersJson,
				processingRunInfo.FailedUsersJson,
				processingRunInfo.ErrorMessage,
				processingRunInfo.DurationSeconds
			});

		public async Task<int> SaveAuditEntriesAsync(IEnumerable<SyncAuditEntry> auditEntries)
		{
			var entries = (auditEntries ?? new List<SyncAuditEntry>()).ToList();
			if (!entries.Any())
			{
				return 0;
			}

			// Mapped to the DAL entity so the TVP definition stays inside the data access layer.
			var auditInfos = entries.Select(entry => new MediaCarouselSyncAuditInfo
			{
				IdRun = entry.IdRun,
				IdAppUser = entry.IdAppUser,
				IdWebsite = entry.IdWebsite,
				IsAgent = entry.IsAgent,
				ActionType = entry.ActionType,
				IdListing = entry.IdListing,
				IdSlide = entry.IdSlide,
				Details = entry.Details,
				CreatedAtUtc = entry.CreatedAtUtc
			}).ToList();

			return await ExecuteAsync("usp_CRM_MediaCarouselSync_SaveAuditEntries", new
			{
				Entries = auditInfos.AsTableValuedParameter(
					TVPType.MediaCarouselSyncAudit, TVPColumnDefinition.MediaCarouselSyncAudit)
			});
		}
	}
}
