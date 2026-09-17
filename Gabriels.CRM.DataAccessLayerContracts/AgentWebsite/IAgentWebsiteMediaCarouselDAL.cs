namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	/// <summary>
	/// The agent website studio's Media Carousel: the usp_CRM_AgentWebsiteMediaCarousel_* procedures.
	/// Same operations as every studio; nothing extra.
	/// </summary>
	/// <remarks>
	/// Called with a broker's IdAppUser this reaches the brokerage's default-agent carousel - the
	/// template new agents are created from. The procedures route that case themselves; callers do
	/// nothing special.
	/// </remarks>
	public interface IAgentWebsiteMediaCarouselDAL : IWebsiteMediaCarouselDAL
	{
	}
}
