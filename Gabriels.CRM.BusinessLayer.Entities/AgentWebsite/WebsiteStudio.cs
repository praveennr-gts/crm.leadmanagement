namespace Gabriels.CRM.BusinessLayer.Entities.AgentWebsite
{
	/// <summary>
	/// Which website studio a Media Carousel operation is aimed at. This is about the CAROUSEL, not
	/// the user: a broker works in both studios - their own website in the broker studio, the
	/// brokerage's default-agent template in the agent studio.
	/// </summary>
	/// <remarks>
	/// Kept separate from the user type on purpose. Deciding the studio from whether the user is a
	/// broker is exactly the mistake this replaces: it made the default agent unreachable and sent a
	/// broker's agent-studio actions to their own website.
	/// </remarks>
	public enum WebsiteStudio
	{
		/// <summary>Agent website studio - the AgentWebsite stored procedures.</summary>
		AgentWebsite,

		/// <summary>Broker website studio - the BrokerWebsite stored procedures. Brokers only.</summary>
		BrokerWebsite
	}
}
