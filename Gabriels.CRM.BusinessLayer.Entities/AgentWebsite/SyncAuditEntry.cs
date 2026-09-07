using System;

namespace Gabriels.CRM.BusinessLayer.Entities.AgentWebsite
{
	/// <summary>
	/// One automated action taken against a Media Carousel by the sync service.
	/// </summary>
	public class SyncAuditEntry
	{
		public long IdRun { get; set; }

		public int IdAppUser { get; set; }

		public int IdWebsite { get; set; }

		public bool IsAgent { get; set; }

		/// <summary>See <see cref="SyncActionTypes"/>.</summary>
		public string ActionType { get; set; }

		/// <summary>Feed listing id, when the action concerns a single listing.</summary>
		public string IdListing { get; set; }

		public int? IdSlide { get; set; }

		/// <summary>Short human-readable context, e.g. "listing no longer in feed".</summary>
		public string Details { get; set; }

		public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
	}
}
