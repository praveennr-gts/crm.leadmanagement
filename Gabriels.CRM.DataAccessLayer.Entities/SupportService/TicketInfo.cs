using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.SupportService
{
	public class TicketInfo
	{
		/// <summary>
		/// Id that user sees ad his ticket ID (those first two columns can be merged, i`m fine with it, is up to developer decision)
		/// </summary>
		public int IdTicket { get; set; }
		
		/// <summary>
		/// Request Title
		/// </summary>
		public string Title { get; set; }

		/// <summary>
		/// the agent's AppUserId
		/// </summary>
		public int IdAppUser { get; set; }
		
		/// <summary>
		/// First Name Last Name of agent/broker that requested ticket
		/// </summary>
		public string UserName { get; set; }

		/// <summary>
		/// Login token for impersonate authentication of that user
		/// </summary>
		public string Token { get; set; }
		

		/// <summary>
		/// Date in format mm/dd/yy
		/// </summary>
		public DateTime DateCreated { get; set; }

		/// <summary>
		/// Date in format mm/dd/yyyy if ticket is Approved, empty if not
		/// </summary>
		public DateTime? DateApproved { get; set; }

		/// <summary>
		/// Date in format mm/dd/yyyy if ticket is completed, empty if not
		/// </summary>
		public DateTime? DateCompleted { get; set; }

		/// <summary>
		/// Cost for this ticket fix. Default: 0
		/// </summary>
		public decimal Amount { get; set; }

		/// <summary>
		/// AppUserId of GTS Support member that ticket is assigned to
		/// </summary>
		public int GTSAssignee { get; set; }
		

		/// <summary>
		/// Ticket type, again this is an id of ticket type, since different clients should have access to different product types
		/// </summary>
		public int IdTicketType { get; set; }

		/// <summary>
		/// Ticket status; here can be
		/// 0 - Open,
		/// 1 - In progress,
		/// 2 - Completed,
		/// 3 - Reopened
		/// </summary>
		public int IdTicketStatusType { get; set; }

		/// <summary>
		///  0 for none,
		/// 1 for “Estimating”,
		/// 2 for “Estimated”,
		/// 3 for “Approved”,
		/// 4 for “Declined”
		/// </summary>
		public int IdTicketCostType { get; set; }

		/// <summary>
		/// This is an ID, since different clients should have access to different product types
		/// </summary>
		public int IdProductType { get; set; }

		/// <summary>
		/// Status Id of SSL ticket progress, refer SSLTicketStatus enum
		/// </summary>
		public int IdSSLTicketStatusType { get; set; }

		/// <summary>
		/// Date in format mm/dd/yyyy OR Timestamp in mili-seconds
		/// Initial value: CreationDate, updated when new comment is added to ticket
		/// </summary>
		public DateTime LastCommentDate { get; set; }

		/// <summary>
		/// Text from last comment
		/// </summary>
		public string LastComment { get; set; }

		/// <summary>
		/// Name of author that last commented
		/// </summary>
		public string LastCommentAuthor { get; set; }

		/// <summary>
		/// Url for profile image of user that last commented
		/// </summary>
		public string LastCommentAuthorLogo { get; set; }

		/// <summary>
		/// For sorting purposes.
		/// </summary>
		public int OrderNo { get; set; }
	}
}
