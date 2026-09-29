using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HomePageTemplate = Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite.HomePage.Template;

namespace Gabriels.CRM.BusinessLayer.AgentWebsite
{
	/// <summary>
	/// Agent Website Preview: a logged-in non-agent - broker or admin - sees an agent's website
	/// (home page template, navigation, carousel) without logging in as that agent.
	/// </summary>
	/// <remarks>
	/// Thin on purpose. Which agent is shown, the brokerage check and the active-only carousel are
	/// the _Preview procedures' (scripts PV-01 to PV-03); this class only refuses agents and maps
	/// the rows with the maps the studio already uses. Independent of the studio classes, so the
	/// feature can be removed by deleting it, its DAL and its handler.
	/// </remarks>
	public class AgentWebsitePreviewBL : BaseBL, IAgentWebsitePreviewBL
	{
		private readonly IAgentWebsitePreviewDAL _agentWebsitePreviewDAL;
		private readonly int _idAppUser;
		private readonly bool _canPreview;

		/// <summary>
		/// Creates the preview business layer for the logged-in user.
		/// </summary>
		/// <param name="agentWebsitePreviewDAL">The _Preview procedures.</param>
		/// <param name="applicationUserProvider">Supplies the logged-in user; only a non-agent may preview.</param>
		public AgentWebsitePreviewBL(IAgentWebsitePreviewDAL agentWebsitePreviewDAL,
			IApplicationUserProvider applicationUserProvider)
		{
			_agentWebsitePreviewDAL = agentWebsitePreviewDAL;

			var user = applicationUserProvider.GetApplicationUser();
			_idAppUser = user?.IdAppUser ?? 0;

			// Every non-agent is a broker, admins included - the rule the whole CRM follows.
			_canPreview = user != null && !user.IsAgent;
		}

		/// <summary>
		/// The previewed agent's current home page template.
		/// </summary>
		/// <param name="idAgent">The agent to preview, from the front end; null or empty previews the brokerage's default agent.</param>
		/// <returns>The template; null when there is none, or when the caller is an agent.</returns>
		public async Task<HomePageTemplate> GetHomePageActiveTemplateAsync(string idAgent)
		{
			if (!_canPreview)
			{
				return null;
			}

			var result = await _agentWebsitePreviewDAL.GetHomePageActiveTemplateAsync(_idAppUser, idAgent);
			return result == null ? null : Mapper.Map<HomePageTemplate>(result);
		}

		/// <summary>
		/// The previewed agent's navigation.
		/// </summary>
		/// <param name="idAgent">The agent to preview, from the front end; null or empty previews the brokerage's default agent.</param>
		/// <returns>The CurrentPages JSON; null when there is none, or when the caller is an agent.</returns>
		public async Task<string> GetNavigationAsync(string idAgent)
			=> _canPreview
				? await _agentWebsitePreviewDAL.GetNavigationAsync(_idAppUser, idAgent)
				: null;

		/// <summary>
		/// The previewed agent's carousel as the website shows it: the active slides, in order.
		/// </summary>
		/// <param name="idAgent">The agent to preview, from the front end; null or empty previews the brokerage's default agent.</param>
		/// <returns>The active slides, ordered by OrderNo; empty when there are none, or when the caller is an agent.</returns>
		public async Task<IEnumerable<Slide>> GetActiveSlidesAsync(string idAgent)
		{
			if (!_canPreview)
			{
				return Enumerable.Empty<Slide>();
			}

			var result = (await _agentWebsitePreviewDAL.GetActiveSlidesAsync(_idAppUser, idAgent))?.ToList();
			return result != null && result.Any()
				? Mapper.Map<List<Slide>>(result)
				: Enumerable.Empty<Slide>();
		}
	}
}
