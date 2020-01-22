using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.SAML;
using Gabriels.CRM.LeadManagement;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Web.UI.HtmlControls;


namespace LeadManagement
{
    public class SSOSaml : BasePage
    {
        protected HtmlForm IdPFormRedirect;
        protected HtmlInputText SAMLResponse;
        protected HtmlInputText RelayState;

        protected void Page_Load(object sender, EventArgs e)
        {
            var currentUser = AuthenticationManager.CurrentUser;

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
                var temp = (Session["RelayState"] ?? "RelayState") + Environment.NewLine;
                temp += (Session["ConsumerServiceUrl"] ?? "ConsumerServiceUrl") + Environment.NewLine;
                temp += (Session["Issuer"] ?? "Issuer") + Environment.NewLine;

                ExceptionLogger.LogException(
                    new CRMException("One of Session Variables set to null or doesn't exists " + temp));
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
                    var lastName = currentUser.LastName;
                    var firstName = currentUser.FirstName;
                    var emailAddress = currentUser.Email;
                    var userId = currentUser.Email;
                    var assertionIssuer = Request.Url.GetLeftPart(UriPartial.Authority) + "/SSO";

                    if (currentUser.Website.IdWebsite == 452)
                    {
                        //TODO: if kuperrealty will implement saml for other sso providers we need to verify provider type here - ConsumerServiceUrl? 
                        var sso = UserController.GetSSOLoginCredentials(SSOProvider.DotLoop);
                        if (sso.IsValid)
                        {
                            lastName = sso.LastName;
                            firstName = sso.FirstName;
                            emailAddress = sso.EmailAddress;
                            userId = sso.UserID;
                        }

                        //assertionIssuer = "http://connect.kuperrealty.com/SSO";
                    }

                    var samlAttributes = new Dictionary<string, string>
                    {
                        {"http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress", emailAddress},
                        {"http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname", firstName},
                        {"http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname", lastName}
                    };
                    // optional -- "http://schemas.account.docusign.com/ws/2015/09/identity/claims/accountid"  if we have DocuSign ID for the account associated with the user
                    // optional - "http://schemas.account.docusign.com/ws/2015/09/identity/claims/permissionprofileid" 

                    var certPath = System.Web.Hosting.HostingEnvironment.MapPath(@"~/App_Data/gabriels.cert.pfx") 
                                   ?? string.Empty;
                    ExceptionLogger.LogException(new CRMException("[CERTIFICATE PATH]" + certPath));

                    var signingCert = new X509Certificate2(certPath, "irina");
                    // Add base 64 encoded SAML Response to form for POST
                    var nameId = userId;

                    //should we load issuer data from db by currentUser - maybe later
                    var samlRelay = Session["RelayState"].ToString();
                    var consumerUrl = Session["ConsumerServiceUrl"].ToString();
                    var audience = Session["Issuer"].ToString();


                    //change to assertionIssuer ...
                    var samlResponse = SAML20Assertion.CreateSAML20Response(assertionIssuer,
                        5,
                        audience,
                        nameId,
                        consumerUrl,
                        samlAttributes,
                        signingCert);

                    SAMLResponse.Value = samlResponse;
                    RelayState.Value = samlRelay;
                    IdPFormRedirect.Action = consumerUrl;

                    //Before redirecting should we clear the session keys
                    Session["RelayState"] = null;
                    Session["ConsumerServiceUrl"] = null;
                    Session["Issuer"] = null;

                    var body = (HtmlGenericControl) Page.FindControl("bodySSO");
                    body?.Attributes.Add("onload", "document.forms.IdPFormRedirect.submit();");
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(
                    "Process SAML Request and Create SAML Response try/catch", ex));
                //we need general page to redirect in case of error at this point...
            }
        }
    }
}