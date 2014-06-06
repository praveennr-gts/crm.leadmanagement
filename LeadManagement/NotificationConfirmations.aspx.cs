using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement
{
    public partial class NotificationConfirmations : BasePage
    {
        public bool LoginStatus = false;
        public int IdLead = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!String.IsNullOrEmpty(ActionParameters.GetString("verificationcode")))
            {
                IdLead = NotificationController.AcknowledgeLeadRouting(ActionParameters.GetString("verificationcode"));
                LoginStatus = (curLoginUser != null);
            }
            else
            {
                Response.End();
            }

          
            
        }
    }
}