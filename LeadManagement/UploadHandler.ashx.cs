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
                context.Response.End();

            }
            string returnValue = "";
            ProcessActionResult result = new ProcessActionResult {Status = false, Data = null, Message = ""};
            if (context.Request.Files.Count != 0)
            {
                string type = context.Request["type"];
                if(string.IsNullOrEmpty(type))
                    type = "feedback";
                if (context.Request["type"]=="feedback")
                {
                    result = SaveFeedback(context, curLoginUser);
                }
                else if (context.Request["type"] == "contact")
                {
                    result = ConvertToContact(context, curLoginUser);
                }
            }
            returnValue = LeadManagementHelper.Serialize(result);
            returnValue = returnValue.Trim();
            context.Response.Write(returnValue);
       
        }

        private ProcessActionResult ConvertToContact(HttpContext Context, ILoginUser CurLoginUser)
        {
            string uploadedFileUrl = "";
            List<KeyValuePair<int, string>> errorLines = new List<KeyValuePair<int, string>>();
            int idcontactgroup = !String.IsNullOrEmpty(Context.Request["IdContactGroup"])
                                     ? Convert.ToInt32(Context.Request["IdContactGroup"])
                                     : 0;
            int successCount = 0;
            int duplicatesCount = 0;
            try
            {
                HttpPostedFile uploadedfile = Context.Request.Files[0];
                System.IO.Stream inStream = uploadedfile.InputStream;
                StreamReader sr = new StreamReader(uploadedfile.InputStream);
                string csvData = sr.ReadToEnd();
                errorLines = Validate(csvData);
                //TODO: for testing uncomment line 69 and comment line 70
                //errorLines.Add(new KeyValuePair<int, string>(3, "irina, marina, balerina"));
                if(errorLines.Count>0)
                    return new ProcessActionResult() { Status = false, Message = "ValidationError", Data = errorLines };

                string[] lines = csvData.Split(new string[] { System.Environment.NewLine }, System.StringSplitOptions.RemoveEmptyEntries);
                
                List<CSVContactInfo> contacts = new List<CSVContactInfo>();
                contacts.AddRange(from string line in lines select new CSVContactInfo(line));
                duplicatesCount = contacts.Count; //save original count

                List<Contact> existingContacts = CurLoginUser.GetContacts();
                contacts.RemoveAll(Contact => existingContacts.Any(C => C.Name.ToLower() == Contact.Name.ToLower() && C.Email.ToLower() == Contact.Email.ToLower()));
                duplicatesCount = duplicatesCount - contacts.Count;
                for(int counter = 1; counter<contacts.Count; counter++)
                {
                    CSVContactInfo contact = contacts[counter];
                    bool status = ContactController.AddContact(idcontactgroup,
                                                                CurLoginUser.IdAccount,
                                                                CurLoginUser.IdAccountGroup,
                                                                contact.Name,
                                                                contact.Email,
                                                                contact.Phone,
                                                                   "",
                                                                   "",
                                                                   0,
                                                                  CurLoginUser.UserType == UserType.Agent ? CurLoginUser.IdUser : null) > -1;
                    if (!status)
                    {
                        errorLines.Add(new KeyValuePair<int, string>(counter, contact.Source));
                    }
                    else
                    {
                        successCount++;
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("ConvertToContact", ex));
                new ProcessActionResult() { Status = false, Message = "Error converting file. Please contact tech support.", Data = ex };
            }
            return new ProcessActionResult() { Status = true, Message = "CSV data has been converted to contacts" , Data = new {count=successCount, duplicates=duplicatesCount}};
        }
        private List<KeyValuePair<int, string>> Validate(string CSVData)
        {
            string[] lines = CSVData.Split(new string[] { System.Environment.NewLine },System.StringSplitOptions.RemoveEmptyEntries);
            List<KeyValuePair<int, string>> errorLines = new List<KeyValuePair<int, string>>();
            int count = 0;
            foreach(string line in lines)
            {
                if (line.Split(',').Length < 3) errorLines.Add(new KeyValuePair<int, string>(count, line));
                count++;
            }
            return errorLines;
        }

        private ProcessActionResult SaveFeedback(HttpContext Context, ILoginUser CurLoginUser)
        {
            string uploadedFileUrl = "";
            try
                {
                    HttpPostedFile uploadedfile = Context.Request.Files[0];

                    string fileName = uploadedfile.FileName;
                    string fileType = uploadedfile.ContentType;
                    int fileSize = uploadedfile.ContentLength;
                    string folder = HttpContext.Current.Server.MapPath("/Uploads");
                    if (!Directory.Exists(folder))                   
                        Directory.CreateDirectory(folder);

                    //should we make sure the file name is unique in a way?
                    fileName = String.Format("{0}_{1}_{2}_{3}", CurLoginUser.IdUser, DateTime.Now.ToShortDateString().Replace("/", "-"),
                                             DateTime.Now.ToLongTimeString().Replace(":", "-"), fileName);
                                

                    uploadedfile.SaveAs(folder + "\\" + fileName);
                    uploadedFileUrl = String.Format("http://{0}/Uploads/{1}", Context.Request.Url.Host, fileName);
                }
                catch (Exception ex)
                {
                    ExceptionLogger.LogException(new CRMException(String.Format("Upload Feedback user:{0}, file: {1}", CurLoginUser.IdUser,uploadedFileUrl), ex));
                }

            

            if (!String.IsNullOrEmpty(uploadedFileUrl) || !String.IsNullOrEmpty(Context.Request["comments"]))
            {
                //lets send the email with either fileurl or/and comments
                try
                {
                    Dictionary<string, object> renderData = new Dictionary<string, object>();
                    renderData.Add("Feedback", true);
                    renderData.Add("User", CurLoginUser.IdUser);
                    renderData.Add("Email",  CurLoginUser.Email);
                    renderData.Add("Comments", Context.Request["comments"]);
                    renderData.Add("UploadedFile", uploadedFileUrl);
                    
                   
                     //0 For Reassign, 1/2 for Sign Up/Register, 3 for Support
                    Template dbtemplate = TemplateController.GetNotificationTemplate(3);
                    string message =
                    Nustache.Core.Render.StringToString(dbtemplate.Body, renderData);

                        SmtpClient smtpClient = MailUtility.GetSmtpClient(BaseConfiguration.SmtpPort, BaseConfiguration.SmtpHost);
                        MailMessage mailMessage = MailUtility.GetMailMessage("leadmanagement@gabriels.net", BaseConfiguration.GTSSupportEmail, BaseConfiguration.SmtpSenderEmail,dbtemplate.Subject , message);
                        smtpClient.Send(mailMessage);
                }
                catch (Exception ex)
                {
                    ExceptionLogger.LogException(new CRMException(String.Format("Send Feedback user:{0}, comments:{1}", CurLoginUser.IdUser, Context.Request["comments"] + uploadedFileUrl), ex));
                }
            }

            return new ProcessActionResult() {Status = true, Message="Your feedback has been sent." };

    }

        public bool IsReusable
        {
            get { return false; }
        }

    }
}