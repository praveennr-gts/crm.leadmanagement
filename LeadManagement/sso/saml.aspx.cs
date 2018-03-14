using System;
using Gabriels.CRM.LeadManagement.SAML;
using System.Security.Cryptography.X509Certificates;
using Gabriels.CRM.LeadManagement;
using System.Collections.Generic;
using Gabriels.CRM.LeadCore.Exceptions;
using System.Web.UI.HtmlControls;
using LeadManagement.Utilities;


namespace LeadManagement
{
    public class SSOSaml : BasePage
    {
        protected HtmlForm IdPFormRedirect;
        protected HtmlInputText SAMLResponse;
        protected HtmlInputText RelayState;

        protected void Page_Load(object sender, EventArgs e)
        {
			var currentUser = ApplicationUser.Current;

			//relay state is not sent with dotloop
			//remove from check
			//SSO?ConsumerServiceUrl=http://resources.ggsir.com/&RelayState=&Issuer=http://resources.ggsir.com/wp-content/plugins/miniorange-saml-20-single-sign-on/
			if (Request["RelayState"] != null && Request["ConsumerServiceUrl"] != null && Request["Issuer"] != null)
            {
                Session["RelayState"] = Request.Params["RelayState"]; 
                Session["ConsumerServiceUrl"] = Request.Params["ConsumerServiceUrl"];
                Session["Issuer"] = Request.Params["Issuer"];
            }
            
            if (Session["RelayState"] == null ||
                Session["ConsumerServiceUrl"] == null ||
                Session["Issuer"] == null)
            {
                //error - what do we do here?
                string temp = (Session["RelayState"] ?? "RelayState") + Environment.NewLine;
                temp += (Session["ConsumerServiceUrl"] ?? "ConsumerServiceUrl") + Environment.NewLine;
                temp += (Session["Issuer"] ?? "Issuer") + Environment.NewLine;

                ExceptionLogger.LogException(new CRMException("One of Session Variables set to null or doesn't exists " + temp));
                Response.Redirect("/home");
                Response.End();
            }
            try
            {
                if (currentUser == null)
                {
                    //this is not what we worry about as we assume the agent logs into docusign as direct link
                    Response.Redirect("/Home?redirectUrl=SSO");
                    Response.End();
                }
                else
                {
                   
                    string lastName = currentUser.LastName;
                    string firstName = currentUser.FirstName;
                    string emailAddress = currentUser.Email;
                    string userId = currentUser.Email;
                    string assertionIssuer = Request.Url.GetLeftPart(UriPartial.Authority) + "/SSO";

                    if (currentUser.Website.IdWebsite == 452)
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

					//should we load issuer data from db by currentUser - maybe later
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

                    HtmlGenericControl body = (HtmlGenericControl)Page.FindControl("bodySSO");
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