using Gabriels.CRM.LeadManagement;
using System;
using System.Linq;
using System.Net;

namespace LeadManagement.Includes.ajax
{
    public class ServiceProviders : BaseAjaxPage
    {
        protected void Page_Load(object Sender, EventArgs E)
        {
            var returnValue = string.Empty;
            ProcessActionResult actionResult;
            switch (Action)
            {
                case PageAction.ViewAll:
                {
                    var providers = ServiceProviderController.GetServiceProviders(
                        ActionParameters.GetIntOrNull("IdServiceProviderCategory"));
                    var strAllTags = string.Join(",", providers.Select(serviceProvider => serviceProvider.Tag).ToArray());
                    var allTags = strAllTags.Split(',').Distinct().ToArray();
                    actionResult = new ProcessActionResult
                    {
                        Message = string.Empty,
                        Status = true,
                        Data = new
                        {
                            serviceProviders = providers,
                            tags = allTags
                        }
                    };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                }

                case PageAction.ViewAllReviews:
                {
                    var reviews = ServiceProviderController.GetServiceProviderReviews(
                        ActionParameters.GetInt("IdServiceProvider"));
                    foreach (var review in reviews)
                    {
                        var myAgents = UserController.GetBrokerAgents();
                        var agentInfo = LeadManagementHelper.AgentLookupById(myAgents, review.IdAgent);
                        review.AgentName = string.IsNullOrEmpty(agentInfo.AgentName) ? "Admin" : agentInfo.AgentName;
                    }

                    actionResult = new ProcessActionResult
                    {
                        Message = string.Empty,
                        Status = true,
                        Data = new
                        {
                            serviceProviderReviews = reviews
                        }
                    };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                }

                case PageAction.Detail:
                {
                    var provider = ServiceProviderController.GetServiceProvider(
                        ActionParameters.GetInt("idserviceprovider"));
                    if (provider == null)
                    {
                        HandleError((int) HttpStatusCode.InternalServerError, "Unauthorized provider");
                    }

                    actionResult = new ProcessActionResult
                    {
                        Status = true, Data = new {serviceProvider = provider}
                    };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                }

                case PageAction.ViewAllCategories:
                {
                    var categories = ServiceProviderController.GetServiceProviderCategories();
                    actionResult = new ProcessActionResult
                    {
                        Status = true, Data = new {serviceProviderCategories = categories.ToArray()}
                    };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                }

                case PageAction.AddServiceProvider:
                {
                    string strErrors;
                    var status = false;
                    var kvpStatus = ServiceProviderController.AddServiceProvider(
                        ActionParameters.GetInt("IdServiceProviderCategory"),
                        ActionParameters.GetString("Name"),
                        ActionParameters.GetString("Email"),
                        ActionParameters.GetString("Phone"),
                        ActionParameters.GetString("Company"),
                        ActionParameters.GetString("ExtraInfo"),
                        ActionParameters.GetString("Website"),
                        ActionParameters.GetString("Tag"));
                    if (kvpStatus.Key > -1)
                    {
                        status = true;
                        strErrors = string.Empty;
                    }
                    else
                    {
                        strErrors = kvpStatus.Value;
                    }

                    actionResult = new ProcessActionResult
                    {
                        Status = status,
                        Message = strErrors
                    };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                }

                case PageAction.UpdateServiceProvider:
                {
                    bool status = ServiceProviderController.UpdateServiceProvider(
                        ActionParameters.GetInt("IdServiceProvider"),
                        ActionParameters.GetInt("IdServiceProviderCategory"),
                        ActionParameters.GetString("Name"),
                        ActionParameters.GetString("Email"),
                        ActionParameters.GetString("Phone"),
                        ActionParameters.GetString("Company"),
                        ActionParameters.GetString("ExtraInfo"),
                        ActionParameters.GetString("Website"),
                        ActionParameters.GetString("Tag"));

                    actionResult = new ProcessActionResult
                    {
                        Status = status,
                        Message = status ? "Success Updating Service Provider" : "Error Updating Service Provider",
                        Data = new
                        {
                            serviceProvider = status
                                ? ServiceProviderController.GetServiceProvider(
                                    ActionParameters.GetInt("IdServiceProvider"))
                                : null
                        }
                    };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                }

                case PageAction.ReviewServiceProvider:
                {
                    var status = ServiceProviderController.ReviewServiceProvider(
                        ActionParameters.GetInt("IdServiceProvider"),
                        ActionParameters.GetInt("Rating"),
                        ActionParameters.GetString("Comments"));
                    actionResult = new ProcessActionResult
                    {
                        Status = status,
                        Message = status ? string.Empty : "Error Reviewing Service Provider"
                    };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                }

                case PageAction.DeleteServiceProvider:
                {
                    var id = ActionParameters.GetInt("idserviceprovider");
                    if (id > 0)
                    {
                        var provider = ServiceProviderController.GetServiceProvider(id);
                        if (provider == null)
                        {
                            HandleError((int) HttpStatusCode.InternalServerError, "Unauthorized");
                        }
                    }

                    var status = ServiceProviderController.DeleteServiceProvider(
                        ActionParameters.GetInt("IdServiceProvider"));
                    actionResult = new ProcessActionResult
                    {
                        Status = status,
                        Message = status ? "Success Deleting Service Provider" : "Error Deleting Service Provider"
                    };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                }
            }


            if (!Response.IsClientConnected)
            {
                return;
            }

            // TODO: enable for loader testing and then remove it!
            // Thread.Sleep((int)TimeSpan.FromSeconds(3).TotalMilliseconds);
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}