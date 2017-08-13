using System;
using System.Data;
namespace Gabriels.CRM.LeadManagement
{
    public class ReferralInfo
    {
        #region Fields and Properties


        public int  IdLead { get; set; }
        public string ReferralSource { get; set; }
        public string IdAgent { get; set; }
        public string Service { get; set; }
        public string  Address { get; set; }
        public string Category { get; set; }
        public decimal AgentFee { get; set; }
        public string FollowUp { get; set; }
        public decimal ReferralDueOut { get; set; }
        public string Comments { get; set; }
        public int Status { get; set; }
        public string ClosingDate { get; set; }
        public int SalePrice { get; set; }
        public decimal ActionCommission { get; set; }
        public int ReferralPaidOut { get; set; }
        public string Property { get; set; }
        public string CheckMailed { get; set; }
        

        #endregion

        #region Constructor
        public ReferralInfo()
        {
        }
        public ReferralInfo(DataRow Record)
        {
            
            IdLead = Convert.ToInt32(Record["IdLead"]);
            ReferralSource = Convert.ToString(Record["ReferralSource"]);
            IdAgent = Convert.ToString(Record["IdAgent"]);  
            Service = Convert.ToString(Record["Service"]);
            Address = Convert.ToString(Record["Address"]);
            Category = Convert.ToString(Record["Category"]);
            AgentFee = Convert.ToDecimal(Record["AgentFee"]);
            FollowUp = Convert.ToString(Record["FollowUp"]);
            ReferralDueOut = Convert.ToDecimal(Record["ReferralDueOut"]);
            Comments = Convert.ToString(Record["Comments"]);
            Status = Convert.ToInt32(Record["Status"]);
            ClosingDate = Convert.ToDateTime(Record["ClosingDate"]).ToShortDateString();
            SalePrice = Convert.ToInt32(Record["SalePrice"]);
            ActionCommission = Convert.ToDecimal(Record["ActionCommission"]);
            ReferralPaidOut = Convert.ToInt32(Record["ReferralPaidOut"]);
            Property = Convert.ToString(Record["Property"]);
            CheckMailed = Convert.ToDateTime(Record["CheckMailed"]).ToShortDateString();
            
        }


        #endregion
    }


}