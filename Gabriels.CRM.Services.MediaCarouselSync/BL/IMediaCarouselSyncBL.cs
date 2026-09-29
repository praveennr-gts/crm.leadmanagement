using Gabriels.CRM.Services.MediaCarouselSync.BL.Entities;
using System.Threading.Tasks;

namespace Gabriels.CRM.Services.MediaCarouselSync.BL
{
	/// <summary>
	/// Drives one whole run: pre-flight guard, user selection, parallel per-user reconciliation,
	/// run log, audit persistence and alerting.
	/// </summary>
	/// <remarks>
	/// The slide decisions themselves live on IMediaCarouselBL in the business layer, so the UI
	/// and agent creation flows share them.
	/// </remarks>
	public interface IMediaCarouselSyncBL
	{
		/// <summary>
		/// Runs one sync: opens the run log row, selects the users, checks that the feed is up, syncs
		/// every selected carousel and purges expired snapshots. The run log row is closed whenever
		/// it was opened, and a summary is e-mailed when the run failed, partly failed or raised
		/// alerts; an aborted run sends the safety-guard alert instead.
		/// </summary>
		/// <param name="triggerType">"Scheduled" or "Manual" - see <see cref="TriggerTypes"/>.</param>
		Task<SyncRunResult> RunSyncAsync(string triggerType);
	}
}
