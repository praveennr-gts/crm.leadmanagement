using System.Collections.Generic;
using System.Linq;

namespace Gabriels.CRM.BusinessLayer.Entities.AgentWebsite
{
	/// <summary>
	/// Result of reconciling one user's Media Carousel listing slides.
	/// Feeds the run log, the audit table and the run summary e-mail.
	/// </summary>
	public class UserSyncOutcome
	{
		public int IdAppUser { get; set; }

		public int IdWebsite { get; set; }

		public bool IsAgent { get; set; }

		/// <summary>Auto Activate state as it was when the pass started.</summary>
		public bool AutoActivateEnabled { get; set; }

		/// <summary>Slides deleted because the listing left the feed.</summary>
		public List<int> RemovedSlideIds { get; set; } = new List<int>();

		/// <summary>Slides deleted because the listing no longer has an image.</summary>
		public List<int> RemovedNoImageSlideIds { get; set; } = new List<int>();

		/// <summary>New listing slides created and activated.</summary>
		public List<int> AutoActivatedSlideIds { get; set; } = new List<int>();

		/// <summary>Slides created by the brokerage fallback.</summary>
		public List<int> FallbackSlideIds { get; set; } = new List<int>();

		/// <summary>Brokerage-sourced slides dropped once agent listings arrived.</summary>
		public List<int> MutualExclusivitySlideIds { get; set; } = new List<int>();

		/// <summary>True when the system switched Auto Activate back on (agents only).</summary>
		public bool AutoActivateReEnabled { get; set; }

		/// <summary>True when this pass only recorded a baseline (no previous snapshot existed).</summary>
		public bool SnapshotBaselineOnly { get; set; }

		/// <summary>True when the carousel was reshuffled for a random-order user.</summary>
		public bool SlidesReordered { get; set; }

		/// <summary>Alert codes raised for this user. See <see cref="SyncAlertTypes"/>.</summary>
		public List<string> Alerts { get; set; } = new List<string>();

		/// <summary>Audit rows produced during this pass. Persisted by the caller.</summary>
		public List<SyncAuditEntry> AuditEntries { get; set; } = new List<SyncAuditEntry>();

		/// <summary>True when anything at all changed for this user.</summary>
		public bool WasModified =>
			RemovedSlideIds.Any()
			|| RemovedNoImageSlideIds.Any()
			|| AutoActivatedSlideIds.Any()
			|| FallbackSlideIds.Any()
			|| MutualExclusivitySlideIds.Any()
			|| AutoActivateReEnabled;
	}
}
