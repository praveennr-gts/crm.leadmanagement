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
        protected SsoCredentials LoginSSO = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            ssoType = Request.QueryString["type"];
            LoginSSO = curLoginUser.GetSSOLoginCredentials();
            LoginSSO.UserType = curLoginUser.UserType == UserType.Agent ? "Agent" : "Office";
            switch (ssoType)
            {
                case "toolkitcma"  :
                    {
                        
                        break;
                    }
                case "xpressdocs":
                    {
                        break;
                    }
            }
        }
    }

    public class SsoCredentials
    {
        public string Login { get; set; } //toolkitcma loging - seems the same as email address
        public int UserID { get; set; } //unique agent identifier for toolkitcma
        public string UId { get; set; } //unique agent identifier for xpressdocs
        public string UserType { get; set; } //xpressdocs "Agent", "Office" or "Company"
        public string FirstName{ get; set; }
        public string LastName{ get; set; }
        public string EmailAddress{ get; set; }
        public string OfficeName{ get; set; } //toolkitcma only 
        public int OfficeID { get; set; } //xpressdocs only
        public string OfficeAddress1{ get; set; }
        public string OfficeAddress2 { get; set; }
        public string OfficeCity{ get; set; }
        public string OfficeState{ get; set; }
        public string OfficeZip{ get; set; }
        public string OfficeCountry { get; set; } //xpressdocs 2 letter country code?
        public string OfficePhone { get; set; }
        public string OfficeFax { get; set; }
        public string CellPhoneMobile { get; set; }
        public string Office_Group { get; set; } //toolkitcma only
        public string AgentWebpage { get; set; } //xpressdocs only
        public string Agent_Photo { get; set; }
        
        public SsoCredentials()
        {
            //Login = "dana.stephenson@bhhsnj.com"; //email
            //UserID = 77182; //UserId from BHHS NJ ToolkitCMA Roster.xlsx
            //FirstName = "Dana";
            //LastName = "Stephenson";
            //EmailAddress = "dana.stephenson@bhhsnj.com";
            //OfficeName = "Basking Ridge";
            //OfficeAddress = "665 Martinsville Road, Suite 108";
            //OfficeCity = "Basking Ridge";
            //OfficeState = "NJ";
            //OfficeZip = "07920";
            //OfficePhone = "908-580-5000";
            //OfficeFax = "908-580-5022";
            //CellPhoneMobile = "908-727-0591";
            //Office_Group = "Corporate";
            //Agent_Photo = "http://RealEstateAdminImages.gabriels.net/514/514-20150715092034226-929.jpg";
            
            Login = "dana.stephenson@bhhsnj.com"; //email
            UserID = 77182; //UserId from BHHS NJ ToolkitCMA Roster.xlsx
            FirstName = "Dana";
            LastName = "Stephenson";
            EmailAddress = "dana.stephenson@bhhsnj.com";
            OfficeName = "Basking Ridge";
            OfficeAddress1 = "665 Martinsville Road, Suite 108";
            OfficeCity = "Basking Ridge";
            OfficeState = "NJ";
            OfficeZip = "07920";
            OfficePhone = "908-580-5000";
            OfficeFax = "908-580-5022";
            CellPhoneMobile = "";
            Office_Group = "";
            Agent_Photo = "http://RealEstateAdminImages.gabriels.net/514/514-20150715092034226-929.jpg";
        }
        public SsoCredentials(DataRow Record)
        {
           
        }
    }
}