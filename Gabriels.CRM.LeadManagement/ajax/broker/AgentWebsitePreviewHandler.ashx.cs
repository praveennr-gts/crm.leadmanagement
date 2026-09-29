using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.LeadManagement;
using System;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace LeadManagement.ajax.broker
{
	/// <summary>
	/// Agent Website Preview: a logged-in non-agent - broker or admin - previews an agent's website
	/// without logging in as that agent. Three read-only actions, each the preview twin of a studio
	/// action, with the same response shape so the front end can reuse its rendering.
	/// </summary>
	/// <remarks>
	/// Every action takes an optional "IdAgent". An agent of the caller's own brokerage shows that
	/// agent; no IdAgent, an unknown one or another brokerage's shows the brokerage's default
	/// agent - the _Preview procedures decide it. Agents are refused, once, at the top.
	/// Independent of the studio handlers on purpose - the feature may be removed.
	/// </remarks>
	public class AgentWebsitePreviewHandler : AjaxHandler, IReadOnlySessionState
	{
		// Same names as the studio actions they preview (AgentHandler, AgentWebsiteNavigationHandler,
		// MediaCarouselHandler).
		private const string GetHomePageActiveTemplate = "GetHomePageActiveTemplate";
		private const string GetNavigation = "getNavigation";
		private const string GetAgentWebsiteSlides = "getAgentWebsiteSlides";

		private const string IdAgentParameter = "IdAgent";

		public IApplicationUserProvider ApplicationUserProvider { get; set; }

		public IAgentWebsitePreviewBL AgentWebsitePreviewBL { get; set; }

		/// <summary>
		/// Runs one preview action for the logged-in non-agent.
		/// </summary>
		/// <param name="action">The action name.</param>
		/// <returns>The action's result, in the same shape as the studio action it previews.</returns>
		/// <exception cref="Exception">The action is not one of the three preview actions.</exception>
		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			// USER TYPE gate, in one place: every non-agent may preview, admins included. The
			// business layer refuses too; this one carries the message.
			var user = ApplicationUserProvider.GetApplicationUser();
			if (user == null || user.IsAgent)
			{
				return NonAgentUserRequired(action);
			}

			var idAgent = ActionParameters.GetStringOrNull(IdAgentParameter);

			switch (action)
			{
				/*
				 * action: "GetHomePageActiveTemplate"
				 * params: { "IdAgent": "815-a-..." }   // optional
				 * response: the Template, as AgentHandler's GetHomePageActiveTemplate returns it; null when none
				 */
				case GetHomePageActiveTemplate:
				{
					return new ProcessActionResult
					{
						Status = true,
						Data = await AgentWebsitePreviewBL.GetHomePageActiveTemplateAsync(idAgent)
					};
				}

				/*
				 * action: "getNavigation"
				 * params: { "IdAgent": "815-a-..." }   // optional
				 * response: { currentPages }, as AgentWebsiteNavigationHandler's getNavigation returns it
				 */
				case GetNavigation:
				{
					var currentPages = await AgentWebsitePreviewBL.GetNavigationAsync(idAgent);

					return new ProcessActionResult
					{
						Status = !string.IsNullOrWhiteSpace(currentPages),
						Data = !string.IsNullOrWhiteSpace(currentPages)
							? new { currentPages }
							: null,
						Message = !string.IsNullOrWhiteSpace(currentPages)
							? string.Empty
							: "The navigation of the previewed agent website could not be retrieved. Please try again or contact support."
					};
				}

				/*
				 * action: "getAgentWebsiteSlides"
				 * params: { "IdAgent": "815-a-..." }   // optional
				 * response: { carousel: { DisplayOption, Slides } }, as MediaCarouselHandler's
				 *           getAgentWebsiteSlides returns it - but Slides holds only the ACTIVE slides,
				 *           ordered by OrderNo, and DisplayOption holds the defaults, not the agent's
				 *           (there is no preview procedure for it - improvement P13).
				 */
				case GetAgentWebsiteSlides:
				{
					var slides = await AgentWebsitePreviewBL.GetActiveSlidesAsync(idAgent);
					var carousel = new MediaCarousel(slides, new DisplayOption());

					return new ProcessActionResult
					{
						Status = true,
						Data = new { carousel }
					};
				}

				default:
					throw new Exception($"Action implementation is missing for {action}.");
			}
		}

		/// <summary>
		/// The answer to a preview action from an agent, or from a request with no logged-in user.
		/// </summary>
		/// <param name="action">The action that was refused.</param>
		/// <returns>A failed result with the reason.</returns>
		private static ProcessActionResult NonAgentUserRequired(string action)
			=> new ProcessActionResult
			{
				Status = false,
				Message = $"This action \"{action}\" previews an agent's website for brokerage users. Your account manages an agent website."
			};
	}
}
