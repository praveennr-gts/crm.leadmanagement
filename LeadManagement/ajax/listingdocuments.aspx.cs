using System;
using Gabriels.CRM.LeadManagement;
using System.Collections.Generic;
using LeadManagement.Utilities;
using System.Net;

// ReSharper disable once CheckNamespace
namespace LeadManagement.Includes.ajax
{
    public class ListingDocuments : BaseAjaxPage
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            var currentUser = Gabriels.CRM.LeadManagement.AuthenticationManager.CurrentUser;


            var returnValue = "";
            ProcessActionResult actionResult = new ProcessActionResult();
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

				#region UpdateListingDocument
				case PageAction.UpdateListingDocument:
                {
                    status = ListingDocumentController.UpdateListingDocument(
                        ActionParameters.GetInt("IdDocument"),
                        ActionParameters.GetString("IdDocumentTemplate"),
                        ActionParameters.GetInt("IdDocumentType"),
                        ActionParameters.GetString("DocumentName"),
                        ActionParameters.GetString("DocumentContent"),
                        ActionParameters.GetString("DocumentMetaData"));

                    actionResult = new ProcessActionResult
                    {
                        Status = status,
                        Message =
                            status ? "Success updating listing document" : "Error updating listing document"
                    };

                    returnValue = LeadManagementHelper.Serialize(actionResult);
                    break;
                }
				#endregion

                #region Delete

                case PageAction.DeleteListingDocument:
                    {
                        status = ListingDocumentController.DeleteListingDocument(ActionParameters.GetInt("IdDocument"));
                        actionResult = new ProcessActionResult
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

                    var responseData = MyMarketingMattersController.PunchoutToPortalAndGetRedirectUrl(useragent, artworkUrl, returnUrl, idDocument, supplierPartId, buyerSessionId);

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
                #region CloneApprovalTask
                case PageAction.CloneAQTask:
                    {
                        int idCloneTask = ProjectTaskController.CloneApprovalTask(ActionParameters.GetInt("IdPrintDocument"), ActionParameters.GetString("DocumentName"));
                        if (idCloneTask > 0)
                        {
                            status = true;
                        }

                        actionResult = new ProcessActionResult
                        {
                            Status = status,
                            Message =
                                status ? "New approval request is cloned in approval queue" : "Error cloning new approval request",
                            Data = new { idTask = idCloneTask }
                        };
                        returnValue = LeadManagementHelper.Serialize(actionResult);
                        break;
                    }
                #endregion
                #region AddListingDocument, AddApprovalTaskPrint, UpdateApprovalTaskPrint
                case PageAction.AddListingDocument:
                case PageAction.AddApprovalTaskPrint:
                case PageAction.UpdateApprovalTaskPrint:
	            {
		            var addApprovalTaskPrint = Action == PageAction.AddApprovalTaskPrint
		                                       || (Action == PageAction.AddListingDocument
		                                           && FeatureConfiguration.IsFeatureEnabled("enableApprovalQueue"));

		            var updateApprovalTaskPrint = Action == PageAction.UpdateApprovalTaskPrint
		                                          || (Action == PageAction.AddListingDocument
													  && FeatureConfiguration.IsFeatureEnabled("enableApprovalQueue")
		                                              && ActionParameters.Exists("idtask") && ActionParameters.GetInt("idtask") > 0);

		            if (addApprovalTaskPrint)
		            {
			            int idTask = ProjectTaskController.AddApprovalTaskPrint(ActionParameters.GetString("IdListing"),
				            ActionParameters.GetString("OrderTitle"),
				            ActionParameters.GetString("OrderDescription"),
				            ActionParameters.GetString("FileType"),
				            ActionParameters.GetInt("NumberOfPages"),
				            ActionParameters.GetString("DueDate"),
				            ActionParameters.GetString("IdDocumentTemplate"),
				            ActionParameters.GetInt("IdDocumentType"),
				            ActionParameters.GetString("DocumentName"),
				            ActionParameters.GetString("DocumentContent"),
				            ActionParameters.GetString("DocumentMetaData"),
				            ActionParameters.GetString("Address"));

			            if (idTask > 0)
			            {
				            status = true;
			            }

			            actionResult = new ProcessActionResult
			            {
				            Status = status,
				            Message =
					            status ? "New approval request is added in approval queue" : "Error adding new approval request",
				            Data = new {idTask}
			            };

		            }
		            else if (updateApprovalTaskPrint)
		            {
			            status = ProjectTaskController.UpdateApprovalTaskPrint(ActionParameters.GetInt("IdTask"),
				            ActionParameters.GetString("IdListing"),
				            ActionParameters.GetString("OrderTitle"),
				            ActionParameters.GetString("OrderDescription"),
				            ActionParameters.GetString("FileType"),
				            ActionParameters.GetInt("NumberOfPages"),
				            ActionParameters.GetString("DueDate"),
				            ActionParameters.GetString("IdDocumentTemplate"),
				            ActionParameters.GetInt("IdDocumentType"),
				            ActionParameters.GetString("DocumentName"),
				            ActionParameters.GetString("DocumentContent"),
				            ActionParameters.GetString("DocumentMetaData"),
				            ActionParameters.GetString("Address"));

			            actionResult = new ProcessActionResult
			            {
				            Status = status,
				            Message = status ? "Approval request is updated " : "Error updating approval request"
			            };
		            }
		            else if (Action == PageAction.AddListingDocument)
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

			            actionResult = new ProcessActionResult
			            {
				            Status = status,
				            Message = status ? "New listing document is added" : "Error adding new listing document",
				            Data = new {IdDocument = idlistingdocument}
			            };
		            }

		            returnValue = LeadManagementHelper.Serialize(actionResult);
		            break;
	            }
                #endregion

                #region InitiateXpressDocsPrintOrder

                case PageAction.InitiateXpressDocsPrintOrder:
                    {
                        //should we clear session here?

                        if (ActionParameters.GetInt("id") <= 0 || String.IsNullOrEmpty(ActionParameters.GetString("pdfUrl")))
                        {
                            // set error 500
                            HandleError((int)HttpStatusCode.InternalServerError, "Invalid parameters for action");
                            return;
                        }

                        Dictionary<string, object> ssoConfig = UserController.GetXpressDocsSSOConfiguration();

                        if(ssoConfig == null)
                        {
                            actionResult = new ProcessActionResult { Status = false };
                        }else
                        {
                            Session.Add("idPrintDocument", ActionParameters.GetInt("id"));
                            Session.Add("pdfUrl", ActionParameters.GetString("pdfUrl"));

                            actionResult = new ProcessActionResult { Status = true, Data = new { redirectURL = Convert.ToString(ssoConfig["XpressDocsSSOUrl"]) } };
                        }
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





