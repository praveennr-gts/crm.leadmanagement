using System;
using Gabriels.CRM.LeadManagement;
using System.Collections.Generic;

// ReSharper disable once CheckNamespace
namespace LeadManagement.Includes.ajax
{
    public class ListingDocuments : BaseAjaxPage
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            var returnValue = "";
            ProcessActionResult actionResult;
            switch (Action)
            {
                #region ViewAll

                case PageAction.ViewAll:
                {
                    var idlisting = ActionParameters.GetString("idlisting");                        
                    var listingDocuments = ListingDocumentController.GetListingDocuments(idlisting);

                    actionResult = new ProcessActionResult { Status = true, Data = new { listingDocuments = listingDocuments.ToArray() } };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                }

                #endregion

                #region Delete, Add, Update
                
               case PageAction.AddListingDocument:
               case PageAction.UpdateListingDocument:
               case PageAction.DeleteListingDocument:
               case PageAction.AddApprovalTaskPrint:
               case PageAction.UpdateApprovalTaskPrint:
                    {
                        bool addApprovalTaskPrint = false;
                        bool updateApprovalTaskPrint = false;

                        addApprovalTaskPrint = (Action == PageAction.AddListingDocument &&
                            curLoginUser.UserType == UserType.Agent &&
                            curLoginUser.Configuration.GetBool("enableApprovalQueue")) || Action == PageAction.AddApprovalTaskPrint;

                        updateApprovalTaskPrint = (Action == PageAction.AddListingDocument &&
                            curLoginUser.Configuration.GetBool("enableApprovalQueue") &&
                            ActionParameters.Exists("idtask") && ActionParameters.GetInt("idtask") > 0) || Action == PageAction.UpdateApprovalTaskPrint;
                        if (addApprovalTaskPrint)
                        {
                                actionResult = curLoginUser.ProcessAction(PageAction.AddApprovalTaskPrint, ActionParameters);
                        }
                        else if (updateApprovalTaskPrint)
                        {
                                actionResult = curLoginUser.ProcessAction(PageAction.UpdateApprovalTaskPrint, ActionParameters);
                        }
                        else
                        {
                                actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
                        }
                    
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }

                #endregion

                #region LoginToMyMarketingMattersPrintPortal
                case PageAction.ConnectToMyMarketingMattersPrintPortal:
                {
                    //parameters
                    var useragent = Request.Url.Host; 
                    var idListing = ActionParameters.GetString("IdListing");
                    var idDocument = ActionParameters.GetString("IdDocument");
                    var artworkUrl = ActionParameters.GetString("artworkUrl");
                    var supplierPartId = ActionParameters.GetString("supplierPartID");
                    var returnUrl = string.Format("{0}{1}/ListingDetail/{2}?referer=mylistingmanager", (Request.IsSecureConnection ? "https://" : "http://"), Request.Url.Host, idListing);
                    var buyerSessionId = Session.SessionID; 

                    var responseData = curLoginUser.PunchoutToPortalAndGetRedirectUrl(useragent, artworkUrl, returnUrl, idDocument, supplierPartId, buyerSessionId);

                    actionResult = new ProcessActionResult { Status = string.IsNullOrEmpty(responseData.Value), Message = responseData.Value, Data = new { redirectUrl = responseData.Key } };
                    returnValue = LeadManagementHelper.Serialize(actionResult);

                    break;
                }
                #endregion

                #region GetListingDocumentTypes

                case PageAction.GetListingDocumentTypes:
                {
                    List<KeyValuePair<int, string>> listingDocumentTypes = ListingDocumentController.GetListingDocumentTypes();
                    actionResult = new ProcessActionResult { Status = true, Data = new { listingDocumentTypes } };
                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                }
                #endregion

                  
            }

            if (!Response.IsClientConnected)
	        {
		        return;
	        }

	        returnValue = returnValue.Trim();
            Response.Write(returnValue);
        }
    }
}





