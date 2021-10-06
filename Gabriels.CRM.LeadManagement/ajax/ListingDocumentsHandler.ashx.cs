using Gabriels.CRM.BusinessLayer.ListingDocuments;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BusinessLayer.MyMarketingMatters;
using Gabriels.CRM.BusinessLayer.Saml.XpressDocs;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.ContextDataProvider;
using LeadManagement.ajax;
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;

namespace Gabriels.CRM.LeadManagement.ajax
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
		private const string DeleteMkAutomationListingDocuments = "DeleteMkAutomationListingDocuments";

		public IListingsBL ListingsBL { get; set; }
		public IListingDocumentsBL ListingDocumentsBL { get; set; }

		public IXpressDocsServiceProviderBL XpressDocsServiceProviderBL { get; set; }

		public IDynamicDataProviderFactory DynamicDataProviderFactory { get; set; }

		public IMarketingMattersBL MyMarketingMattersBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var status = false;
			switch (action)
			{
				case ViewAll:
				{
					var idListing = ActionParameters.GetString("idlisting");
					var idDocumentType = ActionParameters.GetInt("idDocumentType");
					var recordsFrom = ActionParameters.GetInt("from");
					var recordsTo = ActionParameters.GetIntOrNull("to");
					var orderBy = ActionParameters.GetString("orderBy");
					var orderAscending = ActionParameters.GetBoolOrNull("orderAscending") ?? false;
					var searchTerm = ActionParameters.GetString("searchTerm");
					var returnListingMarketingTemplates = ActionParameters.GetBoolOrNull("isListingMarketing") ?? false;
					var listingDocuments = await ListingDocumentsBL.GetListingDocumentsAsync(idListing, idDocumentType, recordsFrom, recordsTo, orderBy, orderAscending, searchTerm, returnListingMarketingTemplates);

					return new ProcessActionResult
					{
						Status = true,
						Data = new {
							listingDocuments = listingDocuments.ToArray(),
							totalResults = listingDocuments.Any() ? listingDocuments.First().TotalResults : 0
						}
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
							Status = true,
							Message = "Success deleting listing document"
						};
					}
					else
					{
						return new ProcessActionResult
						{
							Status = false,
							Message = "Error deleting listing document"
						};
					}
				}

				case UpdateListingDocument:
				{
					status = await ListingDocumentsBL.UpdateListingDocumentAsync(
						ActionParameters.GetInt("IdDocument"),
						ActionParameters.GetString("IdDocumentTemplate"),
						ActionParameters.GetInt("IdDocumentType"),
						ActionParameters.GetString("DocumentName"),
						ActionParameters.GetString("DocumentContent"),
						ActionParameters.GetString("DocumentMetaData"),
						ActionParameters.GetString("SocialMediaShareImageUrl"));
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
					status = await ListingDocumentsBL.DeleteListingDocumentAsync(ActionParameters.GetInt("IdDocument"));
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
					var isSecureConnection = AuthenticationManager.GetHttpExtension(HttpContext.Current.Request
						.IsSecureConnection);
					var returnUrl = $"{isSecureConnection}{urlHost}/ListingDetail/{idListing}?referer=mylistingmanager";
					var buyerSessionId = HttpContext.Current.Session.SessionID;

					var currentUser = AuthenticationManager.CurrentUser;

					var myMarketingMatters = await MyMarketingMattersBL.GetMyMarketingMattersAsync(
						currentUser.CurrentContext.IdAccountGroup, currentUser.CurrentContext.IdAccount);

					var responseData = MyMarketingMattersBL.PunchoutToPortalAndGetRedirectUrl(urlHost,
						artworkUrl, returnUrl, idDocument, supplierPartId, buyerSessionId, currentUser,
						myMarketingMatters);

					return new ProcessActionResult
					{
						Status = string.IsNullOrEmpty(responseData.Item1),
						Message = responseData.Item2,
						Data = new {redirectUrl = responseData.Item1}
					};
				}

				case GetListingDocumentTypes:
				{
					var listingDocumentTypes = await ListingDocumentsBL.GetListingDocumentTypesAsync();
					return new ProcessActionResult
					{
						Status = true,
						Data = new {listingDocumentTypes}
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
					var idListingDocument = await ListingDocumentsBL.AddListingDocumentAsync(
						ActionParameters.GetString("IdListing"),
						ActionParameters.GetString("IdDocumentTemplate"),
						ActionParameters.GetInt("IdDocumentType"),
						ActionParameters.GetString("DocumentName"),
						ActionParameters.GetString("DocumentContent"),
						ActionParameters.GetString("DocumentMetaData"),
						ActionParameters.GetString("SocialMediaShareImageUrl"));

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
						var currentUser = AuthenticationManager.CurrentUser;
						var serviceProvider = await XpressDocsServiceProviderBL.GetServiceProviderByIdWebsiteAsync(
							currentUser.Website.IdWebsite);

						DynamicDataProviderFactory.CookieDataProvider.PdfUrl = ActionParameters.GetString("pdfUrl");
						DynamicDataProviderFactory.CookieDataProvider.ProductId = ActionParameters
							.GetString("productid");

						return new ProcessActionResult
						{
							Status = true,
							Data = new {redirectUrl = Convert.ToString(serviceProvider.SSOHttpRedirectBinding)}
						};
					}

					HandleError((int) HttpStatusCode.InternalServerError, "Invalid parameters for action");
					break;
				}

				case DeleteMkAutomationListingDocuments:
				{
					if (ActionParameters.Exists("IdMkAutomationPackage") &&
					    ActionParameters.GetInt("IdMkAutomationPackage") > 0)
					{
						status = await ListingDocumentsBL.DeleteMkAutomationListingDocumentsAsync(
							ActionParameters.GetInt("IdMkAutomationPackage"));

						return new ProcessActionResult
						{
							Status = status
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
