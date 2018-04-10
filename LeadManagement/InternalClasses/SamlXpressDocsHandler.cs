using System;
using System.Web;
using System.Xml;
using System.IO;
using System.Web.SessionState;
using System.IO.Compression;
using Gabriels.CRM.Common.Logging;
using System.Threading.Tasks;
using LeadManagement.Utilities;
using System.Collections.Generic;
using Gabriels.CRM.LeadManagement.SAML;
using System.Net;
using System.Text;
using System.Linq;

namespace Gabriels.CRM.LeadManagement
{
    public class SamlXpressDocsHandler : HttpTaskAsyncHandler, IReadOnlySessionState  //IHttpHandler, 
    {
        #region SamlXpressDocsHandler Members

        public bool IsReusable
        {
            // Return false in case your Managed Handler cannot be reused for another request.
            // Usually this would be false in case you have some state information preserved per request.
            get { return true; }
        }

        public static string UnZipStr(byte[] input)
        {
            using (MemoryStream inputStream = new MemoryStream(input))
            {
                using (DeflateStream gzip =
                  new DeflateStream(inputStream, CompressionMode.Decompress))
                {
                    using (StreamReader reader =
                      new StreamReader(gzip, System.Text.Encoding.UTF8))
                    {
                        return reader.ReadToEnd();
                    }
                }
            }
        }
        /// <summary>
        /// When overridden in a derived class, provides code that handles a synchronous task.
        /// </summary>
        /// <param name="context">The HTTP context.</param>
        /// <exception cref="T:System.NotSupportedException">The method is implemented but does not provide any default handling for synchronous tasks.</exception>
        public override void ProcessRequest(HttpContext context)
        {
            //throw new NotImplementedException();
        }

        public override async Task ProcessRequestAsync(HttpContext context)
        {
            Dictionary<string, object> ssoConfig = null;
            try
            {
                
                var currentSiteSettings = SiteSettings.Current;
                var curLoginUser = AuthenticationManager.CurrentUser;
                if (curLoginUser == null)
                {
                    throw new CRMException("UserNotAuthenticated"); //we will redirect user - to home for login, but we need to 
                }

                var cookies = context.Request.Cookies;
               

                string RelayState = context.Request.Form["RelayState"];
                string SAMLRequest = context.Request.Form["SAMLRequest"];
                
                string ID, AssertionConsumerServiceURL, Destination, Issuer;
                //if the request invalid - redirect to error page

                if (!TryParseSamlRequest(SAMLRequest, RelayState, out ID, out AssertionConsumerServiceURL, out Destination, out Issuer)) {
                    throw new CRMException("InvalidSAMLRequest");
                }
                //or should we first check if user not logged in - 
                ssoConfig = UserController.GetXpressDocsSSOConfigurationByIssuer(Issuer);
                if (ssoConfig == null)
                {
                    throw new CRMException("GetSSOConfigurationError");
                }               
               
                /*
                    if(curLoginUser.Website.IdWebsite != Convert.ToInt16(ssoConfig["IdWebsite"]))
                    {
                        throw new CRMException("ImposterIsHere"); //?
                    }
                */

                string SAMLResponse = BuildSAMLResponse(ID, AssertionConsumerServiceURL, Issuer, "");
                ExceptionLogger.LogException(new CRMException(String.Format("SAMLResponse -- > {0}", SAMLResponse)));

                //this is the form - works
                /* 
                string form = @"<form id='IdPFormRedirect' action='{0}' method='POST'>
                                 <div>
                                    <input name='SAMLResponse' value = '{1}' type='hidden'  />
                                    <input name='RelayState' value = '{2}' type='hidden'   />
                                </div>
                                <input type='submit' value='submit'>
                                </form>";



                context.Response.Write(String.Format(form, AssertionConsumerServiceURL, SAMLResponse, RelayState));
                context.Response.End();
                */

                
               

                string postData = String.Format("SAMLResponse={0}&RelayState={1}", HttpUtility.UrlEncode(SAMLResponse), RelayState);


                //--------------------------------------------------------------------------------------------------------------
                //this block gets contents of the response, writes it back to the browser for the form submission  - not working
                //prob. the content of the xpressdocs response contains this session, but in order to properly submit this form
                //back we need to pass a full response

               /* string responseContents = await GetURLContentsAsync(AssertionConsumerServiceURL, postData);
                
                //string responseContents = await GetURLContentsAsync("http://de-xpressdocs.crm.gabriels.net/SAMLTestHandler", postData, true);
                //example of the response is needed here to parse the session id

                ExceptionLogger.LogException(new CRMException(String.Format("XpressDocs Response -- > {0}", responseContents)));

                //testing sent saml
                //context.Response.AddHeader("Content-Type", "text/xml");

                if (String.IsNullOrEmpty(responseContents))
                {
                    //
                    throw new CRMException("ErrorSendingSAMLResponse");
                }
                 
                context.Response.Write(responseContents);
                

                *///---------------------------------------------------------------------------------------------------------------



                await GetResponseAsync(context.Response, AssertionConsumerServiceURL, postData);

                //----------

                //get idsession from the response
                //get print order by id (saved in session)
                //build order details
                //call  await GetURLContentsAsync("https://www.stage.xpressdocs.com/next/web_services/restful/distribution.php?uuid="+idsession, postOrderData);
                //get redirect url
                //clear session variables
                //redirect user


            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("SamlXpressDocsHandler try/catch block request"), ex));
                if(ex.Message == "UserNotAuthenticated")
                {
                    //we will have to redirect user to login, once logged in user will make another request to 
                    //on request handler should we call the configuration procedure by idwebsite to redirect user?
                    
                    context.Response.Redirect(String.Format("/Home"));

                }else
                {
                    //should we get the idlisting by saved session, redirect user with the action and show an error                    
                }
                //clear session variables

            }

        }

        private async Task GetResponseAsync(HttpResponse original_response, string AssertionConsumerServiceURL, string postData = null, bool test = false)
        {
            try
            {
                // The return from xpressdocs  ends up in the content.  
                var content = new MemoryStream();
                // Initialize an HttpWebRequest for the current URL.             
                var webReq = (HttpWebRequest)WebRequest.Create(AssertionConsumerServiceURL);
                webReq.CookieContainer = new CookieContainer();
                webReq.Method = "POST";
                // set SSL handling for requests 
                if (!test)
                {
                    ServicePointManager.Expect100Continue = true;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                }

                if (!String.IsNullOrEmpty(postData))
                {
                    byte[] data = System.Text.Encoding.UTF8.GetBytes(postData);
                    webReq.ContentType = "application/x-www-form-urlencoded";
                    webReq.ContentLength = postData.Length;
                    using (Stream stream = await webReq.GetRequestStreamAsync())
                    {
                        stream.Write(data, 0, data.Length);
                    }
                }

                using (WebResponse wresponse = await webReq.GetResponseAsync())
                {
                    // set the response values based on received values
                    // original_response.StatusCode = (int)response.StatusCode;
                    // original_response.StatusDescription = response.StatusDescription;

                    HttpWebResponse response = (HttpWebResponse)wresponse;
                    //original_response.ClearHeaders();
                    //original_response.ClearContent();
                    //original_response.ContentType = response.ContentType;
                    // get all other headers - why cookies are not set when we set headers?
                    //original_response.Headers.Add(response.Headers);
                    
                    foreach (Cookie fetchedCookie in response.Cookies)
                    {
                        System.Web.HttpCookie cookie = new System.Web.HttpCookie(fetchedCookie.Name);
                        cookie.Value = fetchedCookie.Value;
                        original_response.SetCookie(cookie);
                    }
                    
                   
                    // Get the data stream that is associated with the specified url.  
                    using (Stream responseStream = response.GetResponseStream())
                    {                        
                        await responseStream.CopyToAsync(original_response.OutputStream);
                    }
                    
                    original_response.End();
                }
                
            }
            catch (Exception ex)
            {
                //what should we do here...
                ExceptionLogger.LogException(new CRMException(String.Format("GetURLContentsAsync"), ex));
            }
            
        }

        private async Task<string> GetURLContentsAsync(string AssertionConsumerServiceURL, string postData = null, bool test = false)
        {
            try
            {
                // The return from xpressdocs  ends up in the content.  
                var content = new MemoryStream();
                // Initialize an HttpWebRequest for the current URL.             
                var webReq = (HttpWebRequest)WebRequest.Create(AssertionConsumerServiceURL);

                webReq.Method = "POST";
                // set SSL handling for requests 
                if (!test)
                {
                    ServicePointManager.Expect100Continue = true;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                }

                if (!String.IsNullOrEmpty(postData))
                {
                    byte[] data = System.Text.Encoding.UTF8.GetBytes(postData);
                    webReq.ContentType = "application/x-www-form-urlencoded";
                    webReq.ContentLength = postData.Length;
                    using (Stream stream = await webReq.GetRequestStreamAsync())
                    {
                        stream.Write(data, 0, data.Length);
                    }
                }
                using (WebResponse response = await webReq.GetResponseAsync())
                {
                    
                    // Get the data stream that is associated with the specified url.  
                    using (Stream responseStream = response.GetResponseStream())
                    {
                        await responseStream.CopyToAsync(content);
                    }
                }
                return Encoding.UTF8.GetString(content.ToArray());
            }catch(Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("GetURLContentsAsync"), ex));
            }
            return null;
        }

        private bool TryParseSamlRequest(string SAMLRequest, string RelayState,  out string ID, out string AssertionConsumerServiceURL, out string Destination, out string Issuer)
        {
            ID = AssertionConsumerServiceURL = Destination = Issuer = null;
           

            XmlDocument SAMLXML = new XmlDocument();
            String SAMLRequestString = "";
            try
            {
                SAMLRequestString = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(SAMLRequest));
                SAMLXML.LoadXml(SAMLRequestString);
            }
            catch (XmlException xmlException)
            {
                //if the loadxml fires error lets try and deflate the string - could be zipped xml
                ExceptionLogger.LogException(new CRMException(String.Format("TryParseSamlRequest loadXML"), xmlException));
                SAMLRequestString = UnZipStr(Convert.FromBase64String(SAMLRequest));
                SAMLXML.LoadXml(SAMLRequestString);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("TryParseSamlRequest loadXML Exception"), ex));
                return false;
            }

            ExceptionLogger.LogException(new CRMException(String.Format("Raw SAMLRequest {0} \n SAMLRequest Decoded {1} \n Raw RelayState {2}", SAMLRequest, SAMLRequestString, RelayState)));
          

            try
            {
                XmlNamespaceManager ns = new XmlNamespaceManager(SAMLXML.NameTable);
                ns.AddNamespace("samlp", "urn:oasis:names:tc:SAML:2.0:protocol");
                ns.AddNamespace("saml", "urn:oasis:names:tc:SAML:2.0:assertion");
                XmlElement xeAuthnRequest = SAMLXML.DocumentElement;

                ID = xeAuthnRequest.GetAttribute("ID");
                AssertionConsumerServiceURL = xeAuthnRequest.GetAttribute("AssertionConsumerServiceURL");
                Destination = xeAuthnRequest.GetAttribute("Destination");

                XmlElement xeIssuer = xeAuthnRequest.SelectSingleNode("saml:Issuer", ns) as XmlElement;
                Issuer = xeIssuer.InnerText;
                return !(String.IsNullOrEmpty(ID) ||
                        String.IsNullOrEmpty(AssertionConsumerServiceURL) ||
                        String.IsNullOrEmpty(Destination) ||
                        String.IsNullOrEmpty(Issuer) ||
                        String.IsNullOrEmpty(RelayState));
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("TryParseSamlRequest parsing xml"), ex));

            }
            return false;
          
        }

        private string BuildSAMLResponse(string InResponseTo, string Destination, string Issuer, string Audience)
        {
            var currentSiteSettings = SiteSettings.Current;
            var curLoginUser = AuthenticationManager.CurrentUser;
            //usp_Utility_GetSSOMetaDataByAuthenticationToken
            string UserID = "DE\\gbitici";
            string EmailAddress = "gentiana.bitici@elliman.com";
            string OfficeId = "50";
            string Role = "Agent";

            Dictionary<string, string> Attributes = new Dictionary<string, string>();
            Attributes.Add("UserID", UserID);
            Attributes.Add("EmailAddress", EmailAddress);                             //required
            //Attributes.Add("FirstName", "Gentiana");                      //required for new user
            //Attributes.Add("LastName", "Bitici");                         //required for new user
            Attributes.Add("OfficeId", OfficeId);
            Attributes.Add("Role", Role);
            
            //Attributes.Add("OfficeName", curLoginUser.AppUserName);       //required for new user
            //Attributes.Add("OfficeAddress1", curLoginUser.AppUserName);   //required for new user
            //Attributes.Add("OfficeAddress2", curLoginUser.AppUserName);   //required for new user
            //Attributes.Add("OfficeCity", curLoginUser.AppUserName);       //required for new user
            //Attributes.Add("OfficeState", curLoginUser.AppUserName);      //required for new user
            //Attributes.Add("OfficeZip", curLoginUser.AppUserName);        //required for new user
            //Attributes.Add("OfficePhone", curLoginUser.AppUserName);      //required for new user


            return SAML20Assertion.CreateSAML20Response(InResponseTo, Issuer, 5,  Audience, UserID, Destination, Attributes);
        }
             
        



        #endregion


    }
    
}


