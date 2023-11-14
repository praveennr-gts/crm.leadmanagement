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
					var searchKey = ActionParameters.GetStringOrNull("SearchKey ");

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

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}
	}
}
