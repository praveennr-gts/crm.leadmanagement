namespace Gabriels.CRM.BusinessLayer.Entities.AgentWebsite
{
	/// <summary>
	/// Where a slide came from. Persisted on the slide record so fallback cleanup
	/// and mutual exclusivity are enforceable and auditable.
	///
	/// Update:
	/// BrokerSelected - a brokerage listing the AGENT chose from the Broker Listings
	/// picker.Distinct from BrokerFallback, which the system applied on its own when
	/// a carousel would otherwise have published nothing.Both are brokerage-sourced;
	/// only one of them was a human decision, and support will want to tell them apart.
	/// </summary>
	public static class SlideOrigin
	{
		public const string AgentSelected = "AgentSelected";

		public const string InheritedFromDefaultAgent = "InheritedFromDefaultAgent";

		public const string BrokerFallback = "BrokerFallback";

		public const string AutoActivated = "AutoActivated";

		/// <summary>
		/// A brokerage listing the agent picked while the source was BrokerListings.
		/// </summary>
		public const string BrokerSelected = "BrokerSelected";
	}

	/// <summary>
	/// Configured Media Carousel listing source. Agent and brokerage listings are never mixed.
	/// </summary>
	/// <remarks>
	/// The sync service processes users set to <see cref="AgentListings"/> only.
	/// Agents set to <see cref="BrokerListings"/> are skipped entirely.
	/// </remarks>
	public static class ListingSource
	{
		public const string AgentListings = "AgentListings";

		public const string BrokerListings = "BrokerListings";
	}

	/// <summary>
	/// The Active column's two values.
	/// A persisted listing slide is always active.
	/// </summary>
	public static class SlideActiveFlag
	{
		public const string Active = "Y";
		public const string Inactive = "N";
	}

	/// <summary>
	/// Action types written to MediaCarouselSyncAudit.
	/// The audit trail is the answer to "why did my carousel change overnight".
	/// </summary>
	public static class SyncActionTypes
	{
		/// <summary>Listing left the feed; slide deleted.</summary>
		public const string SlideRemoved = "SlideRemoved";

		/// <summary>Listing lost its image; slide deleted (there are no inactive listing slides).</summary>
		public const string SlideRemovedNoImage = "SlideRemovedNoImage";

		/// <summary>New listing with an image; slide created and active.</summary>
		public const string SlideAutoActivated = "SlideAutoActivated";

		/// <summary>Brokerage fallback populated an empty carousel.</summary>
		public const string FallbackApplied = "FallbackApplied";

		/// <summary>Brokerage-sourced slides dropped because agent listings arrived.</summary>
		public const string MutualExclusivityCleanup = "MutualExclusivityCleanup";

		/// <summary>Auto Activate switched back on by the system (agents only).</summary>
		public const string AutoActivateReEnabled = "AutoActivateReEnabled";

		/// <summary>Snapshot recorded without auto-activation (no previous baseline for this user).</summary>
		public const string SnapshotBaselineOnly = "SnapshotBaselineOnly";

		/// <summary>Carousel slides reshuffled because the user is set to random order.</summary>
		public const string SlidesReordered = "SlidesReordered";
	}

	/// <summary>
	/// Anomaly codes raised per user and aggregated into the run summary e-mail.
	/// </summary>
	public static class SyncAlertTypes
	{
		/// <summary>Carousel is empty and the brokerage fallback returned nothing runnable.</summary>
		public const string FallbackProducedNoSlides = "FallbackProducedNoSlides";
	}
}
