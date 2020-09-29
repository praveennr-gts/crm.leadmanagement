using Gabriels.CRM.LeadManagement;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using LeadManagement.Utilities;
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
		private const string SendLoginFromEmailNotification = "SendLoginFromEmailNotification";
		private const string LoginFromEmail = "LoginFromEmail";
		private const string RegisterUser = "RegisterUser";
		private const string ForgotPassword = "ForgotPassword";
		private const string CheckIfUserIsLoggedIn = "CheckIfUserIsLoggedIn";

		public IAccountBL AccountBL { get; set; }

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

				case SendLoginFromEmailNotification:
					{
						var email = ActionParameters.GetString("email")?.ToLower().Trim();

						var user = await AccountBL.GetApplicationUserInfoByEmailAsync(email);

						bool notificationSent = false;
						if (user != null)
						{
							var renderData = new Dictionary<string, object>
											{
												{"name", $"{user.FirstName} {user.LastName}"},
												{"velocity", user.Website.VelocityWebsiteUrl},
												{"url", AccountBL.GetLoginFromEmailUrl(user)},
											};

							var notificationData = LeadManagementHelper.Serialize(renderData);
							notificationSent = NotificationController.AddEmailNotification((int)NotificationType.LoginFromEmailNotification, null, user.CurrentContext.IdAppUserContext, notificationData);
						}
						return new ProcessActionResult
						{
							Status = notificationSent,
							Message = notificationSent
								? "Message has been sent!"
								: user != null ? "Message cannot be sent at this time. Please contact tech support!": "User email was not found!"
						};
					}

				case LoginFromEmail:
					{
						var token = ActionParameters.GetString("token");

						if (AccountBL.IsValidLoginFromEmailToken(token))
						{
							var authToken = AccountBL.GetAuthenticationTokenFromLoginFromEmailToken(token);

							await AuthenticationManager.SetLoginUserByTokenAsync(authToken);

							HttpContext.Current.Response.Redirect(AuthenticationManager.DefaultLandingPage, true);
						}
						else
						{
							await RenderPageAsync(HttpContext.Current, new Dictionary<string, object> { { "error", "Invalid token received" } }, ViewName.Dashboard);
						}
						return null;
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