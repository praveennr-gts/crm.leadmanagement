using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement
{
    public partial class LeadDetail : System.Web.UI.Page
    {
        public int IdLead { get; set; }

        protected void Page_Load(object Sender, EventArgs E)
        {
            if (HttpContext.Current.Request["id"]==null)
            {
                //what to do ?
                //redirect where?
            }
            IdLead = Convert.ToInt32(HttpContext.Current.Request["id"]);
           
        }
    }
}