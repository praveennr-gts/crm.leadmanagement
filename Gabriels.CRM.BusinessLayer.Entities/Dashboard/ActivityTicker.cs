using Gabriels.CRM.BusinessLayer.Entities.Base;
using System;

namespace Gabriels.CRM.BusinessLayer.Entities.Dashboard
{
	public class ActivityTicker : IBusinessEntity
	{
		public int? TotalRecentInquries { get; set; }

		public int? TotalTodayEvents { get; set; }

		public int? TotalToDoTasks { get; set; }

		public int? TotalAmountOfBuyersBudgets { get; set; }

		public int? TotalHotContacts { get; set; }

		public int? TotalMyListings { get; set; }
	}
}
