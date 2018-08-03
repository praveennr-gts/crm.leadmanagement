using System;
using System.Web.UI;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement
{
    public class Impersonate : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
			RegisterAsyncTask(new PageAsyncTask(async cancellationToken =>
			{
				try
				{
					// sign out the current user / if any
					AuthenticationManager.SignOutCurrentUser();

					// try to authenticate as the user passed in
					await AuthenticationManager.SetLoginUserByTokenAsync(Request.QueryString["token"]);
				}
				catch (Exception)
				{
					// TODO: login failed authentication attempt using impersonate token
				}

				Response.Redirect(AuthenticationManager.DefaultLandingPage);
			}));
        }
    }
}