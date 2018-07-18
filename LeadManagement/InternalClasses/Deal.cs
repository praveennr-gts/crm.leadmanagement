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
           public Deal( DataRow Record, string WebsiteUrl)
           {
               IdDeal = (Record.Table.Columns.Contains("IdDeal")) ? Convert.ToInt32(Record["IdDeal"]) : 0;
               IdLead = (Record.Table.Columns.Contains("IdLead")) ? Convert.ToInt32(Record["IdLead"]) : 0;
               IdContact = (Record.Table.Columns.Contains("IdContact")) ? Convert.ToInt32(Record["IdContact"]) : 0;
               LeadName = (Record.Table.Columns.Contains("LeadName")) ? Convert.ToString(Record["LeadName"]) : "";
               IdAccount = (Record.Table.Columns.Contains("IdAccount")) ? Convert.ToInt32(Record["IdAccount"]) : 0;
               IdAccountGroup = (Record.Table.Columns.Contains("IdAccountGroup")) ? Convert.ToInt32(Record["IdAccountGroup"]) : 0;
               ListingPrice = (Record.Table.Columns.Contains("ListingPrice")) ? Convert.ToDouble(Record["ListingPrice"]) : 0;
               ContractPrice = (Record.Table.Columns.Contains("ContractPrice")) ? Convert.ToDouble(Record["ContractPrice"]) : 0;
               DisplayAddress = (Record.Table.Columns.Contains("AddressDisplay")) ? Convert.ToString(Record["AddressDisplay"]) : "";
               IdListing = (Record.Table.Columns.Contains("IdListing")) ? Convert.ToString(Record["IdListing"]) :"";
               Channel = (Record.Table.Columns.Contains("Channel")) ? Convert.ToString(Record["Channel"]) : "";
               SeoURL = (IdListing == "") ? "" : String.Format("http://{0}/id/{1}", WebsiteUrl, IdListing);
               if (IdListing.Contains("manual"))
               {
                   SeoURL = "#";
               }               
               MLSId = (Record.Table.Columns.Contains("MLSId")) ? Convert.ToString(Record["MLSId"]) : "";
               PropertyThumbnail = (Record.Table.Columns.Contains("PropertyThumbnail")) ? Convert.ToString(Record["PropertyThumbnail"]) : "";
               IdDealSide = (Record.Table.Columns.Contains("IdDealSide")) ? Convert.ToInt32(Record["IdDealSide"]) : 0;
               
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
               IdDealType = (Record.Table.Columns.Contains("IdDealType")) ? Convert.ToInt32(Record["IdDealType"]) : 0;
               IdDealStatus = (Record.Table.Columns.Contains("IdDealStatus")) ? Convert.ToInt32(Record["IdDealStatus"]) : 0;
			   var timezoneBL = Container.Resolve<ITimeZoneBL>();
			   ClosingDate = timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["ClosingDate"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm:ss tt") ?? String.Empty;

               IdAgentBuy = (Record.Table.Columns.Contains("IdAgentBuy")) ? Convert.ToString(Record["IdAgentBuy"]) : "";
               IdAgentList = (Record.Table.Columns.Contains("IdAgentList")) ? Convert.ToString(Record["IdAgentList"]) : "";
			   DateCreated = Record.Table.Columns.Contains("DateCreated") ? (timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["DateCreated"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy h:mm:ss tt") ?? string.Empty) : string.Empty;
               CreatedBy = (Record.Table.Columns.Contains("CreatedBy")) ? Convert.ToString(Record["CreatedBy"]) : "";

               CommissionBuy = (Record.Table.Columns.Contains("CommissionBuy")) ? Convert.ToDouble(Record["CommissionBuy"]) : 0;
               CommissionList = (Record.Table.Columns.Contains("CommissionList")) ? Convert.ToDouble(Record["CommissionList"]) : 0;

               //gts commission new parameter
			   PaidDate = Record.Table.Columns.Contains("PaidDate") ? (timezoneBL.ConvertDateTimeToString(timezoneBL.ConvertToLocalDateTime(Record["PaidDate"], AuthenticationManager.CurrentUser.UTCOffsetMinutes), "M/d/yyyy") ?? String.Empty): string.Empty;

        }

       #endregion
    }
}