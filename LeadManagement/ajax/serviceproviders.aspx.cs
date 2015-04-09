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
                #region ViewAll, ToCSV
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
                #region AddContact,MoveContactGroup,UpdateContact,DeleteContact,DeleteContactGroup,AddContactGroup,ConvertContactToLead
                case PageAction.AddContact:
                    case PageAction.MoveContactGroup:
                    case PageAction.UpdateContact:
                    case PageAction.DeleteContact:
                    case PageAction.DeleteContactGroup:
                    case PageAction.AddContactGroup:
                    case PageAction.ConvertContactToLead:
                        {
                            
                            if((Action == PageAction.AddContactGroup || 
                                Action == PageAction.DeleteContactGroup) &&
                                curLoginUser.UserType == UserType.Agent)
                            {
                                //agents are not allowed to modify groups
                                HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized action - cannot delete or edit group");
                            }

                            if(ActionParameters.GetInt("idcontact") > 0)
                            {
                                Contact contact = curLoginUser.GetContact(ActionParameters.GetInt("idcontact"));
                                if (contact==null)
                                {
                                    HandleError((int)HttpStatusCode.InternalServerError, "Unauthorized contact");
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