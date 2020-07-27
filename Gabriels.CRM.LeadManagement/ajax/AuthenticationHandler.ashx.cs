using Gabriels.CRM.LeadManagement;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using AuthenticationManager = Gabriels.CRM.LeadManagement.AuthenticationManager;

namespace LeadManagement.ajax
{
	/// <summary>
	/// Summary description for AuthenticationHandler
	/// </summary>
	public class AuthenticationHandler : AjaxHandler
	{
		private const string Logout = "Logout";
		private const string Login = "Login";
		private const string RegisterUser = "RegisterUser";
		private const string ForgotPassword = "ForgotPassword";
		private const string CheckIfUserIsLoggedIn = "CheckIfUserIsLoggedIn";
		/// <inheritdoc />
		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case Logout:
					{
						AuthenticationManager.SignOutCurrentUser();

						return new ProcessActionResult
						{
							Status = true
						};
					}

				case Login:
					{
						var emailUser = ActionParameters.GetString("email")?.ToLower().Trim();
						var password = ActionParameters.GetString("password")?.Trim();
						var user = await AuthenticationManager.SetLoginUserByUsernameAndPasswordAsync(
							emailUser, password);

						return new ProcessActionResult
						{
							Status = user != null,
							Data = user != null ? new { token = user.Token, velocityWebsiteUrl = user.Website.VelocityWebsiteUrl } : null
						};
					}

				case CheckIfUserIsLoggedIn:
					{
						HttpContext.Current.Response.StatusCode = AuthenticationManager.CurrentUser != null ? (int)HttpStatusCode.OK : (int)HttpStatusCode.ProxyAuthenticationRequired;
						HttpContext.Current.Response.End();
						return null;
					}

				case RegisterUser:
					{
						var registerStatus = AuthenticationManager.RegisterAppUser(ActionParameters);

						return new ProcessActionResult
						{
							Status = registerStatus.Key > -1,
							Data = new { id = registerStatus.Key },
							Message = registerStatus.Value
						};
					}

				case ForgotPassword:
					{
						var found = await AuthenticationManager.ResetPasswordByEmail(ActionParameters);

						return new ProcessActionResult
						{
							Status = found.Key,
							Message = found.Value
						};
					}

				default:
					{
						throw new Exception($"Action implementation is missing for {action}.");
					}
			}
		}
	}
}