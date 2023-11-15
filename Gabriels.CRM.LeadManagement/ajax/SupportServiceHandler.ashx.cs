using Gabriels.CRM.BusinessLayer.Entities.SupportService;
using Gabriels.CRM.BusinessLayer.SupportService;
using Gabriels.CRM.Common.Authorization;
using LeadManagement.ajax;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.SessionState;

namespace Gabriels.CRM.LeadManagement.ajax
{
	/// <summary>
	/// Summary description for MediaCarouselHandler
	/// </summary>
	public class SupportServiceHandler : AjaxHandler, IReadOnlySessionState
	{
		private const string GetTicketsConfiguration = "getTicketsConfiguration";
		private const string SetTicketsConfiguration = "setTicketsConfiguration";

		private const string GetTickets = "getTickets";
		private const string GetTicket = "getTicket";
		private const string CreateTicket = "createTicket";
		private const string UpdateTicket = "updateTicket";
		private const string SearchTicket = "searchTicket";

		private const string AddComment = "addComment";
		private const string GetSupportMembers = "getSupportMembers";
		private const string ConfirmService = "confirmService";
		private const string GetLoginTokens = "getLoginTokens";

		public IApplicationUserProvider ApplicationUserProvider { get; set; }

		public ISupportServiceBL SupportServiceBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var user = ApplicationUserProvider.GetApplicationUser();

			switch (action)
			{
				/* Gets ticket configuration and is cached at browser level until page is reloaded. */
				case GetTicketsConfiguration:
				{
					/* Optional, if not sent, current logged in user id will be used */
					var idAppUser = ActionParameters.GetIntOrNull("AppUserId") ?? user.IdAppUser;
					var ticketsConfiguration = await SupportServiceBL.GetTicketsConfigurationAsync(idAppUser);

					return new ProcessActionResult
					{
						Status = true,
						Data = new { ticketsConfiguration }
					};
				}

				/* This will allow us to save custom configuration for user. */
				case SetTicketsConfiguration:
				{
					/* Type of tickets to filter. This should be an ID, since probably for different clients we will need some custom types of tickets that are not available for everyone. */
					var perPage = ActionParameters.GetIntOrNull("PerPage") ?? 25;

					/*  If not set, by default will be by LastComment date DESC */
					var sortColumn = ActionParameters.GetStringOrNull("SortColumn") ?? "LastComment";

					/* SortMode - asc/desc */
					var sortMode = ActionParameters.GetStringOrNull("SortMode") ?? "desc";

					var ticketConfiguration = new TicketsConfiguration
					{
						IdAppUser = user.IdAppUser,
						PerPage = perPage,
						SortColumn = sortColumn,
						SortMode = sortMode
					};

					// a success flag is enough
					var response = await SupportServiceBL.SetTicketsConfigurationAsync(ticketConfiguration);

					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "Setting the ticket configuration was unsuccessful! Please try again or contact support."
					};
				}

				/* Gets all tickets for the current user. If user is admin/support team member, items marked with (***) comes as extra data. */
				case GetTickets:
				{
					/* Index to start results (for pagination). Default: 0 */
					var start = ActionParameters.GetIntOrNull("Start") ?? 0;

					/* Number of results (per page). Default: 25. If -1, all tickets that matches other filters should be retrieved */
					var count = ActionParameters.GetIntOrNull("Count") ?? 25;

					/* Type of tickets to filter. This should be an ID, since probably for different clients we will need some custom types of tickets that are not available for everyone. */
					var idType = ActionParameters.GetStringOrNull("Type");

					/*  If not set, by default will be by LastComment date DESC */
					var sortColumn = ActionParameters.GetStringOrNull("SortColumn") ?? "LastComment";

					/* SortMode - asc/desc */
					var sortMode = ActionParameters.GetStringOrNull("SortMode") ?? "desc";

					/* Can be Client Name (only admins / support team members), Request Title or ID of a ticket. Partial match should work. */
					var searchKey = ActionParameters.GetStringOrNull("SearchKey");

					/* Get tickets just for this user.
					 * Default if not admin/support team member, current logged in user.
					 * If admin/support team member is logged in and this field is empty or “0”, all tickets will be listed (considering “Start” and “Count” params) 
					 */
					var idAppUser = ActionParameters.GetIntOrNull("AppUserId") ?? user.IdAppUser;

					var tickets = (await SupportServiceBL.GetTicketsAsync(idAppUser, start, count, idType,
						sortColumn, sortMode, searchKey)).ToList();

					return new ProcessActionResult
					{
						Status = true,
						Data = new { tickets }
					};
				}

				/* Gets all ticket comments, plus all fields previously got for ticket list.
				 * If current logged in user is not Admin/Support Team Member, a check should be made do not allow getting ticket if is not created by current user. */
				case GetTicket:
				{
					var idTicket = ActionParameters.GetIntOrNull("TicketId") ?? -1;

					var result = await SupportServiceBL.GetTicketAsync(user.IdAppUser, idTicket);

					return new ProcessActionResult
					{
						Status = true,
						//Data = new
						//{
						//	tickets = result.Item1,
						//	users = result.Item2,
						//	comments = result.Item3
						//}
					};
				}

				/* Retrieves ticket data GROUPED by category. Client, Title, Request Id. */
				case SearchTicket:
				{
					/* Can be Client Name (only admins / support team members), Request Title or ID of a ticket. Partial match should work. */
					var searchKey = ActionParameters.GetStringOrNull("SearchKey");

					var tickets = await SupportServiceBL.SearchTicket(user.IdAppUser, searchKey);

					return new ProcessActionResult
					{
						Status = true,
						//Data = new { tickets }
					};
				}

				/* Creates a ticket. */
				case CreateTicket:
				{
					/* ID of product type. */
					var idProduct = ActionParameters.GetStringOrNull("Product");

					/* ID of ticket type. */
					var idType = ActionParameters.GetStringOrNull("Type");

					/* Title of the new ticket. */
					var title = ActionParameters.GetStringOrNull("Title");

					/* This is actual text entered by user. */
					var comment = ActionParameters.GetStringOrNull("Comment");

					/* Name of file attached in comment (if any). */
					var attachName = ActionParameters.GetStringOrNull("AttachName");

					/* Url of attached file (if any). */
					var attachUrl = ActionParameters.GetStringOrNull("AttachUrl");


					var ticketId = await SupportServiceBL.CreateTicket(user.IdAppUser, idProduct, idType, title,
						comment, attachName, attachUrl);

					//getticketbyId
					return new ProcessActionResult
					{
						Status = true,
						//Message = true
						//	? string.Empty
						//	: "Creating a new ticket was unsuccessful! Please try again or contact support."
					};
				}

				/* Current logged in user id is stored at DB level as AppUserId. */
				case AddComment:
				{
					/* ID of product type. */
					var idTicket = ActionParameters.GetStringOrNull("TicketId");

					/* This is actual text entered by user. */
					var comment = ActionParameters.GetStringOrNull("Comment");

					/* Name of file attached in comment (if any). */
					var attachName = ActionParameters.GetStringOrNull("AttachName");

					/* Url of attached file (if any). */
					var attachUrl = ActionParameters.GetStringOrNull("AttachUrl");

					// return success flag, idComment, inserted data
					return null;
				}

				/* Updates a ticket - this call is performed with success only if current user is an admin or member of support team, else SHOULD fail. */
				case UpdateTicket:
				{
					/* ID of product type. */
					var idTicket = ActionParameters.GetStringOrNull("TicketId");

					/* ID of product type. */
					var IdProduct = ActionParameters.GetStringOrNull("Product");

					/* ID of ticket type. */
					var idType = ActionParameters.GetStringOrNull("Type");

					/* Title of the new ticket. */
					var title = ActionParameters.GetStringOrNull("Title");

					/* Cost - Cost for fixing the current request. If cost is different than was before, requires approval, so DB should be updated accordingly */
					var cost = ActionParameters.GetDecimalOrNull("Cost");

					/* Assignee - Id of user from support team that is assigned to this ticket */
					var idAssignee = ActionParameters.GetStringOrNull("Assignee");

					/* Completed - If true, DB will update dates/status field accordingly */
					var completed = ActionParameters.GetStringOrNull("Completed");

					//getticketbyId
					return null;
				}

				/* Updates a ticket - this call is performed with success only if current user the owner of the ticket. */
				case ConfirmService:
				{
					/* ID of product type. */
					var idTicket = ActionParameters.GetStringOrNull("TicketId");

					/* Confirm - True for approval, False for Decline */
					var confirm = ActionParameters.GetBoolOrNull("Confirm") ?? false;

					// a success flag is enough
					return null;
				}

				/* This call is performed with success only if current user is an admin or member of support team, else SHOULD fail. */
				case GetSupportMembers:
				{
					//no params

					return null;
				}

				/* This call contains sensitive data!
				 * This call is performed with success only if the current user is an admin or member of the support team, else SHOULD fail.
				 * This call retrieves ticket data GROUPED by category. Agent / Broke. */
				case GetLoginTokens:
				{
					/* Text to search. */
					var searchKey = ActionParameters.GetStringOrNull("SearchKey");

					return null;
				}

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}
	}
}
