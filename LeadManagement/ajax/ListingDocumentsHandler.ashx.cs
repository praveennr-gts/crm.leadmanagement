using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.Saml.XpressDocs;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.LeadManagement;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using Gabriels.CRM.Common.Logging;

namespace LeadManagement.ajax
{
    /// <summary>
    /// Summary description for ListingDocumentsHandler
    /// </summary>
    public class ListingDocumentsHandler : AjaxHandler, IRequiresSessionState
    {
        private const string ViewAll = "ViewAll";
        internal const string DeleteEmailListingTemplate = "DeleteEmailListingTemplate";
        private const string UpdateListingDocument = "UpdateListingDocument";
        internal const string DeleteListingDocument = "DeleteListingDocument";
        private const string ConnectToMyMarketingMattersPrintPortal = "ConnectToMyMarketingMattersPrintPortal";
        private const string GetListingDocumentTypes = "GetListingDocumentTypes";
        private const string CloneAqTask = "CloneAqTask";
        private const string AddListingDocument = "AddListingDocument";
        private const string AddApprovalTaskPrint = "AddApprovalTaskPrint";
        private const string InitiateXpressDocsPrintOrder = "InitiateXpressDocsPrintOrder";

        public IListingsBL ListingsBL { get; set; }

        public IXpressDocsServiceProviderBL XpressDocsServiceProviderBL { get; set; }

        public IDynamicDataProviderFactory DynamicDataProviderFactory { get; set; }

        public override async Task<ProcessActionResult> GetActionResult(string action)
        {
            var status = false;
            switch (action)
            {
                case ViewAll:
                {
                    var idListing = ActionParameters.GetString("idlisting");
                    var listingDocuments = ListingDocumentController.GetListingDocuments(idListing);
                    return new ProcessActionResult
                    {
                        Status = true, Data = new {listingDocuments = listingDocuments.ToArray()}
                    };
                }

                case DeleteEmailListingTemplate:
                {
                    if (AuthorizationManager.IsUserAuthorized(PermissionKey.DeleteEmailListingTemplate))
                    {
                        var idListing = ActionParameters.GetString("idlisting");
                        var idEmailTemplate = ActionParameters.GetInt("idEmailTemplate");
                        await ListingsBL.DeleteListingEmailTemplateByIdListingAndIdEmailTemplateAsync(
                            idListing, idEmailTemplate);
                        return new ProcessActionResult
                        {
                            Status = true, Message = "Success deleting listing document"
                        };
                    }
                    else
                    {
                        return new ProcessActionResult
                        {
                            Status = false, Message = "Error deleting listing document"
                        };
                    }
                }

                case UpdateListingDocument:
                {
                    status = ListingDocumentController.UpdateListingDocument(
                        ActionParameters.GetInt("IdDocument"),
                        ActionParameters.GetString("IdDocumentTemplate"),
                        ActionParameters.GetInt("IdDocumentType"),
                        ActionParameters.GetString("DocumentName"),
                        ActionParameters.GetString("DocumentContent"),
                        ActionParameters.GetString("DocumentMetaData"));
                    return new ProcessActionResult
                    {
                        Status = status,
                        Message = status
                            ? "Success updating listing document"
                            : "Error updating listing document"
                    };
                }

                case DeleteListingDocument:
                {
                    status = ListingDocumentController.DeleteListingDocument(ActionParameters.GetInt("IdDocument"));
                    return new ProcessActionResult
                    {
                        Status = status,
                        Message = status ? "Success deleting listing document" : "Error deleting listing document"
                    };
                }

                case ConnectToMyMarketingMattersPrintPortal:
                {
                    //parameters
                    var urlHost = HttpContext.Current.Request.Url.Host;
                    var idListing = ActionParameters.GetString("IdListing");
                    var idDocument = ActionParameters.GetString("IdDocument");
                    var artworkUrl = ActionParameters.GetString("pdfUrl");
                    var supplierPartId = ActionParameters.GetString("supplierPartID");
                    var isSecureConnection = HttpContext.Current.Request.IsSecureConnection ? "https://" : "http://";
                    var returnUrl = $"{isSecureConnection}{urlHost}/ListingDetail/{idListing}?referer=mylistingmanager";
                    var buyerSessionId = HttpContext.Current.Session.SessionID;

                    var responseData = MyMarketingMattersController.PunchoutToPortalAndGetRedirectUrl(urlHost,
                        artworkUrl, returnUrl, idDocument, supplierPartId, buyerSessionId);

                    return new ProcessActionResult
                    {
                        Status = string.IsNullOrEmpty(responseData.Value),
                        Message = responseData.Value,
                        Data = new {redirectUrl = responseData.Key}
                    };
                }

                case GetListingDocumentTypes:
                {
                    var listingDocumentTypes = ListingDocumentController.GetListingDocumentTypes();
                    return new ProcessActionResult
                    {
                        Status = true, Data = new {listingDocumentTypes}
                    };
                }

                case CloneAqTask:
                {
                    var idCloneTask = ProjectTaskController.CloneApprovalTask(
                        ActionParameters.GetInt("IdPrintDocument"),
                        ActionParameters.GetString("DocumentName"));
                    if (idCloneTask > 0)
                    {
                        status = true;
                    }

                    return new ProcessActionResult
                    {
                        Status = status,
                        Message = status
                            ? "New approval request is cloned in approval queue"
                            : "Error cloning new approval request",
                        Data = new {idTask = idCloneTask}
                    };
                }

                case AddListingDocument:
                {
                    var idListingDocument = ListingDocumentController.AddListingDocument(
                        ActionParameters.GetString("IdListing"),
                        ActionParameters.GetString("IdDocumentTemplate"),
                        ActionParameters.GetInt("IdDocumentType"),
                        ActionParameters.GetString("DocumentName"),
                        ActionParameters.GetString("DocumentContent"),
                        ActionParameters.GetString("DocumentMetaData"));

                    if (idListingDocument > 0)
                    {
                        status = true;
                    }

                    return new ProcessActionResult
                    {
                        Status = status,
                        Message = status
                            ? "New listing document is added"
                            : "Error adding new listing document",
                        Data = new {IdDocument = idListingDocument}
                    };
                }

                case AddApprovalTaskPrint:
                {
                    var idTask = ProjectTaskController.AddApprovalTaskPrint(
                        ActionParameters.GetString("IdPrintDocument"),
                        ActionParameters.GetString("OrderTitle"),
                        ActionParameters.GetString("OrderDescription"),
                        ActionParameters.GetString("FileType"),
                        ActionParameters.GetInt("NumberOfPages"),
                        ActionParameters.GetString("DueDate"),
                        ActionParameters.GetString("Address"));

                    if (idTask > 0)
                    {
                        status = true;
                    }

                    return new ProcessActionResult
                    {
                        Status = status,
                        Message = status
                            ? "New approval request is added in approval queue"
                            : "Error adding new approval request",
                        Data = new {idTask}
                    };
                }

                case InitiateXpressDocsPrintOrder:
                {
                    if (!string.IsNullOrEmpty(ActionParameters.GetString("pdfUrl")))
                    {
                        var currentUser = Gabriels.CRM.LeadManagement.AuthenticationManager.CurrentUser;
                        var serviceProvider = await XpressDocsServiceProviderBL.GetServiceProviderByIdWebsiteAsync(currentUser.Website.IdWebsite);

                        ExceptionLogger.LogInfo(new CRMException(string.Format("InitiateXpressDocsPrintOrder1: {0} {1} {2}", ActionParameters.GetString("pdfUrl"), ActionParameters.GetString("productid"), ActionParameters.GetString("templatekey"))));

                        DynamicDataProviderFactory.SessionDataProvider.PdfUrl = ActionParameters.GetString("pdfUrl");
                        DynamicDataProviderFactory.SessionDataProvider.ProductId =
                            ActionParameters.GetString("productid");
                        DynamicDataProviderFactory.SessionDataProvider.TemplateKey =
                            ActionParameters.GetString("templatekey");

						ExceptionLogger.LogInfo(new CRMException(string.Format("InitiateXpressDocsPrintOrder2: {0} {1} {2}", DynamicDataProviderFactory.SessionDataProvider.PdfUrl, DynamicDataProviderFactory.SessionDataProvider.ProductId, DynamicDataProviderFactory.SessionDataProvider.TemplateKey)));

                            return new ProcessActionResult
                        {
                            Status = true,
                            Data = new {redirectUrl = Convert.ToString(serviceProvider.SSOHttpRedirectBinding)}
                        };
                    }

                    HandleError((int) HttpStatusCode.InternalServerError, "Invalid parameters for action");
                    break;
                }

                default:
                {
                    throw new Exception($"Action implementation is missing for {action}.");
                }

            }

            if (!HttpContext.Current.Response.IsClientConnected)
            {
                return new ProcessActionResult
                {
                    Status = false,
                    Message = "Error Processing Listing Documents - Client is not connected."
                };
            }

            return new ProcessActionResult
            {
                Status = false,
                Message = "Error Processing Listing Documents."
            };
        }
    }
}