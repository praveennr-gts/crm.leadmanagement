using Gabriels.CRM.BusinessLayer.DXServiceProxy;
using Gabriels.CRM.BusinessLayer.MassEmail;
using Gabriels.CRM.BusinessLayer.Tags.Getters;
using Gabriels.CRM.LeadManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using Gabriels.CRM.BusinessLayer.Contacts;
using LeadManagement.Utilities;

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
        public IDXServiceProxyBL DxServiceProxyBL { get; set; }
        public IMassEmailBL MassEmailBL { get; set; }
        public IAppUserTagsSearcher AppUserTagsGetter { get; set; }
		public IContactsBL ContactsBL { get; set; }

		private static readonly Regex UsZipRegex =
            new Regex(@"^[0-9]{5}$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex CanRegex =
            new Regex(@"^[ABCEGHJKLMNPRSTVXY]\d[ABCEGHJKLMNPRSTVWXYZ] ?\d[ABCEGHJKLMNPRSTVWXYZ]\d$",
                RegexOptions.IgnoreCase | RegexOptions.Compiled);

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
                    return LeadController.GetLatestLeadMessage(recordCount);
                    //List<LatestLeadMessage> latestLeadMessage = currentUser.GetLatestLeadMessage(recordCount);
                    //return new ProcessActionResult
                    //                   {Status = true, Data = new {leadMessage = latestLeadMessage.ToArray()}};
                }

                case GetLeadCount:
                {
                    //TODO: should we modify here as well to load the data by team - that requires changes from Brians side
                    var latestLeadCount = LeadController.GetLatestLeadCount(
                        ActionParameters.GetInt("mode"),
                        ActionParameters.GetInt("IdContactStatus"),
                        ActionParameters.GetString("IdAgent"));
                    return new ProcessActionResult
                    {
                        Status = true,
                        Data = new {leadCount = latestLeadCount.ToArray()}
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
                    var summary = LeadController.GetAgentActivitySummary(timeUnit, idTeam, idContactStatus);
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
                    var contactStatusCount = LeadController.GetContactStatusCount();
                    var result = contactStatusCount.Select(kvp => new
                    {
                        name = kvp.Key, count = (long?) kvp.Value
                    }).ToList();
                    return new ProcessActionResult
                    {
                        Status = true, Data = new {contactStatusCount = result.ToArray()}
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
                    var suggestWithCount = ActionParameters.GetBoolorNull("suggestWithCount") ?? false;
                    var levels = ActionParameters.GetString("levels");

                    var regionLevels = new List<int>();
                    if (!string.IsNullOrEmpty(levels))
                    {
                        int i;
                        regionLevels.AddRange(levels.Split(',').Select(level => int.TryParse(level, out i) ? i : -1)
                            .Where(level => Enum.IsDefined(typeof(RegionLevel), level)));
                    }
                    else
                    {
                        regionLevels.AddRange(new List<int>
                        {
                            (int) RegionLevel.Country, (int) RegionLevel.State, (int) RegionLevel.City,
                            (int) RegionLevel.Neighborhood
                        });
                    }

                    var keyword = ActionParameters.GetString("keyword");

                    var recordType = ActionParameters.GetString("recordType");
                    var recordTypeList = new List<string>();
                    if (!string.IsNullOrEmpty(recordType))
                    {
                        recordTypeList.AddRange(recordType.Split(',')
                            .Where(type => Enum.IsDefined(typeof(Record_Type), type))
                            .Select(t => t.Replace("_", " ").Trim()));
                    }

                    var results = regionLevels.Contains((int) RegionLevel.Zip) &&
                                  (UsZipRegex.IsMatch(keyword) || CanRegex.IsMatch(keyword))
                        ? await DxServiceProxyBL.GetRegionsByZipAsync(keyword)
                        : suggestWithCount
                            ? await DxServiceProxyBL.GetRegionsByNameWithCountAsync(keyword, "sales", regionLevels,
                                recordTypeList)
                            : await DxServiceProxyBL.GetRegionsByNameAsync(keyword, regionLevels);

                    var suggest = results.Select(result => new KeyValuePair<string, string>(
                        result.SuggestFull, $"{result.IdRegionsFull}:{result.IdRegion}"));

                    return new ProcessActionResult
                    {
                        Status = true, Data = new {suggest = suggest.ToArray()}
                    };
                }

                case GetLaunchAllStatus:
                {
                    var customerAllStatus = LeadController.GetCustomerAllStatus();
                    return new ProcessActionResult
                    {
                        Status = true,
                        Data = new {lauchAllStatus = customerAllStatus.ToArray()}
                    };
                }

                case GetLaunchStatusById:
                {
                    var customerStatus = LeadController.GetCustomerStatusById(ActionParameters.GetInt("IdLead"));
                    return new ProcessActionResult
                    {
                        Status = true,
                        Data = new {customerStatus = customerStatus.ToArray()}
                    };
                }

                case UpdateLaunchStatus:
                {
                    var status = LeadController.UpdateLaunchStatus(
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