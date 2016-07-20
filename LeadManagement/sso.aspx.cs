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
        protected SsoCredentials LoginSSO = new SsoCredentials();
        protected void Page_Load(object sender, EventArgs e)
        {
            ssoType = Request.QueryString["type"];
            SSOProvider provider = (ssoType == "toolkitcma") ? SSOProvider.ToolkitCMA : SSOProvider.XpressDocs;
            LoginSSO = curLoginUser.GetSSOLoginCredentials(provider);
            if(LoginSSO!=null)
            {
                LoginSSO.UserType = curLoginUser.UserType == UserType.Agent ? "Agent" : "Office";
            }
            
            /*switch (ssoType)
            {
                case "toolkitcma"  :
                    {
                        LoginSSO = curLoginUser.GetSSOLoginCredentials(SSOProvider.ToolkitCMA );
                        LoginSSO.UserType = curLoginUser.UserType == UserType.Agent ? "Agent" : "Office";
                        break;
                    }
                case "xpressdocs":
                    {
                        curLoginUser.GetSSOLoginCredentials(SSOProvider.XpressDocs);
                        break;
                    }
                case "listhub":
                    {
                        //what do we do here?
                        Response.Redirect("/home");
                        Response.End();
                        break;
                    }
            }*/
          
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
        

        public SsoCredentials()
        {
        }
        public SsoCredentials(DataRow Record)
        {
            Login = (Record.Table.Columns.Contains("Email")) ? Convert.ToString(Record["Email"]) : "";
            UserID = (Record.Table.Columns.Contains("Agent Link ID")) ? Convert.ToString(Record["Agent Link ID"]) :"";
            UId = (Record.Table.Columns.Contains("Agent Link ID")) ? Convert.ToString(Record["Agent Link ID"]) : "";
            FirstName = (Record.Table.Columns.Contains("First Name")) ? Convert.ToString(Record["First Name"]) : "";
            LastName = (Record.Table.Columns.Contains("Last Name")) ? Convert.ToString(Record["Last Name"]) : "";
            EmailAddress = (Record.Table.Columns.Contains("Email")) ? Convert.ToString(Record["Email"]) : "";
            OfficeName = (Record.Table.Columns.Contains("Office Name")) ? Convert.ToString(Record["Office Name"]) : "";
            Company = (Record.Table.Columns.Contains("CompanyId")) ? Convert.ToString(Record["CompanyId"]) : "";
            OfficeID = (Record.Table.Columns.Contains("Office Link Id")) ? Convert.ToString(Record["Office Link Id"]) : "";
            OfficeAddress1 = (Record.Table.Columns.Contains("Address 1")) ? Convert.ToString(Record["Address 1"]) : "";

            OfficeCity = (Record.Table.Columns.Contains("City")) ? Convert.ToString(Record["City"]) : "";
            OfficeState = (Record.Table.Columns.Contains("State")) ? Convert.ToString(Record["State"]) : "";
            OfficeZip = (Record.Table.Columns.Contains("Zip")) ? Convert.ToString(Record["Zip"]) : "";
            OfficeCountry = (Record.Table.Columns.Contains("Country")) ? Convert.ToString(Record["Coutry"]) : "US";
            OfficePhone = (Record.Table.Columns.Contains("Phone 1")) ? Convert.ToString(Record["Phone 1"]) : "";
            if(!string.IsNullOrEmpty( OfficePhone) && OfficePhone.Contains("Office:"))
            {
                OfficePhone = OfficePhone.Split(':')[1].Trim();
            }
            OfficeFax = (Record.Table.Columns.Contains("Fax")) ? Convert.ToString(Record["Fax"]) : "";
            CellPhoneMobile = (Record.Table.Columns.Contains("Phone 2")) ? Convert.ToString(Record["Phone 2"]) : "";
            if (!string.IsNullOrEmpty(CellPhoneMobile) && CellPhoneMobile.Contains("Cell:"))
            {
                CellPhoneMobile = CellPhoneMobile.Split(':')[1].Trim();
            }

        }
    }
}