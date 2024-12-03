using Gabriels.CRM.BusinessLayer.Entities.SupportService;
using Gabriels.CRM.BusinessLayer.SupportService;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using LeadManagement.ajax;
using System;
using System.Collections.Generic;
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

		private const string SearchTicket = "searchTicket";
		private const string GetLoginTokens = "getLoginTokens";

		private const string CreateTicket = "createTicket";
		private const string UpdateTicket = "updateTicket";
		private const string ConfirmService = "confirmService";

		private const string AddComment = "addComment";
		private const string DeleteComment = "deleteComment";
		private const string DeleteAttachment = "deleteAttachment";
		private const string GetSupportMembers = "getSupportMembers";

		private const string GetRoundRobinUsers = "getRoundRobinUsers";
		private const string SaveRoundRobinUsers = "saveRoundRobinUsers";

		public IApplicationUserProvider ApplicationUserProvider { get; set; }

		public ISupportServiceBL SupportServiceBL { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			var user = ApplicationUserProvider.GetApplicationUser();
			var currentIdAppUser = ActionParameters.GetIntOrNull("Overwrite-IdAppUser-TestPurposeOnly!@#$%") ??
			                       user.IdAppUser;

			switch (action)
			{
				/* Gets ticket configuration and is cached at browser level until page is reloaded. */
				case GetTicketsConfiguration:
				{
					/* Optional, if not sent, current logged in user id will be used */
					var idAppUser = ActionParameters.GetIntOrNull("IdAppUser") ?? currentIdAppUser;

					var result = await SupportServiceBL.GetTicketsConfigurationAsync(idAppUser);

					return new ProcessActionResult
					{
						Status = true,
						Data = new { TicketsConfiguration = result }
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
						IdAppUser = currentIdAppUser,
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
					var idType = ActionParameters.GetStringOrNull("IdType");

					/* Type of tickets to filter. This should be an ID, since probably for different clients we will need some custom types of tickets that are not available for everyone. */
					var ticketStatusType = ActionParameters.GetStringOrNull("TicketStatus");

					ticketStatusType = string.IsNullOrWhiteSpace(ticketStatusType)
						? null
						: string.Compare(ticketStatusType, "completed", StringComparison.InvariantCultureIgnoreCase) == 0
							? "completed"
							: "open";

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
					var idAppUser = ActionParameters.GetIntOrNull("IdAppUser") ?? currentIdAppUser;

					/* Assignee - Id of user from support team that is assigned to this ticket */
					var idAssignee = ActionParameters.GetIntOrNull("GTSAssignee");

					var resultSet = await SupportServiceBL.GetTicketsAsync(idAppUser, start, count, idType,
						sortColumn, sortMode, searchKey, ticketStatusType, idAssignee);

					var ticketsConfiguration = await SupportServiceBL.GetTicketsConfigurationAsync(idAppUser);

					return new ProcessActionResult
					{
						Status = true,
						Data = new
						{
							Tickets = resultSet.Item1,
							TotalTicketsFiltered = resultSet.Item2,
							ticketsConfiguration.TicketsOpened,
							ticketsConfiguration.TicketsTotal
						}
					};
				}

				/* Gets all ticket comments, plus all fields previously got for ticket list.
				 * If current logged in user is not Admin/Support Team Member, a check should be made do not allow getting ticket if is not created by current user. */
				case GetTicket:
				{
					var idTicket = ActionParameters.GetIntOrNull("IdTicket") ?? -1;

					var result = await SupportServiceBL.GetTicketByIdAsync(currentIdAppUser, idTicket);

					return new ProcessActionResult
					{
						Status = result != null && (result.Item1.Any() || result.Item2.Any() || result.Item3.Any()),
						Data = new
						{
							Ticket = result?.Item1,
							Users = result?.Item2,
							Comments = result?.Item3
						},
						Message = result != null && (result.Item1.Any() || result.Item2.Any() || result.Item3.Any())
							? string.Empty
							: $"Getting the ticket with the Id = {idTicket} was was unsuccessful! Please try again or contact support."
					};
				}

				/* Retrieves ticket data GROUPED by category. Client, Title, Request Id. */
				case SearchTicket:
				{
					/* Can be Client Name (only admins / support team members), Request Title or ID of a ticket. Partial match should work. */
					var searchKey = ActionParameters.GetStringOrNull("SearchKey");

					var result = await SupportServiceBL.SearchTicketAsync(currentIdAppUser, searchKey);

					return new ProcessActionResult
					{
						Status = true,
						Data = new { Tickets = result }
					};
				}

				/* This call contains sensitive data!
				 * This call is performed with success only if the current user is an admin or member of the support team, else SHOULD fail.
				 * This call retrieves ticket data GROUPED by category. Agent / Broke. */
				case GetLoginTokens:
				{
					/* Can be Client Name (only admins / support team members), Request Title or ID of a ticket. Partial match should work. */
					var searchKey = ActionParameters.GetStringOrNull("SearchKey");

					var result = await SupportServiceBL.GetLoginTokensAsync(currentIdAppUser, searchKey);

					return new ProcessActionResult
					{
						Status = true,
						Data = new { Tokens = result }
					};
				}

				/* Creates a ticket. */
				case CreateTicket:
				{
					/* ID of product type. */
					var idProduct = ActionParameters.GetInt("IdProduct");

					/* ID of ticket type. */
					var idType = ActionParameters.GetInt("IdType");

					/* Id of SSLTicketStatusType */
					var idSSLTicketStatusType = ActionParameters.GetIntOrNull("IdSSLTicketStatusType");

					/* Title of the new ticket. */
					var title = ActionParameters.GetStringOrNull("Title");

					/* This is actual text entered by user. */
					var comment = ActionParameters.GetStringOrNull("Comment");

					/* Name of file attached in comment (if any). */
					var attachName = ActionParameters.GetStringOrNull("AttachedName");

					/* Url of attached file (if any). */
					var attachUrl = ActionParameters.GetStringOrNull("AttachedUrl");

					var result = await SupportServiceBL.CreateTicketAsync(currentIdAppUser, idProduct, idType, idSSLTicketStatusType, title,
						comment, attachName, attachUrl);

					return new ProcessActionResult
					{
						Status = result != null && (result.Item1.Any() || result.Item2.Any() || result.Item3.Any()),
						Data = new
						{
							Ticket = result?.Item1,
							Users = result?.Item2,
							Comments = result?.Item3
						},
						Message = result != null && (result.Item1.Any() || result.Item2.Any() || result.Item3.Any())
							? string.Empty
							: "Creating a new ticket was unsuccessful! Please try again or contact support."
					};
				}

				/* Updates a ticket - this call is performed with success only if current user is an admin or member of support team, else SHOULD fail. */
				case UpdateTicket:
				{
					/* ID of product type. */
					var idTicket = ActionParameters.GetInt("IdTicket");

					/* ID of product type. */
					var idProduct = ActionParameters.GetInt("IdProduct");

					/* ID of ticket type. */
					var idType = ActionParameters.GetInt("IdType");

					var idCostType = ActionParameters.GetInt("IdCostType");

					/* Title of the new ticket. */
					var title = ActionParameters.GetStringOrNull("Title");

					/* Cost - Cost for fixing the current request. If cost is different than was before, requires approval, so DB should be updated accordingly */
					var amount = ActionParameters.GetDecimal("Amount");

					/* Assignee - Id of user from support team that is assigned to this ticket */
					var idAssignee = ActionParameters.GetInt("GTSAssignee");

					/* Completed - If true, DB will update dates/status field accordingly */
					var completed = ActionParameters.GetBool("Completed");

					var result = await SupportServiceBL.UpdateTicketAsync(currentIdAppUser, idTicket, idProduct, idType,
						idCostType, title, amount, idAssignee, completed);

					return new ProcessActionResult
					{
						Status = result != null && (result.Item1.Any() || result.Item2.Any() || result.Item3.Any()),
						Data = new
						{
							Ticket = result?.Item1,
							Users = result?.Item2,
							Comments = result?.Item3
						},
						Message = result != null && (result.Item1.Any() || result.Item2.Any() || result.Item3.Any())
							? string.Empty
							: "Updating the ticket was unsuccessful! Please try again or contact support."
					};
				}

				/* Updates a ticket - this call is performed with success only if current user the owner of the ticket. */
				case ConfirmService:
				{
					/* ID of product type. */
					var idTicket = ActionParameters.GetInt("IdTicket");

					/* Confirm - True for approval, False for Decline */
					var confirm = ActionParameters.GetBoolOrNull("Confirm") ?? false;

					// a success flag is enough
					var response = await SupportServiceBL.ConfirmServiceAsync(currentIdAppUser, idTicket, confirm);

					return new ProcessActionResult
					{
						Status = response,
						Message = response
							? string.Empty
							: "The service confirmation was unsuccessful! Please try again or contact support."
					};
				}

				/* Current logged in user id is stored at DB level as AppUserId. */
				case AddComment:
				{
					/* ID of product type. */
					var idTicket = ActionParameters.GetInt("IdTicket");

					/* This is actual text entered by user. */
					var comment = ActionParameters.GetStringOrNull("Comment");

					/* Name of file attached in comment (if any). */
					var attachedName = ActionParameters.GetStringOrNull("AttachedName");

					/* Url of attached file (if any). */
					var attachedUrl = ActionParameters.GetStringOrNull("AttachedUrl");

					/* ID of the comment. */
					var idComment = ActionParameters.GetIntOrNull("IdComment");

					// the new request is to respond with the comment's id
					var response = await SupportServiceBL.AddTicketCommentAsync(currentIdAppUser, idTicket, comment,
						attachedName, attachedUrl, idComment);

					return new ProcessActionResult
					{
						Status = response > 0,
						Data = new { CommentId = response },
						Message = response > 0
							? string.Empty
							: "Your comment was not added successfully! Please try again or contact support."
					};
				}

				/* Current logged in user id is stored at DB level as AppUserId. */
				case DeleteComment:
				{
					/* ID of product type. */
					var idTicket = ActionParameters.GetInt("IdTicket");

					/* ID of the comment. */
					var idComment = ActionParameters.GetInt("IdComment");

					// the new request is to respond with the comment's id
					var response = await SupportServiceBL.DeleteCommentAsync(currentIdAppUser, idTicket, idComment);

					return new ProcessActionResult
					{
						Status = response > 0,
						Data = new { CommentId = response },
						Message = response > 0
							? string.Empty
							: "Your comment was not deleted successfully! Please try again or contact support."
					};
				}

				/* Current logged in user id is stored at DB level as AppUserId. */
				case DeleteAttachment:
				{
					/* ID of product type. */
					var idTicket = ActionParameters.GetInt("IdTicket");

					/* ID of the comment. */
					var idComment = ActionParameters.GetInt("IdComment");

					/* Url of attached file (if any). */
					var attachedUrl = ActionParameters.GetString("AttachedUrl");
					
					// the new request is to respond with the comment's id
					var response = await SupportServiceBL.DeleteAttachmentAsync(currentIdAppUser, idTicket, idComment, attachedUrl);

					return new ProcessActionResult
					{
						Status = response > 0,
						Data = new { CommentId = response },
						Message = response > 0
							? string.Empty
							: "Your comment was not added successfully! Please try again or contact support."
					};
				}

				/* This call is performed with success only if current user is an admin or member of support team, else SHOULD fail. */
				case GetSupportMembers:
				{
					try
					{
						// response will contain all the support members for the current Id Website
						var response = (await SupportServiceBL.GetSupportMembersAsync(currentIdAppUser)).ToList();

						return new ProcessActionResult
						{
							Status = true, Data = new { Members = response }
						};
					}
					catch (Exception ex)
					{
						const string unsuccessful = "The retrieval of the support members  was unsuccessful!";
						ExceptionLogger.LogException(new CRMException(unsuccessful, ex));

						return new ProcessActionResult
						{
							Status = false, Message = unsuccessful + "Please try again or contact support."
						};
					}
				}

				/* This call will retrieve */
				case GetRoundRobinUsers:
				{
					try
					{
						// response will contain all the round-robin users
						var response = (await SupportServiceBL.GetRoundRobinUsersAsync()).ToList();

						return new ProcessActionResult
						{
							Status = true, Data = new { RoundRobinUsers = response },
						};
					}
					catch (Exception ex)
					{
						const string unsuccessful = "The retrieval of the round-robin users was unsuccessful!";
						ExceptionLogger.LogException(new CRMException(unsuccessful, ex));
						return new ProcessActionResult
						{
							Status = false, Message = unsuccessful + "Please try again or contact support."
						};
					}
				}

				/* This call will save */
				case SaveRoundRobinUsers:
				{
					/* round-robin users to be saved */
					var roundRobinUsers = (List<RoundRobinUser>)LeadManagementHelper.Deserialize(
						ActionParameters.GetString("RoundRobinUsers", "[]"),
						typeof(List<RoundRobinUser>)) ?? new List<RoundRobinUser>();

					var response = await SupportServiceBL.SaveRoundRobinUsersAsync(roundRobinUsers);
					return new ProcessActionResult
					{
						Status = response,
						Data = null,
						Message = response
							? string.Empty
							: "Content sections couldn't be set correctly. Please try again or contact support."
					};
				}

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}
	}
}
