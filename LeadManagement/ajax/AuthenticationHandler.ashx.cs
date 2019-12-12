using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.ajax
{
    /// <summary>
    /// Summary description for AuthenticationHandler
    /// </summary>
    public class AuthenticationHandler : AjaxHandler
    {
        /// <inheritdoc />
        public override async Task<ProcessActionResult> GetActionResult(string action)
        {
            var result = false;
            var token = string.Empty;
            var message = string.Empty;
            var id = string.Empty;

            switch (action)
            {
                case "Logout":
                {
                    AuthenticationManager.SignOutCurrentUser();
                    token = string.Empty;
                    result = true;
                    break;
                }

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

            return new ProcessActionResult
            {
                Status = result,
                Data = new
                {
                    id = id,
                    success = "true",
                    token = string.Empty,
                    message = string.Empty
                }
            };

            //Response.Write($"{{ \"id\" : \"{id}\", \"success\" : {((result) ? "true" : "false")}, \"token\" : \"{token}\", \"message\" : \"{message}\" }}");
        }
    }
}