using System;
using System.IO;
using System.Web;
using Gabriels.CRM.LeadManagement;
using System.Web.SessionState;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Exceptions;
using System.Threading;
using System.Net;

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
               if (curLoginUser == null)
                    throw new Exception("User not authenticated");
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Service Proxy Handler: getting user session error", ex));

                Response.StatusCode = 403;
                Response.StatusDescription = "The session has been expired. Please, login again";
                Response.Write("The session has been expired. Please, login again");
                Response.End();
                return;
            }
            
            try
            {

                if (Context.Request["service"].ToLower() == "awsservice")
                    URL = String.Format("{0}/{1}?IdAppUser={2}&Token={3}", LeadManagementHelper.FileServiceUrl, Context.Request["method"], curLoginUser.IdAppUser, curLoginUser.Token);
                else if (Context.Request["service"].ToLower() == "mailer")
                    URL = String.Format("{0}/{1}?IdAppUser={2}&Token={3}", LeadManagementHelper.EmailServiceUrl, Context.Request["method"], curLoginUser.IdAppUser, curLoginUser.Token);
                else {
                    throw new Exception("Wrong Service Parameter");
                }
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
            
            /* Create an HttpWebRequest to send the URL on the utility and process results. */
            System.Net.HttpWebRequest utilityProxyRequest = (System.Net.HttpWebRequest)System.Net.HttpWebRequest.Create(URL);

            //just copy all headers to the Request
            utilityProxyRequest.Method = Request.HttpMethod;           
            utilityProxyRequest.Headers.Add(Request.Headers);           


            /* Set the body of ProxyRequest for POST requests to the proxy. */
            if (Request.InputStream.Length > 0)
            {
                //re-read the data from original request - for posted data has to create stream 

                byte[] Bytes = new byte[Request.InputStream.Length];

                Request.InputStream.Read(Bytes, 0, (int)Request.InputStream.Length);
                utilityProxyRequest.ContentLength = Bytes.Length;
                utilityProxyRequest.ContentType = Request.ContentType;
              

                using (Stream OutputStream = utilityProxyRequest.GetRequestStream())
                {
                    OutputStream.Write(Bytes, 0, Bytes.Length);
                }
            }
            else
            {
                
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
                Response.Headers.Add(ServerResponse.Headers);
                using (Stream ByteStream = ServerResponse.GetResponseStream())
                {
                    
                    using (StreamReader Reader = new StreamReader(ByteStream))
                    {
                        string ResponseString = Reader.ReadToEnd();
                        Response.Write(ResponseString);
                    }                    
                    ServerResponse.Close();
                }
            }
            Response.End();
        }

      
        public bool IsReusable
        {
            get { return true; }
        }
    }
}