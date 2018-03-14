using System;
using System.Data;
using System.IO;
using System.Net;
using System.Text;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadManagement;
using LeadManagement.Utilities;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;

//https://workflow.gabriels.net/browse/CLM-537 - refer to the doc attached
namespace LeadManagement
{
    public class authenticate : BasePage
    {
        private string _code = "";
        public string Status = "";
        protected void Page_Load(object Sender, EventArgs E)
        {
	        var currentUser = ApplicationUser.Current;

			string userState = Request["state"];
            if(!String.IsNullOrEmpty( userState))
            {
                
                //get the token 
                //confirm anti-forgery state token
                if (userState == (string)Session["antiforgerystate"])
                {
                    //that confirms that the request is made by browser and not by the malicious application
                    _code = Request["code"];

                    //TODO: @Brian - lets put it to config
                    HttpWebRequest httpWReq = (HttpWebRequest)WebRequest.Create(LeadManagementHelper.GoogleSyncConfiguration.token_uri);

                    string postData = "code=" + _code;
                    postData += "&client_id=" + LeadManagementHelper.GoogleSyncConfiguration.client_id; // 258969611679-cvidrtf19s7mm8vkhj6fonl0ie97795p.apps.googleusercontent.com
                    postData += "&client_secret=" + LeadManagementHelper.GoogleSyncConfiguration.client_secret;  //"0MFBB953_IvmHg7id2eG9YCo"
                    postData += "&redirect_uri=" + (Request.IsSecureConnection ? "https://" : "http://") + Request.Url.Host + "/auth";
                    postData += "&grant_type=authorization_code";
                    
                    byte[] data = Encoding.UTF8.GetBytes(postData);
                    httpWReq.Method = "POST";
                    httpWReq.ContentType = "application/x-www-form-urlencoded";
                    httpWReq.ContentLength = data.Length;
                    
                    try
                    {

                        using (Stream stream = httpWReq.GetRequestStream())
                        {
                            stream.Write(data, 0, data.Length);
                        }
                        HttpWebResponse response = (HttpWebResponse)httpWReq.GetResponse();
                        Stream streamTxt = response.GetResponseStream();

                        if (streamTxt != null)
                        {
                            string responseString = new StreamReader(streamTxt).ReadToEnd();
                            GoogleSyncResponse obj = (GoogleSyncResponse)LeadManagementHelper.Deserialize(responseString, typeof(GoogleSyncResponse));
                            if (!obj.Equals(default(GoogleSyncResponse)))
                            {
                                DataRow record = AuthenticationManager.UpdateAppUser(authenticationToken: currentUser.Token,
                                                                    googleSyncEnabled:"Y",
                                                                    googleSyncAccessToken:obj.access_token,
                                                                    googleSyncExpirationDate:DateTime.Now.AddSeconds(obj.expires_in).ToString(),
                                                                    googleSyncRefreshToken: String.IsNullOrEmpty(obj.refresh_token) ? null : obj.refresh_token);

                                if (record != null)
                                {
                                    currentUser.GoogleSyncEnabled = true;
                                    Status = "success";
                                }
                                

                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        ExceptionLogger.LogException(new CRMException(String.Format("GoogleSync Getting Response from Google from {0} - {1}", Request.Url.Host, currentUser.Token), ex));
                        Status = "error";
                    }

                    Session.Remove(userState);
                    
                }
            }
            else
            {
                if (currentUser != null)
                {
                    string state = AuthenticationManager.GenerateMD5Hash(currentUser.Token);

                    Session.Add("antiforgerystate", state);
                    //&approval_prompt=force - this parameter should be included to re-prompt the user for consent before obtaining refresh token (if token was lost or something)
                    //we should discuss when do we display the button - should we allow user to on/off the feature? .... 
                    string authCodeUrl = String.Format(@"{0}?client_id={1}&approval_prompt=force&response_type=code&scope=https://www.googleapis.com/auth/calendar%20https://www.google.com/m8/feeds&redirect_uri={2}&state={3}&access_type=offline",
                        LeadManagementHelper.GoogleSyncConfiguration.auth_uri,
                        LeadManagementHelper.GoogleSyncConfiguration.client_id,
                        "http://" + Request.Url.Host + "/auth",
                        state
                    );
                    Response.Redirect(authCodeUrl);
                }
                else
                {
                    //TODO:@BRIAN what do we do? 
                }
            }
        }
    }
}