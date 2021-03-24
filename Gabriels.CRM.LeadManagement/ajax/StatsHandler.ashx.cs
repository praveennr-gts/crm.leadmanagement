using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.MassEmail;
using Gabriels.CRM.BusinessLayer.Tags.Getters;
using Gabriels.CRM.LeadManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Lead;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;
using LeadManagement.Utilities;
using Gabriels.CRM.BusinessLayer.Entities.Lead;
using LatestLeadMessage = Gabriels.CRM.BusinessLayer.Entities.Lead.LatestLeadMessage;

namespace LeadManagement.ajax
{
    /// <summary>
    /// Summary description for StatsHandler
    /// </summary>
    public class StatsHandler : AjaxHandler, IReadOnlySessionState
    {
        private const string GetLeadMessage = "GetLeadMessage";
        private const string GetLeadCount = "GetLeadCount";
        private const string GetAllActivityType = "GetAllActivityType";
        private const string GetAgentActivitySummary = "GetAgentActivitySummary";
        private const string AeConfiguration = "AEConfiguration";
        private const string AppendAeProjectLog = "AppendAEProjectLog";
        private const string GetContactStatusCount = "GetContactStatusCount";
        private const string GetTagCount = "GetTagCount";
        private const string GetActivityType = "GetActivityType";
        private const string GetSuggest = "GetSuggest";
        private const string GetLaunchAllStatus = "GetLaunchAllStatus";
        private const string GetLaunchStatusById = "GetLaunchStatusById";
        private const string UpdateLaunchStatus = "UpdateLaunchStatus";
        private const string GetMassEmailStats = "GetMassEmailStats";
        private const string GetMassEmailClickThroughUrlStats = "GetMassEmailClickThroughUrlStats";
        private const string GetMassEmailContactStats = "GetMassEmailContactStats";
        private const string GetPredefinedTagValues = "GetPredefinedTagValues";
        private const string GetFullLocationSuggest = "GetFullLocationSuggest";

        public IDXServiceProxyBL DxServiceProxyBL { get; set; }
        public IMassEmailBL MassEmailBL { get; set; }
        public IAppUserTagsSearcher AppUserTagsGetter { get; set; }
		public IContactsBL ContactsBL { get; set; }
        public ILeadStatsBL LeadStatsBL { get; set; }
        public ICustomerStatusBL CustomerStatusBL { get; set; }

        /// <inheritdoc />
        public override async Task<ProcessActionResult> GetActionResult(string action)
        {
            switch (action)
            {
                case GetLeadMessage:
                {
                    var recordCount = (ActionParameters.GetInt("count") == 0)
                        ? 10
                        : ActionParameters.GetInt("count");
                    var latestLeadMessage = (await CustomerStatusBL.GetLatestLeadMessageAsync(recordCount)).ToList();
                    var latestLeadMessages = new List<LatestLeadMessage>();

                        var pageNumber = recordCount / 10;
	                    bool eof;
	                    latestLeadMessages.AddRange((latestLeadMessage).Skip((pageNumber - 1) * 10));

	                    if (latestLeadMessage.Count > 10)
	                    {
		                    latestLeadMessages = latestLeadMessage.Take(10).ToList();
		                    eof = false;
	                    }
	                    else
	                    {
		                    latestLeadMessages = latestLeadMessage.Take(latestLeadMessage.Count).ToList();
		                    eof = true;
	                    }
	                    
	                    return new ProcessActionResult
	                    {
		                    Status = true,
		                    Data = new {leadMessage = latestLeadMessages.ToArray(), eof},
		                    Message = string.Empty
	                    };
                }

                case GetLeadCount:
                {
	                //TODO: should we modify here as well to load the data by team - that requires changes from Brians side
	                var latestLeadCount = await LeadStatsBL.GetLatestLeadCountAsync(
		                ActionParameters.GetInt("mode"),
		                ActionParameters.GetInt("IdContactStatus"),
		                ActionParameters.GetString("IdAgent"));
	                var timezoneBL = Container.Resolve<ITimeZoneBL>();
                        return new ProcessActionResult
	                {
		                Status = true,
		                Data = new
		                {
			                leadCount = latestLeadCount.Select(item =>
				                new KeyValuePair<string, long?>(timezoneBL.ConvertDateTimeToString(
					                timezoneBL.ConvertToLocalDateTime(item.ReportDate,
						                AuthenticationManager.CurrentUser.UTCOffsetMinutes), "yyyy-MM-dd"), item.ReportCount)).ToArray()
		                }
	                };
                }

                case GetAllActivityType:
                {
                    var actTypes = await ContactsBL.GetActivityTypesAsync(false, false, ActionParameters.GetString("IdTeam"));
                    var statsActivityTypes = actTypes.Where(a => a.EnableStats)
                        .Select(a => new KeyValuePair<string, int>(a.Description, a.Type)).ToList();
                    return new ProcessActionResult
                    {
                        Status = true,
                        Data = new {activityType = statsActivityTypes.ToArray()}
                    };

                }

                case GetAgentActivitySummary:
                {
                    var timeUnit = ActionParameters.GetInt("TimeUnit");
                    var idTeam = ActionParameters.GetString("IdTeam");
                    var idContactStatus = ActionParameters.GetInt("IdContactStatus");
                    var summary = await LeadStatsBL.GetAgentActivitySummaryAsync(timeUnit, idTeam, idContactStatus);
                    return new ProcessActionResult
                    {
                        Status = true,
                        Data = new {activitySummary = summary}
                    };
                }

                case AeConfiguration:
                {
                    var aeConfig = AEProjectController.GetAEProjectConfig();
                    var result = aeConfig.GroupBy(p => p.GroupName, p => new {Key = p.Name, Value = p.IdaeProject},
                        (key, g) => new
                        {
                            group = key,
                            type = g.ToList()
                        }
                    );
                    return new ProcessActionResult
                    {
                        Status = true, Data = new {config = result}
                    };
                }

                case AppendAeProjectLog:
                {
                    var appended = AEProjectController.AppendAEProjectLog(ActionParameters.GetInt("IdAEProject"),
                        ActionParameters.GetString("Description"),
                        ActionParameters.GetInt("TimeSpent"),
                        ActionParameters.GetString("InteractionVia"),
                        ActionParameters.GetInt("ProjectValue"),
                        ActionParameters.GetString("ProjectFiles"),
                        ActionParameters.GetString("ProjectUrls"),
                        ActionParameters.GetString("Category"),
                        ActionParameters.GetString("IdAgents"),
                        ActionParameters.GetString("IdListing"),
                        ActionParameters.GetInt("Rating"),
                        ActionParameters.GetString("Comments"),
                        ActionParameters.Exists("IsCharged") ? "Y" : "N",
                        ActionParameters.Exists("ShowOnListingReport") ? "Y" : "N");

                    return new ProcessActionResult
                    {
                        Status = appended,
                        Message = appended ? "AE Project Log Success" : "Error logging AE Project"
                    };
                }

                case GetContactStatusCount:
                {
	                //TODO: should we modify here as well to load the data by team - that requires changes from Brians side
	                var contactStatusCount = await LeadStatsBL.GetContactStatusCountAsync();

	                var result = contactStatusCount
		                .Select(item => new KeyValuePair<string, long?>(item.Name, item.CNT)).ToArray();

	                return new ProcessActionResult
	                {
		                Status = true, Data = new {contactStatusCount = result}
	                };
                }

                case GetTagCount:
                {
                    var tags = await AppUserTagsGetter.GetAsync();
                    var result = tags.Select(t => new {name = t.Name, count = t.NumberOfContacts});
                    return new ProcessActionResult
                    {
                        Status = true, Data = new {tagSummaryCount = result.Take(12).ToArray()}
                    };
                }

                case GetActivityType:
                {
                    var isCustomer = ActionParameters.GetBoolorNull("isCustomer") ?? false;

					var isCompanyLead = FeatureConfiguration.IsFeatureEnabled("enableCompanyLead") &&
						(ActionParameters.GetBoolorNull("isCompanyLead") ?? false);

					var activityTypes = await ContactsBL.GetActivityTypesAsync(isCustomer, isCompanyLead);
                    return new ProcessActionResult
                    {
                        Status = true, Data = new
                        {
                            activityType = activityTypes.Select(item => new
                            {
                                Key = item.Description, Value = item.Type, Category = item.CategoryName
                            })
                        }
                    };
                }

                case GetSuggest:
                {
	                var results = await DxServiceProxyBL.GetLocationSuggestResultAsync(ActionParameters.GetString("keyword"),
	                    ActionParameters.GetBoolorNull("suggestWithCount") ?? false,
	                    ActionParameters.GetString("levels"));


					var suggest = results.Select(result => new KeyValuePair<string, string>(
                        result.SuggestFull, $"{result.IdRegionsFull}:{result.IdRegion}"));

                    return new ProcessActionResult
                    {
                        Status = true, Data = new {suggest = suggest.ToArray()}
                    };
                }

                case GetFullLocationSuggest:
                {
	                var results = await DxServiceProxyBL.GetLocationSuggestResultAsync(ActionParameters.GetString("keyword"),
		                ActionParameters.GetBoolorNull("suggestWithCount") ?? false,
		                ActionParameters.GetString("levels"));

	                return new ProcessActionResult
	                {
		                Status = true,
		                Data = results
					};
                }

				case GetLaunchAllStatus:
				{
					var customerAllStatus = await LeadStatsBL.GetCustomerAllStatusAsync();
                    return new ProcessActionResult
                    {
                        Status = true,
                        Data = new
                        {
	                        lauchAllStatus = customerAllStatus.Select(item => new KeyValuePair<string, int>(item.Name, item.IdLaunchStatus)).ToArray()
                        }
                    };
                }

                case GetLaunchStatusById:
                {
                    var customerStatus = await CustomerStatusBL.GetCustomerStatusByIdAsync(ActionParameters.GetInt("IdLead"));

                    return new ProcessActionResult
                    {
                        Status = true,
                        Data = new {customerStatus = customerStatus.ToArray()}
                    };
                }

                case UpdateLaunchStatus:
                {
                    var status = await CustomerStatusBL.UpdateLaunchStatusAsync(
                        ActionParameters.GetInt("IdLead"),
                        ActionParameters.GetInt("IdLaunchStatus"),
                        ActionParameters.GetString("date"));

                    return new ProcessActionResult
                    {
                        Status = status,
                        Message = status
                            ? "Success updating launch status"
                            : "Error updating lunch status"
                    };
                }

                case GetMassEmailStats:
                {
                    var massEmailStats =
                        await MassEmailBL.GetMassEmailStatsAsync(ActionParameters.GetInt("IdCampaign"));

                    return new ProcessActionResult
                    {
                        Status = true, Data = new {massEmailStats}
                    };
                }

                case GetMassEmailClickThroughUrlStats:
                {
                    var clickThroughUrlStats = await MassEmailBL.GetMassEmailClickThroughUrlStatsAsync(
                        ActionParameters.GetInt("IdCampaign"));

                    return new ProcessActionResult
                    {
                        Status = true, Data = new {clickThroughUrlStats}
                    };
                }

                case GetMassEmailContactStats:
                {
                    var massEmailContactsStats = await MassEmailBL.GetMassEmailContactStatsAsync(
                        idCampaign: ActionParameters.GetInt("idCampaign"),
                        clickThroughUrl: ActionParameters.GetString("clickThroughUrl"),
                        validationStatus: string.IsNullOrEmpty(ActionParameters.GetString("validationStatus"))
                            ? null
                            : ActionParameters.GetIntOrNull("validationStatus"),
                        recordsFrom: ActionParameters.GetIntOrNull("recordsFrom") ?? 0,
                        recordsTo: ActionParameters.GetIntOrNull("recordsTo") ?? 100,
                        orderBy: ActionParameters.GetString("orderBy") ?? "name",
                        orderAscending: ActionParameters.GetBoolorNull("orderAscending") ?? false
                    );

                    return new ProcessActionResult
                    {
                        Status = true, Data = new
                        {
                            massEmailContactsStats = massEmailContactsStats.Item1,
                            totalResults = massEmailContactsStats.Item2
                        }
                    };
                }

                case GetPredefinedTagValues:
                {
                    var contactTags = await AppUserTagsGetter.GetAsync();
                    return new ProcessActionResult
                    {
                        Status = true, Data = new {predefinedTags = contactTags.Where(c => c.IsPredefined).ToArray()}
                    };
                }

                //default:
                //    throw new Exception($"Action implementation is missing for {action}.");
            }

            if (!HttpContext.Current.Response.IsClientConnected)
            {
                return new ProcessActionResult
                {
                    Status = false,
                    Message = "Error Processing Stats - Client is not connected."
                };
            }

            return new ProcessActionResult
            {
                Status = false,
                Message = "Error Processing Stats."
            };
        }
    }
}