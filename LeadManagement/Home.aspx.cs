using System;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement
{    
    public partial class Home : System.Web.UI.Page
    {
        public string sp_AccountList;

        protected void Page_Load(object sender, EventArgs e)
        {
            sp_AccountList = "";

            var dict = LeadManagementHelper.GetActiveAccountGroups();
            foreach (int key in dict.Keys)
                sp_AccountList += string.Format("<option value='{0}'>{1}</option>", key, dict[key]);            
        }
    }
}