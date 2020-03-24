using System;
using System.Collections.Generic;
using System.Data;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{
	public class ListingSearchCampaign : Campaign
	{
		#region Fields and Properties

		public int Frequency { get; set; }
		public string SerializedFilters { get; set; }
		public string DateUnsubscribed { get; set; }
		public int AlertType { get; set; }
		public int IdTemplate { get; set; }
		public string TemplateName { get; set; }

		#endregion
		#region Constructor
		public ListingSearchCampaign() : base()
		{
		}

		public ListingSearchCampaign(DataRow Record)
			: base(Record, CampaignType.ListingSearch)
		{
			
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			DateUnsubscribed = Record.Table.Columns.Contains("DateUnsubscribed")
								? timezoneBL.ConvertDateTimeToString(
									timezoneBL.ConvertToLocalDateTime(Record["DateUnsubscribed"],
										AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy")
								: String.Empty;

			Frequency = Convert.ToInt32(Record["Frequency"]);
			Active = Convert.ToInt32(Record["Active"]) == 1 ? "Y" : "N";
			SerializedFilters = Convert.ToString(Record["SerializedSearchParameters"]);
			AlertType = Convert.ToInt32(Record["AlertType"]);
			IdTemplate = Convert.ToInt32(Record["IdTemplate"]);
			TemplateName = Convert.ToString(Record["TemplateName"]);

		}

		#endregion
	}
}