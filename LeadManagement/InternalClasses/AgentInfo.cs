using System;
using System.Data;

namespace Gabriels.CRM.LeadManagement
{
	public class OfficeInfo
	{
		public string OfficeName { get; set; }
		public int IdAccount { get; set; }
		public int IdAccountGroup { get; set; }

		public OfficeInfo()
		{
		}

		public OfficeInfo(DataRow record)
		{
			OfficeName = record.Table.Columns.Contains("AccountName") ? Convert.ToString(record["AccountName"]) : "";
			IdAccountGroup = record.Table.Columns.Contains("IdAccountGroup") ? Convert.ToInt32(record["IdAccountGroup"]) : 0;
			IdAccount = record.Table.Columns.Contains("IdAccount") ? Convert.ToInt32(record["IdAccount"]) : 0;
		}
	}

	public class AgentInfo
	{
		public string AgentName { get; set; }
		public string AgentId { get; set; }
		public string Email { get; set; }
		public string Token { get; set; }
		public string IdTeam { get; set; }
		public string TeamName { get; set; }
		public bool IsTeamLeader { get; set; }
		public string AgentDecodeSpokenLanguages { get; set; }
		public bool Active { get; set; }
		public int IdAppUser { get; set; }

		public AgentInfo()
		{
		}

		public AgentInfo(DataRow record, bool setToken = false)
		{
			AgentName = record.Table.Columns.Contains("AgentNameFirst") ? Convert.ToString(record["AgentNameFirst"]) : "";
			AgentName += record.Table.Columns.Contains("AgentNameLast") ? " " + Convert.ToString(record["AgentNameLast"]) : "";
			AgentName = AgentName.Trim();
			AgentId = record.Table.Columns.Contains("IdAgent") ? Convert.ToString(record["IdAgent"]) : "";
			TeamName = "";
			IdTeam = record.Table.Columns.Contains("IdTeam") ? Convert.ToString(record["IdTeam"]) : "0";
			Email = record.Table.Columns.Contains("AgentEmail") ? Convert.ToString(record["AgentEmail"]) : "";
			Token = "";
			if (setToken)
			{
				Token = record.Table.Columns.Contains("AuthenticationToken") ? Convert.ToString(record["AuthenticationToken"]) : "";
			}
			IsTeamLeader = record.Table.Columns.Contains("IsTeamLeader") && Convert.ToString(record["IsTeamLeader"]) == "Y";
			AgentDecodeSpokenLanguages = record.Table.Columns.Contains("AgentDecodeSpokenLanguages") ? Convert.ToString(record["AgentDecodeSpokenLanguages"]) : "";
			Active = record.Table.Columns.Contains("Active") && Convert.ToInt16(record["Active"]) == 1;
			IdAppUser = record.Table.Columns.Contains("IdAppUser") ? Convert.ToInt32(record["IdAppUser"]) : 0;
		}
	}

	public class ListingAgent : AgentInfo
	{
		public int IdWebsite { get; set; }
		public string AgentPhoto { get; set; }
		public string AgentEmail { get; set; }

		public string AgentPhonePrimary { get; set; }
		public string AgentPhoneOffice { get; set; }
		public string AgentPhoneMobile { get; set; }
		public string AgentUrl { get; set; }
		public string AgentOfficeAccountWebsiteUrl { get; set; }
		public string AgentProfile { get; set; }
		public string AgentTitle { get; set; }
		public string AgentDestination { get; set; }
		public string AgentAddressHTML { get; set; }
		public string AgentAddress { get; set; }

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

		public ListingAgent(DataRow record, bool setToken = false) : base(record, setToken)
		{
			IdWebsite = record.Table.Columns.Contains("IdWebsite") ? Convert.ToInt16(record["IdWebsite"]) : 0;
			AgentPhoto = record.Table.Columns.Contains("AgentPhoto") ? Convert.ToString(record["AgentPhoto"]) : "";
			AgentEmail = record.Table.Columns.Contains("AgentEmail") ? Convert.ToString(record["AgentEmail"]) : "";
			AgentPhonePrimary = record.Table.Columns.Contains("AgentPhonePrimary") ? Convert.ToString(record["AgentPhonePrimary"]) : "";
			AgentPhoneOffice = record.Table.Columns.Contains("AgentPhoneOffice") ? Convert.ToString(record["AgentPhoneOffice"]) : "";
			AgentPhoneMobile = record.Table.Columns.Contains("AgentPhoneMobile") ? Convert.ToString(record["AgentPhoneMobile"]) : "";
			AgentFax = record.Table.Columns.Contains("AgentFax") ? Convert.ToString(record["AgentFax"]) : "";
			AgentUrl = record.Table.Columns.Contains("AgentUrl") ? Convert.ToString(record["AgentUrl"]) : "";
			AgentOfficeAccountWebsiteUrl = record.Table.Columns.Contains("AgentOfficeAccountWebsiteUrl") ? Convert.ToString(record["AgentOfficeAccountWebsiteUrl"]) : "";
			AgentProfile = record.Table.Columns.Contains("AgentProfile") ? Convert.ToString(record["AgentProfile"]) : "";
			AgentTitle = record.Table.Columns.Contains("AgentTitle") ? Convert.ToString(record["AgentTitle"]) : "";
			AgentDestination = record.Table.Columns.Contains("AgentDestination") ? Convert.ToString(record["AgentDestination"]) : "";
			AgentAddressHTML = record.Table.Columns.Contains("AgentAddressHTML") ? Convert.ToString(record["AgentAddressHTML"]) : "";
			AgentAddress = record.Table.Columns.Contains("AgentAddress") ? Convert.ToString(record["AgentAddress"]) : "";
			AddressStreet = record.Table.Columns.Contains("BrokerAddress1") ? Convert.ToString(record["BrokerAddress1"]) : "";
			AddressCity = record.Table.Columns.Contains("BrokerAddressCity") ? Convert.ToString(record["BrokerAddressCity"]) : "";
			AddressState = record.Table.Columns.Contains("BrokerAddressState") ? Convert.ToString(record["BrokerAddressState"]) : "";
			AddressCountry = record.Table.Columns.Contains("BrokerAddressCountry") ? Convert.ToString(record["BrokerAddressCountry"]) : "";
			AddressZip = record.Table.Columns.Contains("BrokerAddressZip") ? Convert.ToString(record["BrokerAddressZip"]) : "";
			AgentDesignation = !record.Table.Columns.Contains("AgentDesignation") || record["AgentDesignation"] is DBNull ? "" : Convert.ToString(record["AgentDesignation"]);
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
