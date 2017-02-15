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
            
            if (Session["RelayState"] == null ||
                Session["ConsumerServiceUrl"] == null ||
                Session["Issuer"] == null)
            {
                //error - what do we do here?
                string temp = (Session["RelayState"] ?? "RelayState").ToString() + System.Environment.NewLine;
                temp += (Session["ConsumerServiceUrl"] ?? "ConsumerServiceUrl").ToString() + System.Environment.NewLine;
                temp += (Session["Issuer"] ?? "Issuer").ToString() + System.Environment.NewLine;

                ExceptionLogger.LogException(new CRMException("One of Session Variables set to null or doesn't exists " + temp) );
                Response.Redirect("/home");                
            }
            try
            {
                if (curLoginUser == null)
                {
                    //this is not what we worry about as we assume the agent logs into docusign as direct link
                    Response.Redirect("/Home?redirectUrl=SSO");
                }
                else
                {
                    // get the certificate
                    // user is not null

                    string name = "";
                    string lastName = "";
                    string firstName = "";
                    string emailAddress = "";
                    string userId = "";
                    string assertionIssuer = "";
                    if (curLoginUser.Website.IdWebsite == 533)
                    {
                        name = curLoginUser.Name;
                        int idx = curLoginUser.Name.LastIndexOf(' ');
                        lastName = curLoginUser.Name.Substring(idx + 1);
                        firstName = curLoginUser.Name.Substring(0, idx);
                        emailAddress = curLoginUser.Email;
                        userId = curLoginUser.Email; //previously used curLoginUser.IdAppUser - make sure it works after change for warburg
                        assertionIssuer = "http://dashboard2.warburgrealty.com/SSO";
                    }
                    else if (curLoginUser.Website.IdWebsite == 452)
                    {
                        
                        SsoCredentials sso = curLoginUser.GetSSOLoginCredentials(SSOProvider.DotLoop);
                        lastName = sso.LastName;
                        firstName = sso.FirstName;
                        emailAddress = sso.EmailAddress;
                        userId = sso.UserID;
                        assertionIssuer = "http://connect.kuperrealty.com/SSO";
                    }
                    Dictionary<string, string> SAMLAttributes = new Dictionary<string, string>();
                    SAMLAttributes.Add("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress", emailAddress);
                    //TODO: firstname lastname - just split by the first space from the end

                    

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

                    // Here is the problem!!!
                    
                    //what is SP URL redirect value? or all our requests are first go through identity validation?

                    SAMLResponse.Value = samlResponse;
                    RelayState.Value = samlRelay;
                    IdPFormRedirect.Action = consumerUrl;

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