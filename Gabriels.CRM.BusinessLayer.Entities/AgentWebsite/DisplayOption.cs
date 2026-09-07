namespace Gabriels.CRM.BusinessLayer.Entities.AgentWebsite
{
	/// <summary>
	/// Controls the way the Media Carousel is being displayed
	/// </summary>
	public class DisplayOption
	{
		private const string AllOptionString = "all";

		/// <summary>
		/// Can have the following values:
		/// "all" || "neighborhood" || "listing" || "custom"
		/// </summary>
		public string ActiveMedia { get; set; }

		/// <summary>
		/// Can have the following values:
		/// "all" || "active" || "inactive"
		/// </summary>
		public string Listing { get; set; }

		/// <summary>
		/// Can have the following values:
		/// "all" || "active" || "inactive"
		/// </summary>
		public string Neighborhood { get; set; }

		/// <summary>
		/// Can have the following values:
		/// "all" || "active" || "inactive"
		/// </summary>
		public string Custom { get; set; }

		public bool? UseMediaInRandomOrder { get; set; }

		public bool? AutoUpdateListings { get; set; }

		public bool? AutoActivate { get; set; }

		/// <summary>
		/// Which set of listings the carousel is built from:
		/// "AgentListings" || "BrokerListings". See <see cref="AgentWebsite.ListingSource"/>.
		/// </summary>
		/// <remarks>
		/// Records the choice the agent made, so the nightly sync knows which feed the carousel is
		/// meant to follow. This is the carousel-level switch; SlideOrigin on each slide records
		/// where that individual slide came from.
		/// </remarks>
		public string ListingSource { get; set; }

		public DisplayOption()
		{
			ActiveMedia = AllOptionString;
			Listing = AllOptionString;
			Neighborhood = AllOptionString;
			Custom = AllOptionString;

			AutoActivate = true;
			AutoUpdateListings = true;
			UseMediaInRandomOrder = false;
			ListingSource = AgentWebsite.ListingSource.AgentListings;
		}
	}
}
