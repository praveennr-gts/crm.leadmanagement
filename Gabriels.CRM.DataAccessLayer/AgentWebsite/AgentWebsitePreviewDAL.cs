using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Collections.Generic;
using System.Threading.Tasks;
using HomePageTemplateInfo = Gabriels.CRM.DataAccessLayer.Entities.BrokerWebsite.HomePage.TemplateInfo;

namespace Gabriels.CRM.DataAccessLayer.AgentWebsite
{
	/// <summary>
	/// Agent Website Preview: calls the three _Preview procedures. Each one is the live procedure
	/// plus the IdAgent resolution and the brokerage check (scripts PV-01 to PV-03).
	/// </summary>
	public class AgentWebsitePreviewDAL : BaseDataAccessLayer, IAgentWebsitePreviewDAL
	{
		/// <summary>
		/// Creates the preview data access over the CRM database.
		/// </summary>
		/// <param name="sqlConfigurationProvider">The CRM database connection settings.</param>
		/// <param name="queryStatsMessageProvider">Records query statistics.</param>
		public AgentWebsitePreviewDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		/// <summary>
		/// The previewed agent's current home page template.
		/// </summary>
		/// <param name="idAppUser">The logged-in non-agent.</param>
		/// <param name="idAgent">The agent to preview; null or empty previews the brokerage's default agent.</param>
		/// <returns>The template row; null when there is none.</returns>
		public async Task<HomePageTemplateInfo> GetHomePageActiveTemplateAsync(int idAppUser, string idAgent)
			=> await QueryFirstOrDefaultAsync<HomePageTemplateInfo>("usp_CRM_AgentWebsiteGetHomePageActiveTemplate_Preview", new
			{
				IdAppUser = idAppUser,
				IdAgent = idAgent
			});

		/// <summary>
		/// The previewed agent's navigation.
		/// </summary>
		/// <param name="idAppUser">The logged-in non-agent.</param>
		/// <param name="idAgent">The agent to preview; null or empty previews the brokerage's default agent.</param>
		/// <returns>The CurrentPages JSON; null when there is none.</returns>
		public async Task<string> GetNavigationAsync(int idAppUser, string idAgent)
			=> await QueryFirstOrDefaultAsync<string>("usp_CRM_AgentWebsiteNavigation_GetNavigation_Preview", new
			{
				IdAppUser = idAppUser,
				IdAgent = idAgent
			});

		/// <summary>
		/// The previewed agent's active carousel slides, in carousel order.
		/// </summary>
		/// <param name="idAppUser">The logged-in non-agent.</param>
		/// <param name="idAgent">The agent to preview; null or empty previews the brokerage's default agent.</param>
		/// <returns>The active slide rows, ordered by OrderNo.</returns>
		/// <remarks>
		/// Every slide type - the procedure's @Type is left at its NULL default. Active-only and the
		/// order are the procedure's (PV-03), so nothing is filtered or sorted here.
		/// </remarks>
		public async Task<IEnumerable<SlideInfo>> GetActiveSlidesAsync(int idAppUser, string idAgent)
			=> await QueryAsync<SlideInfo>("usp_CRM_AgentWebsiteMediaCarousel_GetSlides_Preview", new
			{
				IdAppUser = idAppUser,
				IdAgent = idAgent
			});
	}
}
