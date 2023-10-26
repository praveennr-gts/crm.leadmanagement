namespace Gabriels.CRM.DataAccessLayer.Entities.SupportService
{
	public class TicketsConfigurationInfo
	{
		/// <summary>
		/// Don't know if we need this...
		/// </summary>
		public int IdAppUser { get; set; }

		/// <summary>
		/// Number of tickets per page.
		/// Default: 25
		/// </summary>
		public int PerPage { get; set; } = 25;

		/// <summary>
		/// LastComment if a comment is present, CreationDate if not
		/// </summary>
		public string SortColumn { get; set; } = "LastComment";

		/// <summary>
		/// Sorting mode, default DESC, first shown tickets are the one that have updates or they are new
		/// </summary>
		public string SortMode { get; set; } = "desc";

		/// <summary>
		/// The total number of tickets.
		/// </summary>
		public int TicketsTotal { get; set; }

		/// <summary>
		/// The total number of tickets with empty “Completed” field.
		/// </summary>
		public int TicketsOpened { get; set; }
	}
}
