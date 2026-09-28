using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using System.Collections.Generic;
using System.Threading.Tasks;
using HomePageTemplateInfo = Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite.HomePage.TemplateInfo;

namespace Gabriels.CRM.DataAccessLayerContracts.AgentWebsite
{
	/// <summary>
	/// Agent Website Preview: the _Preview procedures, which read an agent's website for a
	/// logged-in non-agent without that non-agent logging in as the agent.
	/// </summary>
	/// <remarks>
	/// Every procedure takes the caller's IdAppUser and the IdAgent to preview, and decides the
	/// rest itself: an agent of the caller's own brokerage returns that agent's data; no IdAgent,
	/// an unknown one or another brokerage's returns the brokerage's default agent. Read-only.
	/// Kept apart from the studio DALs on purpose - the feature may be removed.
	/// </remarks>
	public interface IAgentWebsitePreviewDAL
	{
		/// <summary>
		/// The previewed agent's current home page template.
		/// </summary>
		/// <param name="idAppUser">The logged-in non-agent.</param>
		/// <param name="idAgent">The agent to preview; null or empty previews the brokerage's default agent.</param>
		/// <returns>The template row; null when there is none.</returns>
		Task<HomePageTemplateInfo> GetHomePageActiveTemplateAsync(int idAppUser, string idAgent);

		/// <summary>
		/// The previewed agent's navigation.
		/// </summary>
		/// <param name="idAppUser">The logged-in non-agent.</param>
		/// <param name="idAgent">The agent to preview; null or empty previews the brokerage's default agent.</param>
		/// <returns>The CurrentPages JSON; null when there is none.</returns>
		Task<string> GetNavigationAsync(int idAppUser, string idAgent);

		/// <summary>
		/// The previewed agent's active carousel slides, in carousel order.
		/// </summary>
		/// <param name="idAppUser">The logged-in non-agent.</param>
		/// <param name="idAgent">The agent to preview; null or empty previews the brokerage's default agent.</param>
		/// <returns>The active slide rows, ordered by OrderNo.</returns>
		Task<IEnumerable<SlideInfo>> GetActiveSlidesAsync(int idAppUser, string idAgent);
	}
}
