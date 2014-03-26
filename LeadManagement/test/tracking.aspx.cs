using System;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadManagement;


namespace LeadManagement.test
{
    public class tracking : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string id = Request["Id"];
            
            if (String.IsNullOrEmpty(id)) return;
            try
            {
                bool processed = CampaignController.TrackCampaignEmail(id);
            }
            catch(Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Processed email {0}", id), ex));
            }
            Response.TransmitFile(Server.MapPath("~/test/Transparent.gif"));
            Response.End();
            
        }
    }
}