using System;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadManagement;


namespace LeadManagement.test
{
    public partial class tracking : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string id = Request["Id"];
            if (String.IsNullOrEmpty(id)) return;
            bool processed = CampaignController.TrackCampaignEmail(id);
            ExceptionLogger.LogException(new CRMException(String.Format("Processed email {0} {1}", id, processed?"success":"error")));

            Response.ContentType = "image/gif";
            byte[] data = System.IO.File.ReadAllBytes(Server.MapPath("~/test/Transparent1.gif"));

            Response.OutputStream.Write(data, 0, data.Length);
            Response.OutputStream.Flush();
            Response.End();
        }
    }
}