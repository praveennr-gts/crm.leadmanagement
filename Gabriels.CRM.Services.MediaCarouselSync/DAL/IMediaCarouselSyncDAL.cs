using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.Services.MediaCarouselSync.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.Services.MediaCarouselSync.DAL
{
	/// <summary>
	/// The service's own bookkeeping: the run log and the audit trail.
	/// </summary>
	public interface IMediaCarouselSyncDAL
	{
		/// <summary>Opens a run log row with status Running. Returns its id.</summary>
		Task<long> StartRunAsync(string triggerType, DateTime startedAt);

		/// <summary>Closes the run log row with the final outcome.</summary>
		Task<int> CompleteRunAsync(ProcessingRunInfo processingRunInfo);

		/// <summary>Writes one user's audit rows. Called per user, not per run.</summary>
		Task<int> SaveAuditEntriesAsync(IEnumerable<SyncAuditEntry> auditEntries);
	}
}
