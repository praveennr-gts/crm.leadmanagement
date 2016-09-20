using System;
using Gabriels.CRM.LeadManagement.SAML;
using Gabriels.CRM.LeadManagement.SAML.Schema;
using System.Security.Cryptography.X509Certificates;
using Gabriels.CRM.LeadManagement;
using System.Collections.Generic;
using System.Xml.Serialization;
using System.Xml;
using System.Security.Cryptography.Xml;

using System.Web.UI.HtmlControls;

namespace LeadManagement
{
    public class Docusign : BasePage
    {
        protected global::System.Web.UI.HtmlControls.HtmlForm IdPFormRedirect;
        protected global::System.Web.UI.HtmlControls.HtmlInputText SAMLResponse;
        protected global::System.Web.UI.HtmlControls.HtmlInputText RelayState;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["SAMLRequest"] == null)
            {
                //error - what do we do here?
                Response.End();
            }
            if (Session["RelayState"] == null)
            {
                //error - what do we do here?
                Response.End();
            }

            if (curLoginUser == null)
            {
                //save the RelayState and SAMLRequest in Session 
                Response.Redirect("/Home?redirectUrl=SSOLogin");
            }else
            {
                // get the certificate
                // user is not null
                Dictionary<string, string> SAMLAttributes = new Dictionary<string, string>();
                SAMLAttributes.Add("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress", curLoginUser.Email);
                //TODO: firstname lastname - just split by the first space from the end
                int idx = curLoginUser.Name.LastIndexOf(' ');

                string lastName = curLoginUser.Name.Substring(idx + 1);
                string firstName = curLoginUser.Name.Substring(0, idx);

                SAMLAttributes.Add("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname", firstName);
                SAMLAttributes.Add("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname", lastName);
                // optional -- "http://schemas.account.docusign.com/ws/2015/09/identity/claims/accountid"  if we have DocuSign ID for the account associated with the user
                // optional - "http://schemas.account.docusign.com/ws/2015/09/identity/claims/permissionprofileid" 

                String CertPath = System.Web.Hosting.HostingEnvironment.MapPath(@"~/App_Data/gabriels.cert.pfx");               
                X509Certificate2 SigningCert = new X509Certificate2(CertPath, "irina");                 
                // Add base 64 encoded SAML Response to form for POST
                String NameID = Convert.ToString(curLoginUser.IdAppUser);
                
                //should we load issuer data from db by curLoginUser - maybe later

                string samlResponse = SAML20Assertion.CreateSAML20Response("http://dashboard2.warburgrealty.com",
                    5,
                    "https://www.docusign.com",
                    NameID,
                    "https://account.DSW004886.docusignhq.com/saml2/login",
                    SAMLAttributes,
                    SigningCert);


               string samlRelay = Session["RelayState"].ToString();

               //what is SP URL redirect value? or all our requests are first go through identity validation?
               
               SAMLResponse.Value = samlResponse;
                RelayState.Value = samlRelay;
                IdPFormRedirect.Action = samlRelay;

                HtmlGenericControl body = (HtmlGenericControl)this.Page.FindControl("bodySSO");
                if (body != null)
                {
                    body.Attributes.Add("onload", "document.forms.IdPFormRedirect.submit();");
                }
                Session["SamlRelay"] = null;
               Session["SAMLRequest"] = null;
            }


        }
      
       
    }
}