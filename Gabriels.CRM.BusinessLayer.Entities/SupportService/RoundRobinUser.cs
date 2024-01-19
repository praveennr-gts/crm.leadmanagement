using System;

namespace Gabriels.CRM.BusinessLayer.Entities.SupportService
{
	public class RoundRobinUser
	{
		private const string FormattedDateFormat = "MM/dd/yyyy";

		public int? OrderNo { get; set; }

		public int? IdAppUser { get; set; }

		public string Username { get; set; }

		public bool? IsAvailable { get; set; }

		public DateTime? AwayFrom { get; set; }
		public string AwayFromFormatted
		{
			get => AwayFrom?.ToString(FormattedDateFormat) ?? string.Empty;
			// set { MyDate = DateTime.Parse(value); }
			set => AwayFrom = string.IsNullOrWhiteSpace(value)
				? (DateTime?)null
				: DateTime.ParseExact(value, FormattedDateFormat, null);
		}

		public DateTime? AwayTo { get; set; }
		public string AwayToFormatted
		{
			get => AwayTo?.ToString(FormattedDateFormat) ?? string.Empty;
			// set { MyDate = DateTime.Parse(value); }
			set => AwayTo = string.IsNullOrWhiteSpace(value)
				? (DateTime?)null
				: DateTime.ParseExact(value, FormattedDateFormat, null);
		}

		public int? TicketsCount { get; set; }
	}
}
