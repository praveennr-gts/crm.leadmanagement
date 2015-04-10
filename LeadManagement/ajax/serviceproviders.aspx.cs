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
                    List<ServiceProvider> providers = curLoginUser.GetServiceProviders(ActionParameters.GetIntOrNull("IdServiceProviderCategory"));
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
                    List<ServiceProviderReview> reviews = curLoginUser.GetServiceProviderReviews(ActionParameters.GetInt("IdServiceProvider"));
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
                            ServiceProvider provider = curLoginUser.GetServiceProvider(ActionParameters.GetInt("idserviceprovider"));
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
                        List<KeyValuePair<int, string>> categories = curLoginUser.GetServiceProviderCategories();
                        actionResult = new ProcessActionResult { Status = true, Data = new { serviceProviderCategories = categories.ToArray() } };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                #endregion
                #region AddServiceProvider,UpdateServiceProvider,ReviewServiceProvider:
                case PageAction.AddServiceProvider:
                case PageAction.UpdateServiceProvider:
                case PageAction.ReviewServiceProvider:
                    {
                        int id = ActionParameters.GetInt("idserviceprovider");
                            if(id > 0)
                            {
                                //TODO: should we do something here to prevent unauthorized view of details?
                                //get users provider by id and see if it is actually his provider?
                                ServiceProvider provider = curLoginUser.GetServiceProvider(id);
                                if(provider==null)
                                {
                                    HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized");
                                }
                            }
                        if(Action == PageAction.ReviewServiceProvider && curLoginUser.UserType == UserType.Broker)
                        {
                            HandleError((int)HttpStatusCode.InternalServerError, "Only agents can review?"); //TODO ask Brian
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