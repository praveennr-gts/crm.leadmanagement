using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Users;
using Gabriels.CRM.LeadManagement;
using LeadManagement.Utilities;
using System;
using System.Collections.Generic;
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
		private const string SendLoginFromEmailNotification = "SendLoginFromEmailNotification";
		private const string LoginFromEmail = "LoginFromEmail";
		private const string RegisterUser = "RegisterUser";
		private const string CheckIfUserIsLoggedIn = "CheckIfUserIsLoggedIn";
		private const string SendForgotPasswordNotification = "SendForgotPasswordNotification";
		private const string ViewResetPasswordPage = "ViewResetPasswordPage";
		private const string UpdatePasswordFromResetPage = "UpdatePasswordFromResetPage";
		private const string EmailConfirmed = "EmailConfirmed";
		private const string NewEmailConfirmed = "NewEmailConfirmed";

		public IAccountBL AccountBL { get; set; }
		public IUserBL UserBL { get; set; }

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
						Data = user != null
							? new {token = user.Token, velocityWebsiteUrl = user.Website.VelocityWebsiteUrl}
							: null
					};
				}

				case SendLoginFromEmailNotification:
				{
					var email = ActionParameters.GetString("email")?.ToLower().Trim();
					var user = await AccountBL.GetApplicationUserInfoByEmailAsync(email);
					var notificationSent = false;

					if (user != null)
					{
						var renderData = new Dictionary<string, object>
						{
							{"name", $"{user.FirstName} {user.LastName}"},
							{"velocity", user.Website.VelocityWebsiteUrl},
							{"url", AccountBL.GetLoginFromEmailUrl(user)},
						};

						var notificationData = LeadManagementHelper.Serialize(renderData);
						notificationSent = NotificationController.AddEmailNotification(
							(int) NotificationType.LoginFromEmailNotification, null,
							user.CurrentContext.IdAppUserContext, notificationData);
					}

					return new ProcessActionResult
					{
						Status = notificationSent,
						Message = notificationSent
							? "Message has been sent!"
							: user != null
								? "Message cannot be sent at this time. Please contact tech support!"
								: "User email was not found!"
					};
				}

				case LoginFromEmail:
				{
					var token = ActionParameters.GetString("token");

					if (AccountBL.IsValidLoginFromEmailToken(token))
					{
						var authToken = AccountBL.GetAuthenticationTokenFromEncryptedToken(token);
						await AuthenticationManager.SetLoginUserByTokenAsync(authToken);
						HttpContext.Current.Response.Redirect(AuthenticationManager.DefaultLandingPage, true);
					}
					else
					{
						await RenderPageAsync(HttpContext.Current,
							new Dictionary<string, object> {{"error", "Invalid token received"}}, ViewName.Dashboard);
					}

					return null;
				}

				case CheckIfUserIsLoggedIn:
				{
					HttpContext.Current.Response.StatusCode = AuthenticationManager.CurrentUser != null
						? (int) HttpStatusCode.OK
						: (int) HttpStatusCode.Unauthorized;
					HttpContext.Current.Response.End();
					return null;
				}

				case RegisterUser:
				{
					var registerStatus = AuthenticationManager.RegisterAppUser(ActionParameters);

					return new ProcessActionResult
					{
						Status = registerStatus.Key > -1,
						Data = new {id = registerStatus.Key},
						Message = registerStatus.Value
					};
				}

				case SendForgotPasswordNotification:
				{
					var email = ActionParameters.GetString("email").Trim().ToLower();
					var requestHostUrl = HttpContext.Current.Request.Url.Host;
					var wasNotificationSend = await AccountBL.SendForgotPasswordNotificationAsync(requestHostUrl,
						email);

					return new ProcessActionResult
					{
						Status = wasNotificationSend.Key,
						Message = wasNotificationSend.Value
					};
				}

				case ViewResetPasswordPage:
				{
					var resetPasswordToken = HttpContext.Current.Request.RawUrl.Contains("/reset_password_from_email/")
						? HttpContext.Current.Request.RawUrl.Replace("/reset_password_from_email/", string.Empty)
						: string.Empty;

					if (await AccountBL.IsValidLinkFromEmailAsync(resetPasswordToken))
					{
						var email = await AccountBL.GetEmailFromResetLinkAsync(resetPasswordToken);
						HttpContext.Current.Response.Redirect(
							$"{AuthenticationManager.DefaultResetPasswordPage}/{resetPasswordToken}/{email}", true);
					}
					else
					{
						// hack for correcting the single-slash that was encoded from two slashes
						var replacedToken = resetPasswordToken.Replace("/", "//");
						if (resetPasswordToken.Contains("/") && !resetPasswordToken.Contains("//") &&
						    await AccountBL.IsValidLinkFromEmailAsync(replacedToken))
						{
							var email = await AccountBL.GetEmailFromResetLinkAsync(replacedToken);
							HttpContext.Current.Response.Redirect(
								$"{AuthenticationManager.DefaultResetPasswordPage}/{replacedToken}/{email}",
								true);
						}
						else
						{
							await RenderPageAsync(HttpContext.Current, new Dictionary<string, object>
								{{"error", "Invalid/expired reset link."}}, ViewName.Error);
						}
					}

					return null;
				}

				case UpdatePasswordFromResetPage:
				{
					var email = ActionParameters.GetString("email").Trim().ToLower();
					var password = ActionParameters.GetString("password");
					var resetPasswordToken = ActionParameters.GetString("resetPasswordToken").Trim();

					if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) ||
					    string.IsNullOrWhiteSpace(resetPasswordToken))
					{
						return new ProcessActionResult
						{
							Status = false,
							Data = null,
							Message = "Please complete all fields."
						};
					}

					if (!await AccountBL.IsValidLinkFromEmailAsync(resetPasswordToken))
					{
						return new ProcessActionResult
						{
							Status = false,
							Data = null,
							Message = "Invalid/expired reset link."
						};
					}

					var wasNewPasswordUpdated = await AccountBL.UpdateApplicationUserAsync(email, password);
					if (!wasNewPasswordUpdated)
					{
						return new ProcessActionResult
						{
							Status = false,
							Data = null,
							Message = "Invalid token received"
						};
					}

					var authToken = AccountBL.GetAuthenticationTokenFromEncryptedToken(resetPasswordToken);
					var applicationUser = await AuthenticationManager.SetLoginUserByTokenAsync(authToken);

					return new ProcessActionResult
					{
						Status = applicationUser != null,
						Data = applicationUser == null
							? null
							: new
							{
								token = applicationUser.Token,
								velocityWebsiteUrl = applicationUser.Website.VelocityWebsiteUrl
							}
					};
				}

				case EmailConfirmed:
					{
						var token = (HttpContext.Current.Request.Params["token"] ?? string.Empty).Trim();
						if (!await AccountBL.IsValidLinkFromEmailAsync(token))
						{
							await RenderPageAsync(HttpContext.Current,
								new Dictionary<string, object> { { "error", "Invalid token received." } }, ViewName.Error);
							return null;
						}
						
						var idAppUser = AccountBL.GetIdAppUserFromEncryptedToken(token);
						if (idAppUser == null)
						{
							await RenderPageAsync(HttpContext.Current,
								new Dictionary<string, object> { { "error", "Couldn't get IdAppUser based on token." } }, ViewName.Error);
							return null;
						}

						var packageType = (HttpContext.Current.Request.Params["packageType"] ?? "Free").Trim();

						var appUserIsActive = await UserBL.CheckAppUserIsActive((int)idAppUser);
						if (!appUserIsActive)
						{
							var userActivated = await UserBL.SetCityHomesUserActiveAsync((int)idAppUser, packageType);
							if (!userActivated)
							{
								await RenderPageAsync(HttpContext.Current,
									new Dictionary<string, object> { { "error", "User couldn't be set as active." } }, ViewName.Error);
								return null;
							}
						}

						var authToken = AccountBL.GetAuthenticationTokenFromEncryptedToken(token);
						var user = await AuthenticationManager.SetLoginUserByTokenAsync(authToken);
						if (user == null)
						{
							await RenderPageAsync(HttpContext.Current,
								new Dictionary<string, object> { { "error", "Couldn't login user based on token." } }, ViewName.Error);
							return null;
						}

						if (appUserIsActive)
						{
							HttpContext.Current.Response.Redirect(
								$"{AuthenticationManager.DefaultEmailAlreadyConfirmedPage}", true);
							return null;
						}

						HttpContext.Current.Response.Redirect(
							$"{AuthenticationManager.DefaultEmailConfirmationPage}{packageType}", true);

						return null;
					}


				case NewEmailConfirmed:
				{
					var token = (HttpContext.Current.Request.Params["token"] ?? string.Empty).Trim();

					var idAppUser = AccountBL.GetIdAppUserFromEncryptedToken(token);
					if (idAppUser == null)
					{
						await RenderPageAsync(HttpContext.Current, new Dictionary<string, object>
							{{"error", "Couldn't get IdAppUser based on token."}}, ViewName.Error);
						return null;
					}

					var authToken = AccountBL.GetAuthenticationTokenFromEncryptedToken(token);
					var user = await AuthenticationManager.SetLoginUserByTokenAsync(authToken);
					if (user == null)
					{
						await RenderPageAsync(HttpContext.Current, new Dictionary<string, object>
							{{"error", "Couldn't login user based on token."}}, ViewName.Error);
						return null;
					}

					if (!user.IsEmailSESVerfied)
					{
						var verified = await UserBL.MarkPrimaryEmailAsVerified(user.CurrentContext.IdAppUserContext);
						if (!verified)
						{
							await RenderPageAsync(HttpContext.Current, new Dictionary<string, object>
								{{"error","Email was not verified!"}}, ViewName.Dashboard);
						}
					}

					HttpContext.Current.Response.Redirect($"{AuthenticationManager.DefaultEmailConfirmationPage}",
						true);

					return null;
				}

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}
	}
}
