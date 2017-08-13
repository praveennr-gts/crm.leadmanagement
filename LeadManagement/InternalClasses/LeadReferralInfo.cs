using System;
using System.Data;



namespace Gabriels.CRM.LeadManagement
{
    public class LeadReferralInfo
    {
        #region Fields and Properties

        public string Date { get; set; }
        public string ReferralSource { get; set; }
        public string ReceivingBroker { get; set;}
        public string OutsideBrokerContact { get; set; }
        public string Phone { get; set; }
        public string Service { get; set; }
        public string Address { get; set; }
        public string Category { get; set; }
        public decimal AgentFee { get; set; }
        public string FollowUp { get; set; }
        public decimal ReferralDueOut { get; set; }
        public string Notes { get; set; }
        public string Status { get; set; }
        public string ClosingDate { get; set; }
        public double SalePrice { get; set; }
        public decimal ActionCommission { get; set; }
        public double ReferralPaidOut { get; set; }
	    public string Property { get; set; }
        public string CheckMailed { get; set; }
        public string Comments { get; set; }        
	    public string IdAgent { get; set; }
        public string AgentName { get; set; }

        #endregion
        #region Constructors
        public LeadReferralInfo() { }
        public LeadReferralInfo(DataRow Record) {
            Date = (!Record.Table.Columns.Contains("Date") || Record["Date"] is DBNull) ? "" : Convert.ToDateTime(Record["Date"]).ToShortDateString();
            ReferralSource = (!Record.Table.Columns.Contains("ReferralSource") || Record["ReferralSource"] is DBNull) ? "" : Convert.ToString(Record["ReferralSource"]);
            ReceivingBroker = (!Record.Table.Columns.Contains("ReceivingBroker") || Record["ReceivingBroker"] is DBNull) ? "" : Convert.ToString(Record["ReceivingBroker"]);
            OutsideBrokerContact = (!Record.Table.Columns.Contains("OutsideBrokerContact") || Record["OutsideBrokerContact"] is DBNull) ? "" : Convert.ToString(Record["OutsideBrokerContact"]);
            Phone = (!Record.Table.Columns.Contains("Phone") || Record["Phone"] is DBNull) ? "" : Convert.ToString(Record["Phone"]);
            Service = (!Record.Table.Columns.Contains("Service")) ? "" : Convert.ToString(Record["Service"]);
            Address = (!Record.Table.Columns.Contains("Address") || Record["Address"] is DBNull) ? "" : Convert.ToString(Record["Address"]);
            Category = (!Record.Table.Columns.Contains("Category") || Record["Category"] is DBNull) ? "" : Convert.ToString(Record["Category"]);
            AgentFee = (!Record.Table.Columns.Contains("AgentFee") || Record["AgentFee"] is DBNull) ? 0 : Convert.ToDecimal (Record["AgentFee"]);
            FollowUp = (!Record.Table.Columns.Contains("FollowUp") || Record["FollowUp"] is DBNull) ? "" : Convert.ToString(Record["FollowUp"]);
            ReferralDueOut = (!Record.Table.Columns.Contains("ReferralDueOut") || Record["ReferralDueOut"] is DBNull) ? 0 : Convert.ToDecimal(Record["ReferralDueOut"]);
            Notes = (!Record.Table.Columns.Contains("Notes") || Record["Notes"] is DBNull) ? "" : Convert.ToString(Record["Notes"]);
            Status = (!Record.Table.Columns.Contains("Status") || Record["Status"] is DBNull) ? "" : Convert.ToString(Record["Status"]);
            ClosingDate = (!Record.Table.Columns.Contains("ClosingDate") || Record["ClosingDate"] is DBNull) ? "" : Convert.ToDateTime(Record["ClosingDate"]).ToShortDateString();
            SalePrice = (!Record.Table.Columns.Contains("SalePrice") || Record["SalePrice"] is DBNull) ? 0 : Convert.ToDouble(Record["SalePrice"]);
            ActionCommission = (!Record.Table.Columns.Contains("ActionCommission") || Record["ActionCommission"] is DBNull) ? 0 : Convert.ToDecimal(Record["ActionCommission"]);
            ReferralPaidOut = (!Record.Table.Columns.Contains("ReferralPaidOut") || Record["ReferralPaidOut"] is DBNull) ? 0 : Convert.ToDouble(Record["ReferralPaidOut"]);
            Property = (!Record.Table.Columns.Contains("Property") || Record["Property"] is DBNull) ? "" : Convert.ToString(Record["Property"]);
            CheckMailed = (!Record.Table.Columns.Contains("CheckMailed") || Record["CheckMailed"] is DBNull) ? "" : Convert.ToDateTime(Record["CheckMailed"]).ToShortDateString();
            Comments = (!Record.Table.Columns.Contains("Comments") || Record["Comments"] is DBNull) ? "" : Convert.ToString(Record["Comments"]);
            IdAgent = (!Record.Table.Columns.Contains("IdAgent") || Record["IdAgent"] is DBNull) ? "" : Convert.ToString(Record["IdAgent"]);
            AgentName = (!Record.Table.Columns.Contains("AgentName") || Record["AgentName"] is DBNull) ? "" : Convert.ToString(Record["AgentName"]);
        }
        #endregion

    }
}