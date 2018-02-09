using System;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement
{
    public class Impersonate : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
	        try
	        {
				// sign out the current user / if any
				AuthenticationManager.SignOutCurrentUser();

				// try to authenticate as the user passed in
		        AuthenticationManager.SetLoginUser(new ActionParams(), Request.QueryString["token"]);
			}
	        catch (Exception)
	        {
		        //handle the error?
	        }

	        Response.Redirect(AuthenticationManager.DefaultLoginPage);
        }
    }
}