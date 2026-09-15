namespace Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite
{
	/// <summary>
	/// Controls the way the Media Carousel is being displayed
	/// </summary>
	public class DisplayOptionInfo
	{
		private const string AllOptionString = "all";

		private const string AgentListingsOptionString = "AgentListings";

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
		/// Which set of listings the carousel is built from: "AgentListings" || "BrokerListings".
		/// </summary>
		public string ListingSource { get; set; }

		public DisplayOptionInfo()
		{
			ActiveMedia = AllOptionString;
			Listing = AllOptionString;
			Neighborhood = AllOptionString;
			Custom = AllOptionString;

			AutoActivate = true;
			AutoUpdateListings = true;
			UseMediaInRandomOrder = false;
			ListingSource = AgentListingsOptionString;
		}
	}
}
