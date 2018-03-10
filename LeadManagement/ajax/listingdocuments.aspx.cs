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
            bool status = false; 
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


                case PageAction.UpdateListingDocument:
                    {
                        status = ListingDocumentController.UpdateListingDocument(
                            ActionParameters.GetInt("IdDocument"),
                            ActionParameters.GetString("IdDocumentTemplate"),
                            ActionParameters.GetInt("IdDocumentType"),
                            ActionParameters.GetString("DocumentName"),
                            ActionParameters.GetString("DocumentContent"),
                            ActionParameters.GetString("DocumentMetaData"));

                        actionResult =  new ProcessActionResult
                        {
                            Status = status,
                            Message =
                                status ? "Success updating listing document" : "Error updating listing document"
                        };
                        
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #region Delete, Add, Update

                case PageAction.AddListingDocument:
                    {
                        var idlistingdocument = ListingDocumentController.AddListingDocument(
                            ActionParameters.GetString("IdListing"),
                            ActionParameters.GetString("IdDocumentTemplate"),
                            ActionParameters.GetInt("IdDocumentType"),
                            ActionParameters.GetString("DocumentName"),
                            ActionParameters.GetString("DocumentContent"),
                            ActionParameters.GetString("DocumentMetaData"));

                        if (idlistingdocument > 0)
                        {
                            status = true;
                        }

                        actionResult =  new ProcessActionResult
                        {
                            Status = status,
                            Message = status ? "New listing document is added" : "Error adding new listing document",
                            Data = new { IdDocument = idlistingdocument }
                        };
                        
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                case PageAction.DeleteListingDocument:
                    {
                        status = ListingDocumentController.DeleteListingDocument(ActionParameters.GetInt("IdDocument"));
                        actionResult =  new ProcessActionResult
                        {
                            Status = status,
                            Message = status ? "Success deleting listing document" : "Error deleting listing document"
                        };
                       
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





