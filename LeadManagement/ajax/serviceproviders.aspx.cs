using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax
{
    public class ServiceProviders : BaseAjaxPage
    {
       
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
                    foreach (ServiceProviderReview review in reviews)
                    {
                        List<AgentInfo> myagents = UserController.GetBrokerAgents(); ;
                        AgentInfo agentInfo =
                            LeadManagementHelper.AgentLookupById(myagents, review.IdAgent);

                        review.AgentName = String.IsNullOrEmpty(agentInfo.AgentName) ? "Admin" : agentInfo.AgentName;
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
                case PageAction.UpdateServiceProvider:
                case PageAction.ReviewServiceProvider:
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

                        actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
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