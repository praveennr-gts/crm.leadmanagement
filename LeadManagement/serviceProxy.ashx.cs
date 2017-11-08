using System;
using System.IO;
using System.Web;
using Gabriels.CRM.LeadManagement;
using System.Web.SessionState;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Exceptions;

namespace LeadManagement
{
    public class serviceProxy : IHttpHandler,  IReadOnlySessionState
    {
        public serviceProxy() { }

        
        public void ProcessRequest(HttpContext Context)
        {
            /* Create variables to hold the request and response. */
            HttpRequest Request = Context.Request;
            HttpResponse Response = Context.Response;            
            ILoginUser curLoginUser = null;
            string URL = null;
            try
            {
               curLoginUser = (Context.Session["CRM_LoginUser"] != null) ? (ILoginUser)(Context.Session["CRM_LoginUser"]) : null;
            }
            catch (Exception ex)
            {
                //should we redirect back to home page? 
                ExceptionLogger.LogException(new CRMException("Service Proxy Handler: getting user session error", ex));

                Response.StatusCode = 403;
                Response.StatusDescription = "The session has been expired. Please, login again";
                Response.Write("The session has been expired. Please, login again");
                Response.End();
                return;
            }
            if(curLoginUser == null)
            {
                //should we redirect back to home page? 
                ExceptionLogger.LogException(new CRMException("Service Proxy Handler: User is null"));
                Response.StatusCode = 403;
                Response.StatusDescription = "The session has been expired. Please, login again";
                Response.Write("The session has been expired. Please, login again");
                Response.End();
               
                //what do we return in case of error? should we use the same return new ProcessActionResult {Status = false, Message = "Error", Data = null};?
                return;
            }   
            
            try
            {
                //ASK Alex what do I use service parameter for? awsService --> FileServiceUrl

                if(Context.Request["service"].ToLower() == "awsservice")
                    URL = String.Format("{0}/{1}?IdAppUser={2}&Token={3}", LeadManagementHelper.FileServiceUrl, Context.Request["method"], curLoginUser.IdAppUser, curLoginUser.Token);
                else if(Context.Request["service"].ToLower() == "mailer")
                    URL = String.Format("{0}/{1}?IdAppUser={2}&Token={3}", LeadManagementHelper.EmailServiceUrl, Context.Request["method"], curLoginUser.IdAppUser, curLoginUser.Token);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Service Proxy Handler: parameters are not passed", ex));
                Response.StatusCode = 500;
                Response.StatusDescription = "URL cannot be define";
                Response.Write("The method or service parameters are not defined .");
                Response.End();
                //what do we return in case of error? should we use the same return new ProcessActionResult {Status = false, Message = "Error", Data = null};?
                return;
            }
            if (String.IsNullOrEmpty(URL))
            {
                ExceptionLogger.LogException(new CRMException("Service Proxy Handler: url related parameters are not passed"));
                Response.StatusCode = 500;
                Response.StatusDescription = "URL cannot be define";
                Response.Write("The method or service parameters are not defined .");
                Response.End();
                //what do we return in case of error? should we use the same return new ProcessActionResult {Status = false, Message = "Error", Data = null};?
                return;
            }
            
            /* Create an HttpWebRequest to send the URL on the utility and process results. */
            System.Net.HttpWebRequest utilityProxyRequest = (System.Net.HttpWebRequest)System.Net.HttpWebRequest.Create(URL);

            /* Set the appropriate values to the request methods. What else should we set? Alex was talking about header - some custom header that will tell utility -  it's us? */
            utilityProxyRequest.Method = Request.HttpMethod;
            utilityProxyRequest.Referer = Request.Headers["referer"];

            /* Set the body of ProxyRequest for POST requests to the proxy. */
            if (Request.InputStream.Length > 0)
            {
                //re-read the data from original request - for posted data has to create stream 

                byte[] Bytes = new byte[Request.InputStream.Length];

                Request.InputStream.Read(Bytes, 0, (int)Request.InputStream.Length);
                utilityProxyRequest.ContentLength = Bytes.Length;
                string ContentType = Request.ContentType;
                if (String.IsNullOrEmpty(ContentType))
                {
                    utilityProxyRequest.ContentType = "application/x-www-form-urlencoded";
                }
                else
                {
                    utilityProxyRequest.ContentType = ContentType;
                }

                using (Stream OutputStream = utilityProxyRequest.GetRequestStream())
                {
                    OutputStream.Write(Bytes, 0, Bytes.Length);
                }
            }
            else
            {
                //i love get requests
                utilityProxyRequest.Method = "GET";
            }

            System.Net.WebResponse ServerResponse = null;
            
            try
            {
                ServerResponse = utilityProxyRequest.GetResponse();
            }
            catch (System.Net.WebException ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Service Proxy Handler: Web Exception {0}", ex.Status.ToString())));
                Response.StatusCode = 500;
                Response.StatusDescription = ex.Status.ToString();
                Response.Write(ex.Response);
                Response.End();
                return;
            }

            /* Set up the response to the client if there is one to set up. */
            if (ServerResponse != null)
            {
                Response.ContentType = ServerResponse.ContentType;
                using (Stream ByteStream = ServerResponse.GetResponseStream())
                {
                    //we can check what is the content type like text, json, ... - but for now we only return easy to handle types
                    //if binary then we should use BinaryReader - but all the utility returns is json...
                    using (StreamReader Reader = new StreamReader(ByteStream))
                    {
                        string ResponseString = Reader.ReadToEnd();
                        Response.CacheControl = "no-cache";
                        Response.Write(ResponseString);
                    }                    
                    ServerResponse.Close();
                }
            }
            Response.End();
        }

      
        public bool IsReusable
        {
            get { return false; }
        }
    }
}