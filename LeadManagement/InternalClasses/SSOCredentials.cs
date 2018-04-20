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

        public SsoCredentials(string UserEMail)
        {
            IsValid = true;
            EmailAddress = UserEMail;
        }
        public SsoCredentials()
        {
            IsValid = false;
        }

        public SsoCredentials(DataRow Record, SSOProvider Provider)
        {
            //we need to check validity for each provider

            IsValid = true;

            Login = (Record.Table.Columns.Contains("Login")) ? Convert.ToString(Record["Login"]) : "";
            UserID = (Record.Table.Columns.Contains("UserId")) ? Convert.ToString(Record["UserId"]) : "";
            UId = (Record.Table.Columns.Contains("AgentLinkID")) ? Convert.ToString(Record["AgentLinkID"]) : "";
            FirstName = (Record.Table.Columns.Contains("FirstName")) ? Convert.ToString(Record["FirstName"]) : "";
            LastName = (Record.Table.Columns.Contains("LastName")) ? Convert.ToString(Record["LastName"]) : "";
            EmailAddress = (Record.Table.Columns.Contains("EmailAddress"))
                               ? Convert.ToString(Record["EmailAddress"])
                               : "";
            OfficeName = (Record.Table.Columns.Contains("OfficeName")) ? Convert.ToString(Record["OfficeName"]) : "";
            CompanyID = (Record.Table.Columns.Contains("CompanyId")) ? Convert.ToString(Record["CompanyId"]) : "";
            OfficeID = (Record.Table.Columns.Contains("OfficeLinkId")) ? Convert.ToString(Record["OfficeLinkId"]) : "";
            OfficeAddress1 = (Record.Table.Columns.Contains("OfficeAddress1"))
                                 ? Convert.ToString(Record["OfficeAddress1"])
                                 : "";

            OfficeCity = (Record.Table.Columns.Contains("OfficeCity")) ? Convert.ToString(Record["OfficeCity"]) : "";
            OfficeState = (Record.Table.Columns.Contains("OfficeState")) ? Convert.ToString(Record["OfficeState"]) : "";
            OfficeZip = (Record.Table.Columns.Contains("OfficeZip")) ? Convert.ToString(Record["OfficeZip"]) : "";
            OfficeCountry = (Record.Table.Columns.Contains("OfficeCountry"))
                                ? Convert.ToString(Record["OfficeCountry"])
                                : "US";
            OfficePhone = (Record.Table.Columns.Contains("OfficePhone")) ? Convert.ToString(Record["OfficePhone"]) : "";
            if (!string.IsNullOrEmpty(OfficePhone) && OfficePhone.Contains("Office:"))
            {
                OfficePhone = OfficePhone.Split(':')[1].Trim();
            }
            OfficeFax = (Record.Table.Columns.Contains("OfficeFax")) ? Convert.ToString(Record["OfficeFax"]) : "";
            CellPhoneMobile = (Record.Table.Columns.Contains("CellPhoneMobile"))
                                  ? Convert.ToString(Record["CellPhoneMobile"])
                                  : "";

            OLRAgentId = (Record.Table.Columns.Contains("OLRAgentId")) ? Convert.ToString(Record["OLRAgentId"]) : null;
            if (!string.IsNullOrEmpty(CellPhoneMobile) && CellPhoneMobile.Contains("Cell:"))
            {
                CellPhoneMobile = CellPhoneMobile.Split(':')[1].Trim();
            }
            AgentPhoto = (Record.Table.Columns.Contains("Agent_Photo")) ? Convert.ToString(Record["Agent_Photo"]) : "";

			UserType = (Record.Table.Columns.Contains("UserType")) ? Convert.ToString(Record["UserType"]) : "";

            List<string> loginData = new List<string>();

            switch (Provider)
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

                        loginData.AddRange(new List<string>
                                               {CompanyID, Login, UserID, FirstName, LastName, EmailAddress});
                        break;
                    }
                case SSOProvider.ListHub:
                    {
                        loginData.AddRange(new List<string> {UserID});
                        break;
                    }
                case SSOProvider.DotLoop:
                    {
                        loginData.AddRange(new List<string> { UserID, EmailAddress, FirstName, LastName });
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
                        loginData.AddRange(new List<string> { OLRAgentId });                    
                        break;
                    }

            }

            if (loginData.Count == 0 || loginData.Where(String.IsNullOrEmpty).ToList().Any())
            {
                IsValid = false;

            }

        }

        public string GetListHubRedirectURL()
        {
            try
            {
                //UserID = "73372";
                string timestamp = DateTime.Now.ToString("yyyy:MM:dd:HH:mm");
                string s = String.Format("{0}|{1}|{2}", UserID, timestamp, _secretKeyListHub);
                byte[] bytes = Encoding.UTF8.GetBytes(s);

                var sha1 = SHA1.Create();
                byte[] hashBytes = sha1.ComputeHash(bytes);
                var sb = new StringBuilder(hashBytes.Length*2);
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                string hash = sb.ToString();
                return String.Format(_urlFormatListHub, UserID, timestamp, hash);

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
               
                    string token = JsonWebToken.GenerateToken(OLRAgentId);
                    return String.Format(_urlFormatOLR, token);
                
                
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
             
                string timestamp = DateTime.Now.ToUniversalTime().ToString("yyyyMMddHHmmss");
                string s = String.Format("{0}:{1}:{2}:{3}", _codeCloudCMA, EmailAddress, timestamp, _secretKeyCloudCMA);
                var sid = AuthenticationManager.GenerateMD5Hash(s);                
                return String.Format(_urlFormatCloudCMA,sid, timestamp, EmailAddress);
            }
            catch (Exception ex)
            {
                IsValid = false;
            }
            return null;

        }
    }
}