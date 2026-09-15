namespace Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite
{
	public class SlideInfo
	{
		public int IdSlide { get; set; }

		public string IdListing { get; set; }

		public string Title { get; set; }

		public string Active { get; set; }

		public string ClickThroughLink { get; set; }

		public string ImageUrl { get; set; }

		public string VideoUrl { get; set; }

		public string Type { get; set; }

		public int OrderNo { get; set; }

		public string Location { get; set; }

		/// <summary>
		/// Where the slide came from: AgentSelected, InheritedFromDefaultAgent, BrokerFallback
		/// or AutoActivated. See <see cref="SlideOrigin"/>. Brokerage-sourced slides are removed
		/// once an agent has listings of their own, so this has to be recorded rather than guessed.
		/// </summary>
		public string SlideOrigin { get; set; }
	}
}
