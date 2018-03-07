using System;
using Gabriels.CRM.LeadManagement;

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
                {

                    actionResult = curLoginUser.ProcessAction(Action, ActionParameters);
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

                    var responseData =  MyMarketingMattersController.PunchoutToPortalAndGetRedirectUrl(useragent, artworkUrl, returnUrl, idDocument, supplierPartId, buyerSessionId);

                    actionResult = new ProcessActionResult { Status = string.IsNullOrEmpty(responseData.Value), Message = responseData.Value, Data = new { redirectUrl = responseData.Key } };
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





