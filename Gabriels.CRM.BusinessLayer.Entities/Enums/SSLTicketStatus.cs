using System.ComponentModel;

namespace Gabriels.CRM.BusinessLayer.Entities.Enums
{
	public enum SSLTicketStatus
	{
        [Description("No Tickets Created")]
        NoTicketsCreated = 0,

        [Description("Ticket In Progress")]
        TicketInProgress = 2,

        [Description("Ticket Completed")]
        TicketCompleted = 1
    }
}