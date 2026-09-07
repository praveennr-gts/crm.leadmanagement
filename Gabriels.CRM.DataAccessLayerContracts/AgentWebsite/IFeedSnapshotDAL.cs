using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	/// <summary>
	/// Daily listing feed snapshots - the record of what the feed contained last time it was read.
	/// </summary>
	/// <remarks>
	/// Replaces the FeedListingIds CSV column, which kept a single overwritten value per user and
	/// so could not support a first-run rule or answer "what did the feed look like on Tuesday".
	/// Keyed by IdAppUser for agents and by IdWebsite for brokers, because a brokerage carousel is
	/// shared by every broker/admin on that website. Callers pass IdAppUser either way - the stored
	/// procedures resolve the brokerage themselves, the same way the broker slide procedures do, so
	/// there is no way for a caller to key a snapshot wrongly.
	/// </remarks>
	public interface IFeedSnapshotDAL
	{
		/// <summary>
		/// The most recent snapshot on or before today.
		/// </summary>
		/// <remarks>
		/// ! Returns null when no snapshot has ever been taken, which is different from returning an
		/// empty collection for a day the feed came back empty. Callers must treat null as
		/// "first run - record a baseline, activate nothing".
		/// Including today matters: a second run on the same day must see what the first one saw,
		/// otherwise the same listings are detected as new twice.
		/// </remarks>
		Task<IEnumerable<string>> GetLatestSnapshotAsync(int idAppUser, bool isAgent);

		/// <summary>
		/// Writes the snapshot for a date, replacing any rows already stored for that date.
		/// </summary>
		Task<int> SaveSnapshotAsync(int idAppUser, bool isAgent, DateTime snapshotDate,
			IEnumerable<string> idListings);

		/// <summary>
		/// Deletes snapshots older than the retention cutoff. Run once per sync run.
		/// </summary>
		Task<int> PurgeSnapshotsAsync(DateTime cutoffDate);
	}
}
