using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite
{
	/// <summary>
	/// One row of the MediaCarouselSyncAuditTVP - an automated action taken against a carousel.
	/// </summary>
	public class MediaCarouselSyncAuditInfo
	{
		public long IdRun { get; set; }

		public int IdAppUser { get; set; }

		public int IdWebsite { get; set; }

		public bool IsAgent { get; set; }

		public string ActionType { get; set; }

		public string IdListing { get; set; }

		public int? IdSlide { get; set; }

		public string Details { get; set; }

		public DateTime CreatedAtUtc { get; set; }
	}
}
