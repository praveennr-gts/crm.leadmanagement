using System;
using System.Data;



namespace Gabriels.CRM.LeadManagement
{
    public class LeadReferralInfo
    {
        #region Fields and Properties
        public int IdReferral { get; set; }

        public string Date { get; set; }
        public string ReferralSource { get; set; }
        public string ReferringAgent { get; set; }
        public string ReceivingBroker { get; set;}
        public string BrokerContact { get; set; }
        public string PhoneNo { get; set; }
        public string ClientName { get; set; }
        public string ClientPhoneNo { get; set; }
        public string Service { get; set; }
        public string Address { get; set; }
        public string Category { get; set; }
        public decimal AgentFee { get; set; }
        public string FollowUp { get; set; }
        public decimal ReferralDueOut { get; set; }
        public string Notes { get; set; }
        public string Status { get; set; }
        public decimal ContractPrice { get; set; }
        public string ClosingDate { get; set; }
        public decimal SalePrice { get; set; }
        public decimal ActionCommission { get; set; }
        public decimal ReferralReceived { get; set; }
        public decimal ReferralPaidOut { get; set; }
	    public string Property { get; set; }
        public decimal PaidToCartus { get; set; }
        public decimal PaidToAgent { get; set; }
        public string CheckMailed { get; set; }
        public string ReferralType { get; set; }
        public int IdLead { get; set; }
        public string LeadName { get; set; }
        public string Comments { get; set; }        
	    public string IdAgent { get; set; }
        public string AgentName { get; set; }

        #endregion
        #region Constructors
        public LeadReferralInfo() { }
        public LeadReferralInfo(DataRow Record) {
            IdReferral = (!Record.Table.Columns.Contains("IdReferral") || Record["IdReferral"] is DBNull) ? -1 : Convert.ToInt32(Record["IdReferral"]);
            Date = (!Record.Table.Columns.Contains("Date") || Record["Date"] is DBNull) ? "" : Convert.ToDateTime(Record["Date"]).ToShortDateString();
            ReferralSource = (!Record.Table.Columns.Contains("ReferralSource") || Record["ReferralSource"] is DBNull) ? "" : Convert.ToString(Record["ReferralSource"]);
            ReferringAgent =  (!Record.Table.Columns.Contains("ReferringAgent") || Record["ReferringAgent"] is DBNull) ? "" : Convert.ToString(Record["ReferringAgent"]);
            ReceivingBroker = (!Record.Table.Columns.Contains("ReceivingBroker") || Record["ReceivingBroker"] is DBNull) ? "" : Convert.ToString(Record["ReceivingBroker"]);
            BrokerContact = (!Record.Table.Columns.Contains("BrokerContact") || Record["BrokerContact"] is DBNull) ? "" : Convert.ToString(Record["BrokerContact"]);
            PhoneNo = (!Record.Table.Columns.Contains("PhoneNo") || Record["PhoneNo"] is DBNull) ? "" : Convert.ToString(Record["PhoneNo"]);
            ClientPhoneNo = (!Record.Table.Columns.Contains("ClientPhoneNo") || Record["ClientPhoneNo"] is DBNull) ? "" : Convert.ToString(Record["ClientPhoneNo"]);
            ClientName  = (!Record.Table.Columns.Contains("ClientName") || Record["ClientName"] is DBNull) ? "" : Convert.ToString(Record["ClientName"]);

            Service = (!Record.Table.Columns.Contains("Service")) ? "" : Convert.ToString(Record["Service"]);
            Address = (!Record.Table.Columns.Contains("Address") || Record["Address"] is DBNull) ? "" : Convert.ToString(Record["Address"]);
            Category = (!Record.Table.Columns.Contains("Category") || Record["Category"] is DBNull) ? "" : Convert.ToString(Record["Category"]);
            AgentFee = (!Record.Table.Columns.Contains("AgentFee") || Record["AgentFee"] is DBNull) ? 0 : Convert.ToDecimal (Record["AgentFee"]);
            FollowUp = (!Record.Table.Columns.Contains("FollowUp") || Record["FollowUp"] is DBNull) ? "" : Convert.ToString(Record["FollowUp"]);
            ReferralDueOut = (!Record.Table.Columns.Contains("ReferralDueOut") || Record["ReferralDueOut"] is DBNull) ? 0 : Convert.ToDecimal(Record["ReferralDueOut"]);
            Notes = (!Record.Table.Columns.Contains("Notes") || Record["Notes"] is DBNull) ? "" : Convert.ToString(Record["Notes"]);
            Status = (!Record.Table.Columns.Contains("Status") || Record["Status"] is DBNull) ? "" : Convert.ToString(Record["Status"]);
            ContractPrice = (!Record.Table.Columns.Contains("ContractPrice") || Record["ContractPrice"] is DBNull) ? 0 : Convert.ToDecimal(Record["ContractPrice"]);

            ClosingDate = (!Record.Table.Columns.Contains("ClosingDate") || Record["ClosingDate"] is DBNull) ? "" : Convert.ToDateTime(Record["ClosingDate"]).ToShortDateString();
            SalePrice = (!Record.Table.Columns.Contains("SalePrice") || Record["SalePrice"] is DBNull) ? 0 : Convert.ToDecimal(Record["SalePrice"]);
            ActionCommission = (!Record.Table.Columns.Contains("ActionCommission") || Record["ActionCommission"] is DBNull) ? 0 : Convert.ToDecimal(Record["ActionCommission"]);
            ReferralReceived = (!Record.Table.Columns.Contains("ReferralReceived") || Record["ReferralReceived"] is DBNull) ? 0 : Convert.ToDecimal(Record["ReferralReceived"]);
            ReferralPaidOut = (!Record.Table.Columns.Contains("ReferralPaidOut") || Record["ReferralPaidOut"] is DBNull) ? 0 : Convert.ToDecimal(Record["ReferralPaidOut"]);
            Property = (!Record.Table.Columns.Contains("Property") || Record["Property"] is DBNull) ? "" : Convert.ToString(Record["Property"]);
            PaidToCartus = (!Record.Table.Columns.Contains("PaidToCartus") || Record["PaidToCartus"] is DBNull) ? 0 : Convert.ToDecimal(Record["PaidToCartus"]);
            PaidToAgent = (!Record.Table.Columns.Contains("PaidToAgent") || Record["PaidToAgent"] is DBNull) ? 0 : Convert.ToDecimal(Record["PaidToAgent"]);
            CheckMailed = (!Record.Table.Columns.Contains("CheckMailed") || Record["CheckMailed"] is DBNull) ? "" : Convert.ToDateTime(Record["CheckMailed"]).ToShortDateString();
            ReferralType = (!Record.Table.Columns.Contains("ReferralType") || Record["ReferralType"] is DBNull) ? "" : Convert.ToString(Record["ReferralType"]);
            IdLead = (!Record.Table.Columns.Contains("IdLead") || Record["IdLead"] is DBNull) ? -1 : Convert.ToInt32(Record["IdLead"]);
            LeadName = (!Record.Table.Columns.Contains("LeadName") || Record["LeadName"] is DBNull) ? "" : Convert.ToString(Record["LeadName"]);

            Comments = (!Record.Table.Columns.Contains("Comments") || Record["Comments"] is DBNull) ? "" : Convert.ToString(Record["Comments"]);
            IdAgent = (!Record.Table.Columns.Contains("IdAgent") || Record["IdAgent"] is DBNull) ? "" : Convert.ToString(Record["IdAgent"]);
            AgentName = (!Record.Table.Columns.Contains("AgentName") || Record["AgentName"] is DBNull) ? "" : Convert.ToString(Record["AgentName"]);
        }
        #endregion

    }
    public class LeadReferralBroker {
        #region Fields and Properties
        public int IdAccount { get; set; }
        public int IdAccountGroup { get; set; }        
        public string AccountName { get; set; }
        #endregion

        #region Constructors
        public LeadReferralBroker() { }
        public LeadReferralBroker(DataRow Record)
        {
            IdAccount = (!Record.Table.Columns.Contains("IdAccount") || Record["IdAccount"] is DBNull) ? -1 : Convert.ToInt32(Record["IdAccount"]);
            IdAccountGroup = (!Record.Table.Columns.Contains("IdAccountGroup") || Record["IdAccountGroup"] is DBNull) ? -1 : Convert.ToInt32(Record["IdAccountGroup"]);
            AccountName = (!Record.Table.Columns.Contains("AccountName") || Record["AccountName"] is DBNull) ? "" : Convert.ToString(Record["AccountName"]);
        }
        #endregion
    }
}