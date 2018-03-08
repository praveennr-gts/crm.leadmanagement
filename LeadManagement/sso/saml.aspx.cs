using System;
using Gabriels.CRM.LeadManagement.SAML;
using Gabriels.CRM.LeadManagement.SAML.Schema;
using System.Security.Cryptography.X509Certificates;
using Gabriels.CRM.LeadManagement;
using System.Collections.Generic;
using System.Xml.Serialization;
using System.Xml;
using System.Security.Cryptography.Xml;
using Gabriels.CRM.LeadCore.Exceptions;
using System.Web.UI.HtmlControls;


namespace LeadManagement
{
    public class SSOSaml : BasePage
    {
        protected global::System.Web.UI.HtmlControls.HtmlForm IdPFormRedirect;
        protected global::System.Web.UI.HtmlControls.HtmlInputText SAMLResponse;
        protected global::System.Web.UI.HtmlControls.HtmlInputText RelayState;

        protected void Page_Load(object sender, EventArgs e)
        {
            //relay state is not sent with dotloop
            //remove from check
            //SSO?ConsumerServiceUrl=http://resources.ggsir.com/&RelayState=&Issuer=http://resources.ggsir.com/wp-content/plugins/miniorange-saml-20-single-sign-on/
            if (Request["RelayState"] != null && Request["ConsumerServiceUrl"] != null && Request["Issuer"] != null)
            {
                Session["RelayState"] = Request.Params["RelayState"].ToString(); 
                Session["ConsumerServiceUrl"] = Request.Params["ConsumerServiceUrl"].ToString();
                Session["Issuer"] = Request.Params["Issuer"].ToString();
            }
            
            if (Session["RelayState"] == null ||
                Session["ConsumerServiceUrl"] == null ||
                Session["Issuer"] == null)
            {
                //error - what do we do here?
                string temp = (Session["RelayState"] ?? "RelayState").ToString() + System.Environment.NewLine;
                temp += (Session["ConsumerServiceUrl"] ?? "ConsumerServiceUrl").ToString() + System.Environment.NewLine;
                temp += (Session["Issuer"] ?? "Issuer").ToString() + System.Environment.NewLine;

                ExceptionLogger.LogException(new CRMException("One of Session Variables set to null or doesn't exists " + temp));
                Response.Redirect("/home");
                Response.End();
            }
            try
            {
                if (curLoginUser == null)
                {
                    //this is not what we worry about as we assume the agent logs into docusign as direct link
                    Response.Redirect("/Home?redirectUrl=SSO");
                    Response.End();
                }
                else
                {
                   
                    string lastName = curLoginUser.LastName;
                    string firstName = curLoginUser.FirstName;
                    string emailAddress = curLoginUser.Email;
                    string userId = curLoginUser.Email;
                    string assertionIssuer = Request.Url.GetLeftPart(UriPartial.Authority) + "/SSO";

                    if (curLoginUser.Website.IdWebsite == 452)
                    {
                        //TODO: if kuperrealty will implement saml for other sso providers we need to verify provider type here - ConsumerServiceUrl? 
                        SsoCredentials sso = UserController.GetSSOLoginCredentials(SSOProvider.DotLoop);
                        if (sso.IsValid)
                        {
                            lastName = sso.LastName;
                            firstName = sso.FirstName;
                            emailAddress = sso.EmailAddress;
                            userId = sso.UserID;
                        }                        
                        //assertionIssuer = "http://connect.kuperrealty.com/SSO";
                    }
                    
                    Dictionary<string, string> SAMLAttributes = new Dictionary<string, string>();
                    SAMLAttributes.Add("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress", emailAddress);
                                        SAMLAttributes.Add("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname", firstName);
                    SAMLAttributes.Add("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname", lastName);
                    
                    // optional -- "http://schemas.account.docusign.com/ws/2015/09/identity/claims/accountid"  if we have DocuSign ID for the account associated with the user
                    // optional - "http://schemas.account.docusign.com/ws/2015/09/identity/claims/permissionprofileid" 

                    String CertPath = System.Web.Hosting.HostingEnvironment.MapPath(@"~/App_Data/gabriels.cert.pfx");
                    ExceptionLogger.LogException(new CRMException("[CERTIFICATE PATH]" + CertPath));

                    X509Certificate2 SigningCert = new X509Certificate2(CertPath, "irina");
                    // Add base 64 encoded SAML Response to form for POST
                    String NameID = userId;

                    //should we load issuer data from db by curLoginUser - maybe later
                    string samlRelay = Session["RelayState"].ToString();
                    string consumerUrl = Session["ConsumerServiceUrl"].ToString();
                    string audience = Session["Issuer"].ToString();                  


                    //change to assertionIssuer ...
                    string samlResponse = SAML20Assertion.CreateSAML20Response(assertionIssuer,
                        5,
                        audience,
                        NameID,
                        consumerUrl,
                        SAMLAttributes,
                        SigningCert);

                    SAMLResponse.Value = samlResponse;
                    RelayState.Value = samlRelay;
                    IdPFormRedirect.Action = consumerUrl;

                    //Before redirecting should we clear the session keys
                    Session["RelayState"] = null;
                    Session["ConsumerServiceUrl"] = null;
                    Session["Issuer"] = null;

                    HtmlGenericControl body = (HtmlGenericControl)this.Page.FindControl("bodySSO");
                    if (body != null)
                    {
                        body.Attributes.Add("onload", "document.forms.IdPFormRedirect.submit();");
                    }
                   
                }
            }
            catch(Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Process SAML Request and Create SAML Response try/catch", ex));
                //we need general page to redirect in case of error at this point...

            } 

        }
      
       
    }
}