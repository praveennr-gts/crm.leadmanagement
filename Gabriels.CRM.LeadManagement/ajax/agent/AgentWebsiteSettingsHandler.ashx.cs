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

        private const string GetDomainStatusCheck = "GetDomainStatusCheck";
        private const string GetDomainName = "GetDomainName";
        private const string SetDomainName = "SetDomainName";


        private const string GetSSLCertificateTicketStatus = "GetSSLCertificateTicketStatus";
        private const string GetSSLCertificateIsAddedStatus = "GetSSLCertificateIsAddedStatus";
        private const string SetSSLCertificate = "SetSSLCertificate";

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

                #region Agent's Website Design Studio - Settings - Domain Name tab

                case GetDomainStatusCheck:
                {
	                var result = await AgentWebsiteSettingsBL.GetDomainStatusCheckAsync();
	                return new ProcessActionResult
	                {
		                Status = true,
		                Data = result
	                };
                }

                case GetDomainName:
                {
	                var result = await AgentWebsiteSettingsBL.GetDomainNameAsync();
	                return new ProcessActionResult
	                {
		                Status = true,
		                Data = result
	                };
                }

                case SetDomainName:
                {
	                var domainName = ActionParameters.GetString("DomainName");
	                if (string.IsNullOrEmpty(domainName))
	                {
		                return new ProcessActionResult
		                {
			                Status = false,
			                Message = "Domain name is missing"
		                };
	                }

	                var response = await AgentWebsiteSettingsBL.SetDomainNameAsync(domainName);
	                return new ProcessActionResult
	                {
		                Status = true,
		                Data = response
	                };
                }

                case GetSSLCertificateTicketStatus:
                {
	                return new ProcessActionResult
	                {
		                Status = true,
		                Data = new
		                {
			                Status = await AgentWebsiteSettingsBL.GetSslTicketStatusAsync()
		                }
	                };
                }

                case GetSSLCertificateIsAddedStatus:
                {
	                return new ProcessActionResult
	                {
		                Status = true,
		                Data = new
		                {
			                SSLCertificateAdded = await AgentWebsiteSettingsBL.GetSslIsAddedStatusAsync()
		                }
	                };
                }

                case SetSSLCertificate:
                {
	                var isSslAdded = ActionParameters.GetBoolOrNull("SSLCertificateAdded") ?? true;
	                var response = await AgentWebsiteSettingsBL.SetSslCertificateAsync(isSslAdded);

	                return new ProcessActionResult
	                {
		                Status = true,
		                Data = response
	                };
                }

				#endregion Agent's Website Design Studio - Settings - Domain Name tab

				default:
                {
                    throw new Exception($"Action implementation is missing for {action}.");
                }
            }
        }
    }
}
