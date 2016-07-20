using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement
{
    public class SSO : BasePage
    {
        protected string ssoType;
        protected string ssoTypeDisplay;
        protected string url;
        protected SsoCredentials LoginSSO = new SsoCredentials();
       
        protected void Page_Load(object sender, EventArgs e)
        {
            url = (Request.IsSecureConnection ? "https://" : "http://") + Request.Url.Host + "/ajax/user.aspx";
            if (curLoginUser==null)
            {
                Response.Redirect("home");
                Response.End();
                return;
            }
            
            ssoType = Request.QueryString["type"];
            switch (ssoType)
            {
                case "toolkitcma":
                    {
                        LoginSSO = curLoginUser.GetSSOLoginCredentials(SSOProvider.ToolkitCMA);
                        ssoTypeDisplay = "Toolkit CMA";
                        break;
                    }
                case "xpressdocs":
                    {
                        LoginSSO = curLoginUser.GetSSOLoginCredentials(SSOProvider.XpressDocs);
                        ssoTypeDisplay = "Xpressdocs";
                        break;
                    }
                case "listhub":
                    {
                        ssoTypeDisplay = "ListHub";
                        break;
                        //
                    }
            }
            
            if(LoginSSO!=null)
            {
                LoginSSO.UserType = curLoginUser.UserType == UserType.Agent ? "Agent" : "Office";
            }
            
            
          
        }
    }
    public class SsoCredentials
    {
        public string Login { get; set; } //toolkitcma loging - seems the same as email address

        public string UserID { get; set; } //unique agent identifier for toolkitcma
        public string UId { get; set; } //unique agent identifier for xpressdocs

        public string UserType { get; set; } //xpressdocs "Agent", "Office" or "Company"
        public string FirstName{ get; set; }
        public string LastName{ get; set; }
        public string EmailAddress{ get; set; }
        public string OfficeName{ get; set; } //toolkitcma only 

        public string Company { get; set; } //xpressdocs only
        public string OfficeID { get; set; } //xpressdocs only
        public string OfficeAddress1{ get; set; }
        public string OfficeCity{ get; set; }
        public string OfficeState{ get; set; }
        public string OfficeZip{ get; set; }
        public string OfficeCountry { get; set; } //xpressdocs 2 letter country code?
        public string OfficePhone { get; set; }
        public string OfficeFax { get; set; }
        public string CellPhoneMobile { get; set; }

        public string AgentPhoto { get; set; }

        public SsoCredentials()
        {
        }
        public SsoCredentials(DataRow Record)
        {
            Login = (Record.Table.Columns.Contains("Login")) ? Convert.ToString(Record["Login"]) : "";
            UserID = (Record.Table.Columns.Contains("UserId")) ? Convert.ToString(Record["UserId"]) : "";
            UId = (Record.Table.Columns.Contains("AgentLinkID")) ? Convert.ToString(Record["AgentLinkID"]) : "";
            FirstName = (Record.Table.Columns.Contains("FirstName")) ? Convert.ToString(Record["FirstName"]) : "";
            LastName = (Record.Table.Columns.Contains("LastName")) ? Convert.ToString(Record["LastName"]) : "";
            EmailAddress = (Record.Table.Columns.Contains("EmailAddress")) ? Convert.ToString(Record["EmailAddress"]) : "";
            OfficeName = (Record.Table.Columns.Contains("OfficeName")) ? Convert.ToString(Record["OfficeName"]) : "";
            Company = (Record.Table.Columns.Contains("CompanyId")) ? Convert.ToString(Record["CompanyId"]) : "";
            OfficeID = (Record.Table.Columns.Contains("OfficeLinkId")) ? Convert.ToString(Record["OfficeLinkId"]) : "";
            OfficeAddress1 = (Record.Table.Columns.Contains("OfficeAddress1")) ? Convert.ToString(Record["OfficeAddress1"]) : "";

            OfficeCity = (Record.Table.Columns.Contains("OfficeCity")) ? Convert.ToString(Record["OfficeCity"]) : "";
            OfficeState = (Record.Table.Columns.Contains("OfficeState")) ? Convert.ToString(Record["OfficeState"]) : "";
            OfficeZip = (Record.Table.Columns.Contains("OfficeZip")) ? Convert.ToString(Record["OfficeZip"]) : "";
            OfficeCountry = (Record.Table.Columns.Contains("OfficeCountry")) ? Convert.ToString(Record["OfficeCountry"]) : "US";
            OfficePhone = (Record.Table.Columns.Contains("OfficePhone")) ? Convert.ToString(Record["OfficePhone"]) : "";
            if(!string.IsNullOrEmpty( OfficePhone) && OfficePhone.Contains("Office:"))
            {
                OfficePhone = OfficePhone.Split(':')[1].Trim();
            }
            OfficeFax = (Record.Table.Columns.Contains("OfficeFax")) ? Convert.ToString(Record["OfficeFax"]) : "";
            CellPhoneMobile = (Record.Table.Columns.Contains("CellPhoneMobile")) ? Convert.ToString(Record["CellPhoneMobile"]) : "";
            if (!string.IsNullOrEmpty(CellPhoneMobile) && CellPhoneMobile.Contains("Cell:"))
            {
                CellPhoneMobile = CellPhoneMobile.Split(':')[1].Trim();
            }
            AgentPhoto = (Record.Table.Columns.Contains("Agent_Photo")) ? Convert.ToString(Record["Agent_Photo"]) : "";

        }
    }
}