using System;
using System.Data;


namespace Gabriels.CRM.LeadManagement
{
	public class AppUserBase
	{
		public string FirstName { get; set; }
		public string LastName { get; set; }
		public int IdAppUser { get; set; }

		public string Email { get; set; }
		public string IdRecord { get; set; }
		public string MobilePhone { get; set; }
		public string PrimaryEmail { get; set; }
		public string PrimaryPhone { get; set; }
		public string WebsiteName { get; set; }
		public string AgentPhoto { get; set; }
		public int? IdWebsite { get; set; }
		public AppUserBase()
		{
		}
		public AppUserBase(DataRow record)
		{
			FirstName = (record.Table.Columns.Contains("FirstName")) ? Convert.ToString(record["FirstName"]).Trim() : "";
			LastName = (record.Table.Columns.Contains("LastName")) ? " " + Convert.ToString(record["LastName"]).Trim() : "";
			IdAppUser = (record.Table.Columns.Contains("IdAppUser")) ? Convert.ToInt32(record["IdAppUser"]) : -1;
			Email = (record.Table.Columns.Contains("Email")) ? Convert.ToString(record["Email"]) : "";
			IdRecord = (record.Table.Columns.Contains("IdRecord")) ? Convert.ToString(record["IdRecord"]) : "";
			PrimaryEmail = (record.Table.Columns.Contains("PrimaryEmail")) ? Convert.ToString(record["PrimaryEmail"]) : "";
			PrimaryPhone = (record.Table.Columns.Contains("PrimaryPhone")) ? Convert.ToString(record["PrimaryPhone"]) : "";
			WebsiteName = (record.Table.Columns.Contains("Website")) ? Convert.ToString(record["Website"]) : "";
			MobilePhone = (record.Table.Columns.Contains("MobilePhone")) ? Convert.ToString(record["MobilePhone"]) : "";
			AgentPhoto = (record.Table.Columns.Contains("AgentPhoto")) ? Convert.ToString(record["AgentPhoto"]) : "";
			IdWebsite = record.Table.Columns.Contains("IdWebsite") ? record.Field<int?>("IdWebsite") : null;
		}
	}

	public class AppUserInfo : AppUserBase
	{
		public string ContextName { get; set; }
		public int RecordType { get; set; }
		public string RecordTypeDisplay { get; set; }
		public bool Active { get; set; }
		public bool LeadRoutingEnabled { get; set; }
		public bool AllowLoginUserFullControl { get; set; }
		public AppUserInfo()
		{
		}
		public AppUserInfo(DataRow record)
			: base(record)
		{
			IdAppUser = record.Table.Columns.Contains("IdAppUser") ? Convert.ToInt32(record["IdAppUser"]) : 0;
			ContextName = record.Table.Columns.Contains("ContextName") ? Convert.ToString(record["ContextName"]) : string.Empty;
			RecordType = record.Table.Columns.Contains("RecordType") ? Convert.ToInt32(record["RecordType"]) : 0;
			Active = !record.Table.Columns.Contains("Active") || (Convert.ToString(record["Active"]) == "Y");
			LeadRoutingEnabled = record.Table.Columns.Contains("LeadRoutingEnabled") && Convert.ToString(record["LeadRoutingEnabled"]) == "Y";
			AllowLoginUserFullControl = false;
		}
	}


}
