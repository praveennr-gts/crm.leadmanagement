using System;
using System.Data;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{
	public class Deal
	{
		#region Fields and Properties

		public int IdDeal { get; set; }
		public int IdLead { get; set; }
		public int IdContact { get; set; }
		public int IdAccount { get; set; }
		public int IdAccountGroup { get; set; }
		public string LeadName { get; set; }
		public BusinessLayer.Entities.Contacts.Contact LeadContactData { get; set; }
		public double ListingPrice { get; set; }
		public string DisplayAddress { get; set; }
		public string IdListing { get; set; }
		public string MLSId { get; set; }
		public double ContractPrice { get; set; }
		public string StartDate { get; set; }
		public string ClosingDate { get; set; }
		public int IdDealSide { get; set; }
		public string DealSide { get; set; }
		public string IdAgentBuy { get; set; }
		public string NameAgentBuy { get; set; }
		public string IdAgentList { get; set; }
		public string NameAgentList { get; set; }
		public double CommissionBuy { get; set; }
		public double CommissionList { get; set; }
		public string DateCreated { get; set; }
		public string PaidDate { get; set; }
		public string CreatedBy { get; set; }
		public string Channel { get; set; }
		public string PropertyThumbnail { get; set; }
		public string SeoURL { get; set; }
		public int IdDealStatus { get; set; }
		public int IdDealType { get; set; }

		#endregion

		#region constructor

		public Deal(DataRow record)
		{
			IdDeal = (record.Table.Columns.Contains("IdDeal")) ? Convert.ToInt32(record["IdDeal"]) : 0;
			IdLead = (record.Table.Columns.Contains("IdLead")) ? Convert.ToInt32(record["IdLead"]) : 0;
			IdContact = (record.Table.Columns.Contains("IdContact")) ? Convert.ToInt32(record["IdContact"]) : 0;
			LeadName = (record.Table.Columns.Contains("LeadName")) ? Convert.ToString(record["LeadName"]) : string.Empty;
			IdAccount = (record.Table.Columns.Contains("IdAccount")) ? Convert.ToInt32(record["IdAccount"]) : 0;
			IdAccountGroup = (record.Table.Columns.Contains("IdAccountGroup")) ? Convert.ToInt32(record["IdAccountGroup"]) : 0;
			ListingPrice = (record.Table.Columns.Contains("ListingPrice")) ? Convert.ToDouble(record["ListingPrice"]) : 0;
			ContractPrice = (record.Table.Columns.Contains("ContractPrice")) ? Convert.ToDouble(record["ContractPrice"]) : 0;
			DisplayAddress = (record.Table.Columns.Contains("DisplayAddress")) ? Convert.ToString(record["DisplayAddress"]) : string.Empty;
			IdListing = (record.Table.Columns.Contains("IdListing")) ? Convert.ToString(record["IdListing"]) : string.Empty;
			Channel = (record.Table.Columns.Contains("Channel")) ? Convert.ToString(record["Channel"]) : string.Empty;
			
			SeoURL = string.IsNullOrWhiteSpace(IdListing) ? string.Empty : $"/ListingDetail/{IdListing}";
			if (IdListing.Contains("manual"))
			{
				SeoURL = "#";
			}

			MLSId = (record.Table.Columns.Contains("MLSId")) ? Convert.ToString(record["MLSId"]) : string.Empty;
			PropertyThumbnail = (record.Table.Columns.Contains("PropertyThumbnail")) ? Convert.ToString(record["PropertyThumbnail"]) : string.Empty;
			
			IdDealSide = (record.Table.Columns.Contains("IdDealSide")) ? Convert.ToInt32(record["IdDealSide"]) : 0;
			switch (IdDealSide)
			{
				case 1:
					DealSide = "Buy";
					break;
				case 2:
					DealSide = "List";
					break;
				case 3:
					DealSide = "Both";
					break;
			}

			IdDealType = (record.Table.Columns.Contains("IdDealType")) ? Convert.ToInt32(record["IdDealType"]) : 0;
			IdDealStatus = (record.Table.Columns.Contains("IdDealStatus")) ? Convert.ToInt32(record["IdDealStatus"]) : 0;

			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			StartDate = record.Table.Columns.Contains("StartDate")
				? timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(record["StartDate"],
					AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm:ss tt") ?? string.Empty
				: string.Empty;
			ClosingDate = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(record["ClosingDate"],
							AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm:ss tt") ?? string.Empty;

			IdAgentBuy = (record.Table.Columns.Contains("IdAgentBuy")) ? Convert.ToString(record["IdAgentBuy"]) : string.Empty;
			IdAgentList = (record.Table.Columns.Contains("IdAgentList")) ? Convert.ToString(record["IdAgentList"]) : string.Empty;
			
			DateCreated = record.Table.Columns.Contains("DateCreated")
				? (timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(record["DateCreated"],
						AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm:ss tt") ?? string.Empty)
				: string.Empty;

			CreatedBy = (record.Table.Columns.Contains("CreatedBy")) ? Convert.ToString(record["CreatedBy"]) : string.Empty;
			CommissionBuy = (record.Table.Columns.Contains("CommissionBuy")) ? Convert.ToDouble(record["CommissionBuy"]) : 0;
			CommissionList = (record.Table.Columns.Contains("CommissionList")) ? Convert.ToDouble(record["CommissionList"]) : 0;

			//gts commission new parameter
			PaidDate = record.Table.Columns.Contains("PaidDate")
				? (timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(record["PaidDate"],
							AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy") ?? string.Empty)
				: string.Empty;
		}

		#endregion
	}
}