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
        private const string Logout = "Logout";
        private const string Login = "Login";
        private const string SignUp = "Signup";
        private const string RegisterUser = "RegisterUser";
        private const string ForgotPassword = "ForgotPassword";

        /// <inheritdoc />
        public override async Task<ProcessActionResult> GetActionResult(string action)
        {
            var result = false;
            var token = string.Empty;
            var message = string.Empty;
            var id = string.Empty;

            switch (action)
            {
                case Logout:
                {
                    AuthenticationManager.SignOutCurrentUser();
                    token = string.Empty;
                    result = true;
                    break;
                }

                case Login:

                    try
                    {
                        var emailUser = ActionParameters.GetString("email")?.ToLower().Trim();
                        var password = ActionParameters.GetString("password")?.Trim();
                        var user = await AuthenticationManager.SetLoginUserByUsernameAndPasswordAsync(
                            emailUser, password);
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

                case SignUp:
                {
                    //TODO: confirm that this is not used anywhere
                    var signUpStatus = AuthenticationManager.SignUpAppUser(ActionParameters);
                    result = signUpStatus.Key > -1;
                    message = signUpStatus.Value;
                    break;
                }

                case RegisterUser:
                {
                    var registerStatus = AuthenticationManager.RegisterAppUser(ActionParameters);
                    result = registerStatus.Key > -1;
                    id = Convert.ToString(registerStatus.Key);
                    message = registerStatus.Value;
                    break;
                }

                case ForgotPassword:
                {
                    var found = await AuthenticationManager.ResetPasswordByEmail(ActionParameters);
                    result = found.Key;
                    message = found.Value;
                    break;
                }

                default:
                {
                    throw new Exception($"Action implementation is missing for {action}.");
                }
            }

            return new ProcessActionResult
            {
                Status = result,
                Data = new
                {
                    id = id,
                    token = token
                },
                Message = message
            };
        }
    }
}