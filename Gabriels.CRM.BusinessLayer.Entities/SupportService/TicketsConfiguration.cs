using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.SupportService
{
	public class TicketsConfiguration
	{
		/// <summary>
		/// Don't know if we need this...
		/// </summary>
		public int IdAppUser { get; set; }

		/// <summary>
		/// Number of tickets per page.
		/// Default: 25
		/// </summary>
		public int PerPage { get; set; }

		/// <summary>
		/// LastComment if a comment is present, CreationDate if not
		/// </summary>
		public string SortColumn { get; set; }

		/// <summary>
		/// Sorting mode, default DESC, first shown tickets are the one that have updates or they are new
		/// </summary>
		public string SortMode { get; set; }

		/// <summary>
		/// The total number of tickets.
		/// </summary>
		public int TicketsTotal { get; set; }

		/// <summary>
		/// The total number of tickets with empty “Completed” field.
		/// </summary>
		public int TicketsOpened { get; set; }

		/// <summary>
		/// Array of key-value pair of product types.
		/// If user is a Support Team member, all types are got, if not, only default ones(appuserid = 0) + each individual items assigned to appuserid
		/// </summary>
		public Dictionary<string, string> ProductTypes { get; set; }

		/// <summary>
		/// Array of key-value pair of ticket types.
		/// If user is a Support Team member, all types are got, if not, only default ones(appuserid = 0) + each individual items assigned to appuserid
		/// </summary>
		public Dictionary<string, string> TicketTypes { get; set; }

		/// <summary>
		/// Array of key-value pair of ticket types.
		/// If user is a Support Team member, all types are got, if not, only default ones(appuserid = 0) + each individual items assigned to appuserid
		/// </summary>
		public Dictionary<string, string> StatusTypes { get; set; }

		/// <summary>
		/// Array of key-value pair of ticket types.
		/// If user is a Support Team member, all types are got, if not, only default ones(appuserid = 0) + each individual items assigned to appuserid
		/// </summary>
		public Dictionary<string, string> CostTypes { get; set; }

		public TicketsConfiguration()
		{
			ProductTypes = new Dictionary<string, string>();
			TicketTypes = new Dictionary<string, string>();
			StatusTypes = new Dictionary<string, string>();
			CostTypes = new Dictionary<string, string>();
		}
	}
}
