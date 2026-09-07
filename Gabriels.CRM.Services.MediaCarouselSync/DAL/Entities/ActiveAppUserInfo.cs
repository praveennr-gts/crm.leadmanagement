using Gabriels.CRM.Common.Entities.Enums;

namespace Gabriels.CRM.Services.MediaCarouselSync.DAL.Entities
{
	/// <summary>
	/// One row of usp_GetActiveAgentsAndBrokers - every agent and broker eligible for the nightly
	/// Media Carousel reconciliation, with everything needed to process them without further
	/// per-user queries.
	/// </summary>
	/// <remarks>
	/// The column contract is what 10_AlterGetActiveAgentsAndBrokers.sql produces. Keep the two
	/// in step.
	/// </remarks>
	public class ActiveAppUserInfo
	{
		public int IdAppUser { get; set; }

		/// <summary>The brokerage. Broker carousels and broker snapshots key on this.</summary>
		public int IdWebsite { get; set; }

		public bool IsAgent { get; set; }

		/// <summary>DisplayOption.AutoActivate. Gates auto-activation; brokers normally keep it false.</summary>
		public bool AutoActivateEnabled { get; set; }

		/// <summary>DisplayOption.UseMediaInRandomOrder. Selects the slide insertion strategy.</summary>
		public bool UseMediaInRandomOrder { get; set; }

		/// <summary>'AgentListings' or 'BrokerListings'. Agents set to broker listings are skipped.</summary>
		public string ListingSource { get; set; }

		/// <summary>Active slides of any type. Seeds the fallback trigger counter.</summary>
		public int ActiveSlidesCount { get; set; }

		/// <summary>Listing slides, all of which are active. Seeds the Auto Activate re-enable counter.</summary>
		public int ListingSlidesCount { get; set; }

		/// <summary>CSV of AccountHierarchy values for the user's context accounts.</summary>
		public string ContextAccounts { get; set; }

		public int IdAccountGroup { get; set; }

		/// <summary>NULL for brokers.</summary>
		public string IdAgent { get; set; }

		public int IdAppUserContext { get; set; }

		public ListingsQueryType ListingsQueryAccountFilterType { get; set; }

		public ListingsQueryType PrivateListingsQueryAccountFilterType { get; set; }

		public int ClientIdWebsite { get; set; }

		public string CorpWebsiteAccountHierarchy { get; set; }

		public string WebsiteUrl { get; set; }

		public string WebsiteAccountHierarchy { get; set; }
	}
}
