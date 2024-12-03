using Gabriels.CRM.BusinessLayer.Entities.Enums;
using System;

namespace Gabriels.CRM.BusinessLayer.Entities.SupportService
{
	public class Ticket
	{
		private const string FormattedDateFormat = "MM/dd/yyyy";

		/// <summary>
		/// Int16/Int32 - Internal ID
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
		public string DateCreatedFormatted
		{
			get => DateCreated.ToString(FormattedDateFormat);
			// set { MyDate = DateTime.Parse(value); }
			set => DateCreated = DateTime.ParseExact(value, FormattedDateFormat, null);
		}

		/// <summary>
		/// Date in format mm/dd/yyyy if ticket is Approved, empty if not
		/// </summary>
		public DateTime? DateApproved { get; set; }
		public string DateApprovedFormatted
		{
			get => DateApproved?.ToString(FormattedDateFormat) ?? string.Empty;
			// set { MyDate = DateTime.Parse(value); }
			set => DateApproved = DateTime.ParseExact(value, FormattedDateFormat, null);
		}

		/// <summary>
		/// Date in format mm/dd/yyyy if ticket is completed, empty if not
		/// </summary>
		public DateTime? DateCompleted { get; set; }
		public string DateCompletedFormatted
		{
			get => DateCompleted?.ToString(FormattedDateFormat) ?? string.Empty;
			// set { MyDate = DateTime.Parse(value); }
			set => DateCompleted = DateTime.ParseExact(value, FormattedDateFormat, null);
		}

		/// <summary>
		/// Cost for this ticket fix. Default: 0
		/// </summary>
		public decimal Amount { get; set; }

		/// <summary>
		/// AppUserId of GTS Support member that ticket is assigned to
		/// </summary>
		public int GTSAssignee { get; set; }



		/// <summary>
		/// This is an ID, since different clients should have access to different product types
		/// </summary>
		public int IdProductType { get; set; }

		/// <summary>
		///  0 for none,
		/// 1 for “Estimating”,
		/// 2 for “Estimated”,
		/// 3 for “Approved”,
		/// 4 for “Declined”
		/// </summary>
		public int IdCostType { get; set; }

		/// <summary>
		/// Ticket status; here can be
		/// 0 - Open,
		/// 1 - In progress,
		/// 2 - Completed,
		/// 3 - Reopened
		/// </summary>
		public int IdStatus { get; set; }

		/// <summary>
		/// Ticket type, again this is an id of ticket type, since different clients should have access to different product types
		/// </summary>
		public int IdType { get; set; }

		/// <summary>
		/// Status Id of SSL ticket progress, refer SSLTicketStatus enum
		/// </summary>
		public SSLTicketStatus IdSSLTicketStatus { get; set; }

		/// <summary>
		/// Date in format mm/dd/yyyy OR Timestamp in milliseconds
		/// Initial value: CreationDate, updated when new comment is added to ticket
		/// </summary>
		public DateTime LastCommentDate { get; set; }
		public string LastCommentDateFormatted
		{
			get => LastCommentDate.ToString(FormattedDateFormat);
			// set { MyDate = DateTime.Parse(value); }
			set => LastCommentDate = DateTime.ParseExact(value, FormattedDateFormat, null);
		}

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
