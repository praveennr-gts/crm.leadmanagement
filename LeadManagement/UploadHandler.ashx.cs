using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Runtime.Remoting.Contexts;
using System.Web;
using System.Web.Services.Description;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadManagement;
using System.Web.SessionState;
using System.IO;

namespace LeadManagement
{
    /// <summary>
    /// Summary description for UploadHandlerashx
    /// </summary>
    public class UploadHandlerashx : IHttpHandler, IReadOnlySessionState
    {
        protected string SUPPORT_TEMPLATE = "SupportTemplate.nustache";
        public void ProcessRequest(HttpContext context)
        {
            ILoginUser curLoginUser = (context.Session["CRM_LoginUser"] != null) ? (ILoginUser)(context.Session["CRM_LoginUser"]) : null;
            if (curLoginUser == null)
            {
                ProcessActionResult actionResult = new ProcessActionResult() { Status = false, Message = "Unauthorize User" };
                context.Response.Write(LeadManagementHelper.Serialize(actionResult));

            }
            string uploadedFileUrl = "";
            if (context.Request.Files.Count != 0)
            {
                try
                {
                    HttpPostedFile uploadedfile = context.Request.Files[0];

                    string fileName = uploadedfile.FileName;
                    string fileType = uploadedfile.ContentType;
                    int fileSize = uploadedfile.ContentLength;
                    string folder = HttpContext.Current.Server.MapPath("/Uploads");
                    if (!Directory.Exists(folder))                   
                        Directory.CreateDirectory(folder);

                    //should we make sure the file name is unique in a way?
                    fileName = String.Format("{0}_{1}_{2}_{3}", curLoginUser.IdUser, DateTime.Now.ToShortDateString().Replace("/", "-"),
                                             DateTime.Now.ToLongTimeString().Replace(":", "-"), fileName);
                                

                    uploadedfile.SaveAs(folder + "\\" + fileName);
                    uploadedFileUrl = String.Format("http://{0}/Uploads/{1}", context.Request.Url.Host, fileName);
                }
                catch (Exception ex)
                {
                    ExceptionLogger.LogException(new CRMException(String.Format("Upload Feedback user:{0}, file: {1}", curLoginUser.IdUser,uploadedFileUrl), ex));
                }

            }

            if (!String.IsNullOrEmpty(uploadedFileUrl) || !String.IsNullOrEmpty(context.Request["comments"]))
            {
                //lets send the email with either fileurl or/and comments
                try
                {
                    Dictionary<string, object> renderData = new Dictionary<string, object>();
                    renderData.Add("Feedback", true);
                    renderData.Add("Comments", context.Request["comments"]);
                    renderData.Add("UploadedFile", uploadedFileUrl);
                    string message =
                            Nustache.Core.Render.FileToString(
                                System.Web.HttpContext.Current.Server.MapPath("~/InternalTemplates/" + SUPPORT_TEMPLATE),
                                renderData);
                    SmtpClient smtpClient = MailUtility.GetSmtpClient(BaseConfiguration.SmtpPort, BaseConfiguration.SmtpHost);
                    MailMessage mailMessage = MailUtility.GetMailMessage("leadmanagement@gabriels.net", BaseConfiguration.GTSSupportEmail, BaseConfiguration.SmtpSenderEmail, String.Format("CMA Support - User:{0} - Email:{1} Comments", curLoginUser.IdUser, curLoginUser.Email), message);
                    smtpClient.Send(mailMessage);
                }
                catch (Exception ex)
                {
                    ExceptionLogger.LogException(new CRMException(String.Format("Send Feedback user:{0}, comments:{1}", curLoginUser.IdUser, context.Request["comments"] + uploadedFileUrl), ex));
                }
            }

            ProcessActionResult result = new ProcessActionResult() {Status = true, Message="Your feedback has been sent." };
                string returnValue = LeadManagementHelper.Serialize(result);
                        returnValue = returnValue.Trim();
                        context.Response.Write(returnValue);
                 

        }
        
        public bool IsReusable
        {
            get { return false; }
        }

    }
}