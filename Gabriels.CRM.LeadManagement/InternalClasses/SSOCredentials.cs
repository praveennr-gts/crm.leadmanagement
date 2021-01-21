using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.ModuleContainer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Gabriels.CRM.LeadManagement
{
	public class SsoCredentials
	{
		public string Login { get; set; } //toolkitcma loging - seems the same as email address

		public string UserID { get; set; } //unique agent identifier for toolkitcma

		public string UId { get; set; } //unique agent identifier for xpressdocs

		public string OLRAgentId { get; set; }

		public string UserType { get; set; } //xpressdocs "Agent", "Office" or "Company"

		public string FirstName { get; set; }

		public string LastName { get; set; }

		public string EmailAddress { get; set; }

		public string OfficeName { get; set; } //toolkitcma only 

		public string CompanyID { get; set; } //xpressdocs only

		public string OfficeID { get; set; } //xpressdocs only

		public string OfficeAddress1 { get; set; }

		public string OfficeCity { get; set; }

		public string OfficeState { get; set; }

		public string OfficeZip { get; set; }

		public string OfficeCountry { get; set; } //xpressdocs 2 letter country code?

		public string OfficePhone { get; set; }

		public string OfficeFax { get; set; }

		public string CellPhoneMobile { get; set; }

		public string AgentPhoto { get; set; }

		public bool IsValid { get; set; }

		private string _urlFormatOLR = "http://broker.olr.com/Login.aspx?token={0}";

		#region ListHub secret and url format

		private string _secretKeyListHub = "VdeWMVjARkFfmwar9KqJ3feLXrNrXPNNHXmi";
		private string _urlFormatListHub =
			"https://app.listhub.com/accounts/sso.action?res&source=PRUNJ&user={0}&time={1}&hash={2}";

		#endregion

		#region CloudCMA secret, code and url

		private string _secretKeyCloudCMA = "TiJCsUuRjFLS8j1t0GqKjLo3jVhcZiOQ";
		private string _codeCloudCMA = "kuper_sir";
		private string _urlFormatCloudCMA =
			"http://cloudcma.com/?mls[code]=kuper_sir&mls[sig]={0}&mls[ts]={1}&mls[user]={2}";

		#endregion

		public SsoCredentials(string userEmail)
		{
			IsValid = true;
			EmailAddress = userEmail;
		}

		public SsoCredentials()
		{
			IsValid = false;
		}

		public SsoCredentials(DataRow record, SSOProvider provider)
		{
			//we need to check validity for each provider

			IsValid = true;

			Login = record.Table.Columns.Contains("Login") ? Convert.ToString(record["Login"]) : string.Empty;
			UserID = record.Table.Columns.Contains("UserId") ? Convert.ToString(record["UserId"]) : string.Empty;
			UId = record.Table.Columns.Contains("AgentLinkID") ? Convert.ToString(record["AgentLinkID"]) : string.Empty;
			FirstName = record.Table.Columns.Contains("FirstName")
				? Convert.ToString(record["FirstName"])
				: string.Empty;
			LastName = record.Table.Columns.Contains("LastName") ? Convert.ToString(record["LastName"]) : string.Empty;
			EmailAddress = record.Table.Columns.Contains("EmailAddress")
				? Convert.ToString(record["EmailAddress"])
				: string.Empty;
			OfficeName = record.Table.Columns.Contains("OfficeName")
				? Convert.ToString(record["OfficeName"])
				: string.Empty;
			CompanyID = record.Table.Columns.Contains("CompanyId")
				? Convert.ToString(record["CompanyId"])
				: string.Empty;
			OfficeID = record.Table.Columns.Contains("OfficeLinkId")
				? Convert.ToString(record["OfficeLinkId"])
				: string.Empty;
			OfficeAddress1 = record.Table.Columns.Contains("OfficeAddress1")
				? Convert.ToString(record["OfficeAddress1"])
				: string.Empty;

			OfficeCity = record.Table.Columns.Contains("OfficeCity")
				? Convert.ToString(record["OfficeCity"])
				: string.Empty;
			OfficeState = record.Table.Columns.Contains("OfficeState")
				? Convert.ToString(record["OfficeState"])
				: string.Empty;
			OfficeZip = record.Table.Columns.Contains("OfficeZip")
				? Convert.ToString(record["OfficeZip"])
				: string.Empty;
			OfficeCountry = record.Table.Columns.Contains("OfficeCountry")
				? Convert.ToString(record["OfficeCountry"])
				: "US";
			OfficePhone = record.Table.Columns.Contains("OfficePhone")
				? Convert.ToString(record["OfficePhone"])
				: string.Empty;
			if (!string.IsNullOrEmpty(OfficePhone) && OfficePhone.Contains("Office:"))
			{
				OfficePhone = OfficePhone.Split(':')[1].Trim();
			}

			OfficeFax = record.Table.Columns.Contains("OfficeFax")
				? Convert.ToString(record["OfficeFax"])
				: string.Empty;
			CellPhoneMobile = record.Table.Columns.Contains("CellPhoneMobile")
				? Convert.ToString(record["CellPhoneMobile"])
				: string.Empty;

			OLRAgentId = record.Table.Columns.Contains("OLRAgentId") ? Convert.ToString(record["OLRAgentId"]) : null;
			if (!string.IsNullOrEmpty(CellPhoneMobile) && CellPhoneMobile.Contains("Cell:"))
			{
				CellPhoneMobile = CellPhoneMobile.Split(':')[1].Trim();
			}

			AgentPhoto = record.Table.Columns.Contains("Agent_Photo")
				? Convert.ToString(record["Agent_Photo"])
				: string.Empty;
			UserType = record.Table.Columns.Contains("UserType") ? Convert.ToString(record["UserType"]) : string.Empty;

			var loginData = new List<string>();

			switch (provider)
			{
				case SSOProvider.XpressDocs:
				{
					loginData.AddRange(new List<string>
					{
						CompanyID,
						OfficeID,
						UId,
						//FirstName,
						LastName,
						EmailAddress,
						//CellPhoneMobile,
						//OfficePhone,
						OfficeName,
						OfficeAddress1,
						OfficeCity,
						OfficeState,
						OfficeZip,
						OfficeCountry
					});
					break;
				}
				case SSOProvider.ToolkitCMA:
				{

					loginData.AddRange(new List<string> {CompanyID, Login, UserID, FirstName, LastName, EmailAddress});
					break;
				}
				case SSOProvider.ListHub:
				{
					loginData.AddRange(new List<string> {UserID});
					break;
				}
				case SSOProvider.DotLoop:
				{
					loginData.AddRange(new List<string> {UserID, EmailAddress, FirstName, LastName});
					break;
				}
				case SSOProvider.CloudCMA:
				{
					loginData.AddRange(new List<string> {EmailAddress});
					break;
				}
				case SSOProvider.OLR:
				{
					//if null the credentials are invalid
					loginData.AddRange(new List<string> {OLRAgentId});
					break;
				}
			}

			if (loginData.Count == 0 || loginData.Where(string.IsNullOrEmpty).ToList().Any())
			{
				IsValid = false;
			}
		}

		public string GetListHubRedirectURL()
		{
			try
			{
				//UserID = "73372";
				var timestamp = DateTime.Now.ToString("yyyy:MM:dd:HH:mm");
				var s = $"{UserID}|{timestamp}|{_secretKeyListHub}";
				var bytes = Encoding.UTF8.GetBytes(s);

				var sha1 = SHA1.Create();
				var hashBytes = sha1.ComputeHash(bytes);
				var stringBuilder = new StringBuilder(hashBytes.Length * 2);
				foreach (var b in hashBytes)
				{
					stringBuilder.Append(b.ToString("x2"));
				}

				var hash = stringBuilder.ToString();
				return string.Format(_urlFormatListHub, UserID, timestamp, hash);
			}
			catch (Exception ex)
			{
				IsValid = false;
			}

			return null;
		}

		public string GetOLRRedirectURL()
		{
			try
			{
				var token = JsonWebToken.GenerateToken(OLRAgentId);
				return string.Format(_urlFormatOLR, token);
			}
			catch (Exception ex)
			{
				IsValid = false;
			}

			return null;
		}

		public string GetCloudCMARedirectURL()
		{
			try
			{
				var timestamp = DateTime.Now.ToUniversalTime().ToString("yyyyMMddHHmmss");
				var s = $"{_codeCloudCMA}:{EmailAddress}:{timestamp}:{_secretKeyCloudCMA}";
				var sid = Container.Resolve<IMD5Hasher>().GetHash(s);
				return string.Format(_urlFormatCloudCMA, sid, timestamp, EmailAddress);
			}
			catch (Exception ex)
			{
				IsValid = false;
			}

			return null;
		}
	}
}
