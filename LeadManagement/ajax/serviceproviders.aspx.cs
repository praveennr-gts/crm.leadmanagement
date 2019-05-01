using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax
{
    public class ServiceProviders : BaseAjaxPage
    {
		public IAccountBL AccountBL { get; set; }
		protected void Page_Load(object Sender, EventArgs E)
        {
            String returnValue = "";
            bool result = false;
            ProcessActionResult actionResult;
            switch (Action)
            {
                #region ViewAll
                case PageAction.ViewAll:
                {
                    List<ServiceProvider> providers = ServiceProviderController.GetServiceProviders(ActionParameters.GetIntOrNull("IdServiceProviderCategory"));
                    string strAllTags = String.Join(",", providers.Select(O => O.Tag).ToArray());
                    string[] allTags = strAllTags.Split(',').Distinct().ToArray();
                    actionResult = new ProcessActionResult
                    {
                        Message = "",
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
                #endregion
                #region ViewAllReviews
                case PageAction.ViewAllReviews:
                {
                    List<ServiceProviderReview> reviews = ServiceProviderController.GetServiceProviderReviews(ActionParameters.GetInt("IdServiceProvider"));

					var myAgents = AccountBL.GetAgentsDetailsByIdsAync(reviews.Select(review => new StringValue { Value = review.IdAgent }));

					foreach (ServiceProviderReview review in reviews)
                    {
							Agent agent = LeadManagementHelper.AgentLookupById(myAgents.Result, review.IdAgent);

							review.AgentName = String.IsNullOrEmpty(agent.AgentName) ? "Admin" : agent.AgentName;
                    }
                    actionResult = new ProcessActionResult
                    {
                        Message = "",
                        Status = true,
                        Data = new
                        {
                            serviceProviderReviews = reviews
                        }
                    };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                }
                #endregion
                #region Detail
                case PageAction.Detail:
                        {
                            ServiceProvider provider = ServiceProviderController.GetServiceProvider(ActionParameters.GetInt("idserviceprovider"));
                            if (provider == null)
                            {
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized provider");
                            }
                            actionResult = new ProcessActionResult { Status = true, Data = new { serviceProvider = provider } };
                            returnValue = LeadManagementHelper.Serialize(actionResult);
                            break;
                        }
                #endregion
                #region ViewAllCategories
                case PageAction.ViewAllCategories:
                        List<KeyValuePair<int, string>> categories = ServiceProviderController.GetServiceProviderCategories();
                    actionResult = new ProcessActionResult { Status = true, Data = new { serviceProviderCategories = categories.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                #endregion
                #region AddServiceProvider,UpdateServiceProvider,ReviewServiceProvider:
                
                case PageAction.AddServiceProvider:
                    {
                        string strerror;
                        bool status = false;
                        var kvpStatus = ServiceProviderController.AddServiceProvider(ActionParameters.GetInt("IdServiceProviderCategory"),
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
                            strerror = "";
                        }
                        else
                        {
                            strerror = kvpStatus.Value;
                        }

                        actionResult =  new ProcessActionResult
                        {
                            Status = status,
                            Message = strerror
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
                            Data = new { serviceProvider = status ? ServiceProviderController.GetServiceProvider(ActionParameters.GetInt("IdServiceProvider")) : null }
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.ReviewServiceProvider:
                    {
                        bool status = ServiceProviderController.ReviewServiceProvider(
                            ActionParameters.GetInt("IdServiceProvider"),
                            ActionParameters.GetInt("Rating"),
                            ActionParameters.GetString("Comments"));

                        actionResult = new ProcessActionResult
                        {
                            Status = status,
                            Message = status ? "" : "Error Reviewing Service Provider"
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.DeleteServiceProvider:
                    {
                        int id = ActionParameters.GetInt("idserviceprovider");

                        if(id > 0)
                        {
                            ServiceProvider provider = ServiceProviderController.GetServiceProvider(id);
                            if(provider==null)
                            {
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized");
                            }
                        }

                   
                        bool status = ServiceProviderController.DeleteServiceProvider(ActionParameters.GetInt("IdServiceProvider"));
                        actionResult =  new ProcessActionResult
                        {
                            Status = status,
                            Message = status ? "Success Deleting Service Provider" : "Error Deleting Service Provider"
                        };                    
                    
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion

            }
            

            if (!Response.IsClientConnected) return;
            // TODO: enable for loader testing and then remove it!
            // Thread.Sleep((int)TimeSpan.FromSeconds(3).TotalMilliseconds);
            returnValue = returnValue.Trim();
            Response.Write(returnValue);
        
        }
    }
}