using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;
using HomePageTemplate = Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite.HomePage.Template;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	/// <summary>
	/// Agent Website Preview: a logged-in non-agent - broker or admin - sees an agent's website
	/// (home page template, navigation, carousel) without logging in as that agent.
	/// </summary>
	/// <remarks>
	/// Which agent is shown is decided by the _Preview procedures: an agent of the caller's own
	/// brokerage shows that agent; no IdAgent, an unknown one or another brokerage's shows the
	/// brokerage's default agent. An agent caller gets nothing, without a database call.
	/// Read-only, and independent of the studio classes on purpose - the feature may be removed.
	/// </remarks>
	public interface IAgentWebsitePreviewBL
	{
		/// <summary>
		/// The previewed agent's current home page template.
		/// </summary>
		/// <param name="idAgent">The agent to preview, from the front end; null or empty previews the brokerage's default agent.</param>
		/// <returns>The template; null when there is none, or when the caller is an agent.</returns>
		Task<HomePageTemplate> GetHomePageActiveTemplateAsync(string idAgent);

		/// <summary>
		/// The previewed agent's navigation.
		/// </summary>
		/// <param name="idAgent">The agent to preview, from the front end; null or empty previews the brokerage's default agent.</param>
		/// <returns>The CurrentPages JSON; null when there is none, or when the caller is an agent.</returns>
		Task<string> GetNavigationAsync(string idAgent);

		/// <summary>
		/// The previewed agent's carousel as the website shows it: the active slides, in order.
		/// </summary>
		/// <param name="idAgent">The agent to preview, from the front end; null or empty previews the brokerage's default agent.</param>
		/// <returns>The active slides, ordered by OrderNo; empty when there are none, or when the caller is an agent.</returns>
		Task<IEnumerable<Slide>> GetActiveSlidesAsync(string idAgent);
	}
}
