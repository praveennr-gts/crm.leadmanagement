using Gabriels.CRM.BusinessLayer.AgentWebsite;
using Gabriels.CRM.BusinessLayer.Entities.AgentWebsite;
using LeadManagement.ajax;
using System;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace Gabriels.CRM.LeadManagement.ajax.agent
{
    /// <summary>
    /// Summary description for AgentWebsiteSettingsHandler
    /// </summary>
    public class AgentWebsiteSettingsHandler : AjaxHandler, IReadOnlySessionState
    {
        private const string GetSeo = "getSeo";
        private const string SetSeo = "setSeo";

        public IAgentWebsiteSettingsBL AgentWebsiteSettingsBL { get; set; }

        public override async Task<ProcessActionResult> GetActionResult(string action)
        {
            switch (action)
            {
                case GetSeo:
                {
                    var defaultSeo = await AgentWebsiteSettingsBL.GetSeoAsync(true);
                    var customSeo = await AgentWebsiteSettingsBL.GetSeoAsync();

                    return new ProcessActionResult
                    {
                        Status = true,
                        Data = new
                        {
                            defaultSEO = defaultSeo,
                            customSEO = customSeo
                        }
                    };
                }

                case SetSeo:
                {
                    var seo = new AgentWebsiteSeo
                    {
                        HomePagePageMetaTitle = ActionParameters.GetString("HomePagePageMetaTitle"),
                        HomePagePageMetaDescription = ActionParameters.GetString("HomePagePageMetaDescription"),
                        SearchResultsPagePageMetaTitle = ActionParameters.GetString("SearchResultsPagePageMetaTitle"),
                        SearchResultsPagePageMetaDescription = ActionParameters.GetString("SearchResultsPagePageMetaDescription"),
                        ListingDetailsPagePageMetaTitle = ActionParameters.GetString("ListingDetailsPagePageMetaTitle"),
                        ListingDetailsPagePageMetaDescription = ActionParameters.GetString("ListingDetailsPagePageMetaDescription"),
                        AgentProfilePagePageMetaTitle = ActionParameters.GetString("AgentProfilePagePageMetaTitle"),
                        AgentProfilePagePageMetaDescription = ActionParameters.GetString("AgentProfilePagePageMetaDescription")
                    };

                    var response = await AgentWebsiteSettingsBL.SetSeoAsync(seo);

                    return new ProcessActionResult
                    {
                        Status = true,
                        Data = response
                    };
                }

                default:
                {
                    throw new Exception($"Action implementation is missing for {action}.");
                }
            }
        }
    }
}