using System.ComponentModel;

namespace Gabriels.CRM.BusinessLayer.Entities.Enums
{
	public enum SSLTicketStatus
	{
        [Description("SSL Request Not Submitted")]
        NoTicketsCreated = 1,

        [Description("Client Has Submitted Purchased SSL to GTS")]
        TicketInProgress = 2,

        [Description("SSL Has Been Installed")]
        TicketCompleted = 3
    }
}