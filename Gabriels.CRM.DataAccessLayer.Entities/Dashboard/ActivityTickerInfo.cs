using Gabriels.CRM.DataAccessLayer.Entities.Base;
using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Dashboard
{
	public class ActivityTickerInfo : IEntity
	{
		public int? TotalRecentInquries { get; set; }

		public int? TotalTodayEvents { get; set; }

		public int? TotalToDoTasks { get; set; }

		public int? TotalAmountOfBuyersBudgets { get; set; }

		public int? TotalHotContacts { get; set; }

		public int? TotalMyListings { get; set; }

	}
}
