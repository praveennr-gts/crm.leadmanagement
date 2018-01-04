using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Utilities;



namespace Gabriels.CRM.LeadManagement
{
    public class OfficeInfo {
        public string OfficeName { get; set; }
        public int IdAccount { get; set; }
        public int IdAccountGroup { get; set; }
        public OfficeInfo(){

        }
        public OfficeInfo(DataRow Record){
            OfficeName = (Record.Table.Columns.Contains("AccountName")) ? Convert.ToString(Record["AccountName"]) : "";
            IdAccountGroup = (Record.Table.Columns.Contains("IdAccountGroup")) ? Convert.ToInt16(Record["IdAccountGroup"]) : 0;
            IdAccount = (Record.Table.Columns.Contains("IdAccount")) ? Convert.ToInt16(Record["IdAccount"]) : 0;
        }
    }
    public class AgentInfo
    {
        public string AgentName { get; set; }
        public string AgentId { get; set; }
        public string Email { get; set; }
        public string Token { get; set; }
        public int IdTeam { get; set; }
        public string TeamName { get; set; }
        public bool IsTeamLeader { get; set; }
        public string AgentDecodeSpokenLanguages { get; set; }
        public bool Active { get; set; }
        public AgentInfo()
        {
        }
        public AgentInfo(DataRow Record, bool SetToken = false)
        {
                AgentName = (Record.Table.Columns.Contains("AgentNameFirst")) ? Convert.ToString(Record["AgentNameFirst"]) : "";
                AgentName +=  (Record.Table.Columns.Contains("AgentNameLast")) ? " " + Convert.ToString(Record["AgentNameLast"]) : "";
                AgentName = AgentName.Trim();

                AgentId = (Record.Table.Columns.Contains("IdAgent")) ? Convert.ToString(Record["IdAgent"]) : "";
                TeamName =  "";
                IdTeam = (Record.Table.Columns.Contains("IdTeam")) ? Convert.ToInt16(Record["IdTeam"]) : 0;
                Email = (Record.Table.Columns.Contains("AgentEmail")) ? Convert.ToString(Record["AgentEmail"]) : "";
                Token = "";
                if (SetToken)
                {
                    Token = (Record.Table.Columns.Contains("AuthenticationToken")) ? Convert.ToString(Record["AuthenticationToken"]) : "";
                }
                IsTeamLeader = (Record.Table.Columns.Contains("IsTeamLeader")) && Convert.ToString(Record["IsTeamLeader"]) =="Y";
                AgentDecodeSpokenLanguages  = (Record.Table.Columns.Contains("AgentDecodeSpokenLanguages")) ? Convert.ToString(Record["AgentDecodeSpokenLanguages"]) : "";
                Active = (Record.Table.Columns.Contains("Active") && Convert.ToInt16(Record["Active"])==1) ? true: false;

        }
    }

    public class ListingAgent:AgentInfo
    {
        public int IdWebsite { get; set; }
        public string AgentPhoto { get; set; }
        public string AgentEmail { get; set; }

        public string AgentPhonePrimary { get; set; }
        public string AgentPhoneOffice { get; set; }
        public string AgentPhoneMobile { get; set; }

        public string AgentUrl { get; set; }
        public string AgentProfile { get; set; }
        public string AgentTitle { get; set; }
        public string AgentDestination { get; set; }
        public string AgentAddressHTML { get; set; }

        public string AddressStreet { get; set; }
        public string AddressCity { get; set; }
        public string AddressState { get; set; }
        public string AddressCountry { get; set; }
        public string AddressZip { get; set; }
        public string AgentFax { get; set; }
        public string AgentDesignation { get; set; }

        public ListingAgent()
        {
        }
        public ListingAgent(DataRow Record, bool SetToken = false)
            : base(Record, SetToken)
        {
             IdWebsite = (Record.Table.Columns.Contains("IdWebsite")) ? Convert.ToInt16(Record["IdWebsite"]) : 0;
             AgentPhoto = (Record.Table.Columns.Contains("AgentPhoto")) ? Convert.ToString(Record["AgentPhoto"]) : "";
             AgentEmail = (Record.Table.Columns.Contains("AgentEmail")) ? Convert.ToString(Record["AgentEmail"]) : "";
             AgentPhonePrimary = (Record.Table.Columns.Contains("AgentPhonePrimary")) ? Convert.ToString(Record["AgentPhonePrimary"]) : "";
             AgentPhoneOffice = (Record.Table.Columns.Contains("AgentPhoneOffice")) ? Convert.ToString(Record["AgentPhoneOffice"]) : "";
             AgentPhoneMobile = (Record.Table.Columns.Contains("AgentPhoneMobile")) ? Convert.ToString(Record["AgentPhoneMobile"]) : "";
             AgentFax = (Record.Table.Columns.Contains("AgentFax")) ? Convert.ToString(Record["AgentFax"]) : "";
             AgentUrl = (Record.Table.Columns.Contains("AgentUrl")) ? Convert.ToString(Record["AgentUrl"]) : "";
             AgentProfile = (Record.Table.Columns.Contains("AgentProfile")) ? Convert.ToString(Record["AgentProfile"]) : "";  
             AgentTitle = (Record.Table.Columns.Contains("AgentTitle")) ? Convert.ToString(Record["AgentTitle"]) : "";
             AgentDestination = (Record.Table.Columns.Contains("AgentDestination")) ? Convert.ToString(Record["AgentDestination"]) : "";
             AgentAddressHTML = (Record.Table.Columns.Contains("AgentAddressHTML")) ? Convert.ToString(Record["AgentAddressHTML"]) : "";
             AddressStreet = (Record.Table.Columns.Contains("BrokerAddress1")) ? Convert.ToString(Record["BrokerAddress1"]) : "";
             AddressCity = (Record.Table.Columns.Contains("BrokerAddressCity")) ? Convert.ToString(Record["BrokerAddressCity"]) : "";
             AddressState = (Record.Table.Columns.Contains("BrokerAddressState")) ? Convert.ToString(Record["BrokerAddressState"]) : "";
             AddressCountry = (Record.Table.Columns.Contains("BrokerAddressCountry")) ? Convert.ToString(Record["BrokerAddressCountry"]) : "";
             AddressZip = (Record.Table.Columns.Contains("BrokerAddressZip")) ? Convert.ToString(Record["BrokerAddressZip"]) : "";
             AgentDesignation = (!Record.Table.Columns.Contains("AgentDesignation")  || Record["AgentDesignation"] is DBNull) ?  "" : Convert.ToString(Record["AgentDesignation"]);
        }
        

    }

    public class CSVAgentInfo
    {
        public string AdvertiserName { get; set; }
        public string AgentAddress { get; set; }
        public string AgentAddress2 { get; set; }
        public string AgentName { get; set; }
        public string AgentEmail1 { get; set; }
        public string AgentPhone1 { get; set; }
        public string AgentPhone2 { get; set; }

    }

}
