using System;
using System.Collections.Generic;
using System.Web.UI;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Includes.ajax
{
    public class auth : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
			RegisterAsyncTask(new PageAsyncTask(async cancellationToken =>
			{
				bool result = false;
				string token = "";
				string message = "";
				string id = "";

				switch (Action)
				{
					case PageAction.Logout:

						AuthenticationManager.SignOutCurrentUser();
						token = "";
						result = true;
						break;

					case PageAction.Login:

						try
						{
							var emailUser = ActionParameters.GetString("email") == null ? null : ActionParameters.GetString("email").ToLower().Trim();
							var password = ActionParameters.GetString("password") == null ? null : ActionParameters.GetString("password").Trim();

							var user = await AuthenticationManager.SetLoginUserByUsernameAndPasswordAsync(emailUser, password);
							if (user != null)
							{
								token = user.Token;
								result = true;
							}
						}
						catch (Exception)
						{
							//handle the error?
						}
						break;

					case PageAction.Signup:
						KeyValuePair<int, string> signupStatus = AuthenticationManager.SignUpAppUser(ActionParameters);
						result = (signupStatus.Key > -1);
						message = signupStatus.Value;
						break;

					case PageAction.RegisterUser:
						KeyValuePair<int, string> registerStatus = AuthenticationManager.RegisterAppUser(ActionParameters);
						result = (registerStatus.Key > -1);
						id = Convert.ToString(registerStatus.Key);
						message = registerStatus.Value;
						break;

					case PageAction.ForgotPassword:
						KeyValuePair<bool, string> found = await AuthenticationManager.ResetPasswordByEmail(ActionParameters);
						result = found.Key;
						message = found.Value;
						break;
				}

				Response.Write(string.Format("{{ \"id\" : \"{0}\", \"success\" : {1}, \"token\" : \"{2}\", \"message\" : \"{3}\" }}", id, (result) ? "true" : "false", token, message));
			}));
        }
    }
}