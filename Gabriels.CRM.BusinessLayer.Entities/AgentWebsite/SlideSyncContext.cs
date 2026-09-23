using Gabriels.CRM.BusinessLayer.Entities.Listings;

namespace Gabriels.CRM.BusinessLayer.Entities.AgentWebsite
{
	/// <summary>
	/// Everything one user's Media Carousel reconciliation needs, gathered by the caller so
	/// the business layer performs no ambient lookups.
	/// </summary>
	/// <remarks>
	/// Built by the MediaCarouselSync service from one sp_GetActiveAgentsAndBrokers row.
	/// The counters are seeded from that row and kept current as slides are deleted and
	/// created, so the fallback trigger and the Auto Activate re-enable rule never need an
	/// extra round trip.
	/// ! This object is per-user and is mutated during the pass - do NOT share it between users.
	/// </remarks>
	public class SlideSyncContext
	{
		/// <summary>The user whose carousel is being reconciled. Slide stored procedures key on this.</summary>
		public int IdAppUser { get; set; }

		/// <summary>The brokerage. Broker carousels and broker snapshots key on this, not on IdAppUser.</summary>
		public int IdWebsite { get; set; }

		public bool IsAgent { get; set; }

		/// <summary>
		/// STUDIO: which website studio this carousel lives in. Set by the caller alongside IsAgent -
		/// the two are different facts (user type vs. studio) even though the sync, which never
		/// touches default-agent templates, always sets them to match.
		/// </summary>
		public WebsiteStudio WebsiteStudio { get; set; }

		/// <summary>Auto Activate state at run start. May be switched on mid-pass for agents.</summary>
		public bool AutoActivateEnabled { get; set; }

		/// <summary>DisplayOption.UseMediaInRandomOrder - drives which insertion strategy applies.</summary>
		public bool UseMediaInRandomOrder { get; set; }

		/// <summary>
		/// Which set of listings the carousel follows: "AgentListings" or "BrokerListings".
		/// See <see cref="AgentWebsite.ListingSource"/>.
		/// </summary>
		/// <remarks>
		/// Read by EnforceMutualExclusivityAsync, which only removes brokerage-sourced slides when
		/// the carousel is meant to follow the agent's own listings. A carousel deliberately set to
		/// BrokerListings has nothing to enforce.
		/// </remarks>
		public string ListingSource { get; set; }

		/// <summary>Query context used to fetch this user's listings feed.</summary>
		public ListingsQueryContext ListingsQueryContext { get; set; }

		/// <summary>Run log id, stamped onto every audit row produced for this user.</summary>
		public long IdRun { get; set; }

		/// <summary>Maximum number of listing slides auto-activated in a single run.</summary>
		public int BackgroundListingSlideCount { get; set; }

		/// <summary>Number of brokerage listings requested when the fallback triggers.</summary>
		public int FallbackListingCount { get; set; }

		/// <summary>
		/// Active slides of ANY type currently in the carousel. Seeded from the stored procedure,
		/// decremented on delete, incremented on activation. Drives the fallback trigger.
		/// </summary>
		public int ActiveSlidesCount { get; set; }

		/// <summary>
		/// Listing slides currently in the carousel. A persisted listing slide is always active,
		/// so this is both the total and the active count. Drives the Auto Activate re-enable rule.
		/// </summary>
		public int ListingSlidesCount { get; set; }
	}
}
