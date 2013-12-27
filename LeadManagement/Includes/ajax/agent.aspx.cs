using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax
{
    public partial class agent : BaseAjaxPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string returnvalue = new JavaScriptSerializer().Serialize(curLoginUser);
        }
    }
}