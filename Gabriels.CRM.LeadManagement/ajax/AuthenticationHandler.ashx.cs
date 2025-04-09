using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Account.AdminTool;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Users;
using Gabriels.CRM.Common.ContextDataProvider;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.Utilities;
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
		private const string DataLinkNotCompleted = "DataLinkNotCompleted";
		private const string EmailConfirmed = "EmailConfirmed";
		private const string NewEmailConfirmed = "NewEmailConfirmed";
		private const string CheckIfUserEmailIsAvailable = "CheckIfUserEmailIsAvailable";
		private const string CreateAgentFromMarketingEmail = "CreateAgentFromMarketingEmail";

		public IAccountBL AccountBL { get; set; }
		public IAdminToolBL AdminToolBL { get; set; }
		public IUserBL UserBL { get; set; }
		public IDynamicDataProviderFactory DynamicDataProviderFactory { get; set; }

		public override async Task<ProcessActionResult> GetActionResult(string action)
		{
			switch (action)
			{
				case Logout:
				{
					AuthenticationManager.SignOutCurrentUser();

					return new ProcessActionResult { Status = true };
				}

				case Login:
				{
					var emailUser = ActionParameters.GetString("email")?.ToLower().Trim();
					if (!await AccountBL.CheckIfUserEmailIsAvailableAsync(emailUser))
					{
						return new ProcessActionResult
						{
							Status = false, Message = "User email doesn't exist"
						};
					}

					var user = await AuthenticationManager.SetLoginUserByUsernameAndPasswordAsync(
						emailUser, ActionParameters.GetString("password")?.Trim());

					return new ProcessActionResult
					{
						Status = user != null,
						Data = user != null
							? new { token = user.Token, velocityWebsiteUrl = user.Website.VelocityWebsiteUrl }
							: null,
						Message = user != null ? string.Empty : "Wrong Password"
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
							{ "name", $"{user.FirstName} {user.LastName}" },
							{ "velocity", user.Website.VelocityWebsiteUrl },
							{ "url", AccountBL.GetLoginFromEmailUrl(user) },
						};

						var notificationData = LeadManagementHelper.Serialize(renderData);
						notificationSent = NotificationController.AddEmailNotification(
							(int)NotificationType.LoginFromEmailNotification, null,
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
					var token = (HttpContext.Current.Request.Params["token"] ?? string.Empty).Trim();
					var page = (HttpContext.Current.Request.Params["redirectPage"] ?? string.Empty).Trim();
					var authToken = "";
					var redirectPage = AuthenticationManager.DefaultLandingPage;

					if (!string.IsNullOrEmpty(page))
					{
						authToken = await AccountBL.GetAuthTokenFromEmailTokenAsync(token);
						redirectPage = "/" + page;
					}
					else
					{
						try
						{
							if (AccountBL.IsExpiredAuthTokenFromLoginEmail(token))
							{
								authToken = AccountBL.GetAuthTokenFromEncryptedToken(token);
							}
							else
							{
								await RenderPageAsync(HttpContext.Current, new Dictionary<string, object>
									{ { "error", "Expired token received" } }, ViewName.Error);
							}
						}
						catch (Exception ex)
						{
							ExceptionLogger.LogException(new CRMException($"Invalid [Token] {token}", ex));
							await RenderPageAsync(HttpContext.Current, new Dictionary<string, object>
								{ { "error", "Invalid token received" } }, ViewName.Error);
							return null;
						}

					}

					if (!string.IsNullOrEmpty(authToken))
					{
						await AuthenticationManager.SetLoginUserByTokenAsync(authToken);
						HttpContext.Current.Response.Redirect(redirectPage, true);
					}
					return null;
				}

				case CheckIfUserIsLoggedIn:
				{
					HttpContext.Current.Response.StatusCode = AuthenticationManager.CurrentUser != null
						? (int)HttpStatusCode.OK
						: (int)HttpStatusCode.Unauthorized;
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

				case SendForgotPasswordNotification:
				{
					var email = ActionParameters.GetString("email").Trim().ToLower();
					var useVelocityURL = ActionParameters.GetBoolOrNull("usevelocityurl") ?? false;
					var requestHostUrl = useVelocityURL ? "" : HttpContext.Current.Request.Url.Host;
					var wasNotificationSend = await AccountBL.SendForgotPasswordNotificationAsync(
						requestHostUrl, email);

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

					var tokenStatus = await AccountBL.IsValidLinkFromEmailResetTokenAsync(resetPasswordToken);
					if (tokenStatus == ResetTokenStatus.Active)
					{
						var email = await AccountBL.GetEmailFromResetTokenAsync(resetPasswordToken);
						HttpContext.Current.Response.Redirect(
							$"{AuthenticationManager.DefaultResetPasswordPage}/{resetPasswordToken}/{email}", true);
						return null;
					}

					// if token was not found (active, invalid or expired), try the encoding hack
					else if (tokenStatus == ResetTokenStatus.Invalid &&
					         resetPasswordToken.Contains("/") && !resetPasswordToken.Contains("//"))
					{
						// hack for correcting the single-slash that was encoded from two slashes
						var replacedToken = resetPasswordToken.Replace("/", "//");
						var replacedTokenStatus = await AccountBL.IsValidLinkFromEmailResetTokenAsync(replacedToken);

						//token was found correctly, after the hack
						if (replacedTokenStatus == ResetTokenStatus.Active)
						{
							var email = await AccountBL.GetEmailFromResetTokenAsync(replacedToken);
							HttpContext.Current.Response.Redirect(
								$"{AuthenticationManager.DefaultResetPasswordPage}/{replacedToken}/{email}",
								true);
							return null;
						}
						else
						{
							// save the hack's token value to the initial toke value (which was not found, either way)
							tokenStatus = replacedTokenStatus;
						}
					}

					// at this point, tokenStatus is either
					// 1. Expired or Used, from normal validation, or
					// 2. Expired/Used/Invalid from hack validation
					await RenderPageAsync(HttpContext.Current, new Dictionary<string, object>
					{
						{
							"TokenStatus",
							tokenStatus == ResetTokenStatus.Expired
								? "Expired"
								: tokenStatus == ResetTokenStatus.Used
									? "Used"
									: "Invalid"
						},
						{ "error", tokenStatus.GetEnumDescription() }
					}, ViewName.Error);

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

					var tokenStatus = await AccountBL.IsValidLinkFromEmailResetTokenAsync(resetPasswordToken);
					if (tokenStatus != ResetTokenStatus.Active)
					{
						return new ProcessActionResult
						{
							Status = false,
							Data = new
							{
								TokenStatus = tokenStatus == ResetTokenStatus.Expired
									? new { TokenStatus = "Expired" }
									: tokenStatus == ResetTokenStatus.Used
										? new { TokenStatus = "Used" }
										: new { TokenStatus = "Invalid" }
							},
							Message = tokenStatus.GetEnumDescription()
						};
					}

					var wasNewPasswordUpdated = await AccountBL.UpdateApplicationUserAsync(email, password);
					if (!wasNewPasswordUpdated)
					{
						return new ProcessActionResult
						{
							Status = false,
							Data = null,
							Message = "Password was not reset. Please contact support."
						};
					}

					var authToken = AccountBL.GetAuthTokenFromEncryptedToken(resetPasswordToken);
					var applicationUser = await AuthenticationManager.SetLoginUserByTokenAsync(authToken);

					return new ProcessActionResult
					{
						Status = applicationUser != null,
						Data = applicationUser != null
							? new
							{
								token = applicationUser.Token,
								velocityWebsiteUrl = applicationUser.Website.VelocityWebsiteUrl
							}
							: null
					};
				}

				case DataLinkNotCompleted:
				{
					var token = (HttpContext.Current.Request.Params["token"] ?? string.Empty).Trim();

					var idAppUser = AccountBL.GetIdAppUserFromEncryptedToken(token);
					if (idAppUser == null)
					{
						await RenderPageAsync(HttpContext.Current, new Dictionary<string, object>
							{ { "error", "Couldn't get IdAppUser based on token." } }, ViewName.Error);
						return null;
					}

					var authToken = AccountBL.GetAuthTokenFromEncryptedToken(token);
					var user = await AuthenticationManager.SetLoginUserByTokenAsync(authToken);
					if (user == null)
					{
						await RenderPageAsync(HttpContext.Current, new Dictionary<string, object>
							{ { "error", "Couldn't login user based on the token provided." } }, ViewName.Error);
						return null;
					}

					if (user.IdAppUser > 0 && !user.IsDataLinkCompleted)
					{
						await AccountBL.CloseDataLinkModal(user.IdAppUser, false);
						await AccountBL.SendEmailConfirmationNotification(user);
					}

					HttpContext.Current.Response.Redirect($"{AuthenticationManager.DefaultLandingPage}", true);

					return null;
				}

				case EmailConfirmed:
				{
					var token = (HttpContext.Current.Request.Params["token"] ?? string.Empty).Trim();

					var idAppUser = AccountBL.GetIdAppUserFromEncryptedToken(token);
					if (idAppUser == null)
					{
						await RenderPageAsync(HttpContext.Current, new Dictionary<string, object>
							{ { "error", "Couldn't get IdAppUser based on token." } }, ViewName.Error);
						return null;
					}

					var authToken = AccountBL.GetAuthTokenFromEncryptedToken(token);
					var user = await AuthenticationManager.SetLoginUserByTokenAsync(authToken);
					if (user == null)
					{
						await RenderPageAsync(HttpContext.Current, new Dictionary<string, object>
							{ { "error", "Couldn't login user based on token." } }, ViewName.Error);
						return null;
					}

					if (!user.IsDataLinkCompleted)
					{
						var actionResult = await CompleteDataLinkActionResult(user);
						if (!actionResult.Status)
						{
							await RenderPageAsync(HttpContext.Current, new Dictionary<string, object>
								{ { "error", actionResult.Message } }, ViewName.Dashboard);
						}
					}

					HttpContext.Current.Response.Redirect(
						$"{AuthenticationManager.DefaultEmailConfirmationPage}", true);

					return null;
				}

				case NewEmailConfirmed:
				{
					var token = (HttpContext.Current.Request.Params["token"] ?? string.Empty).Trim();

					var idAppUser = AccountBL.GetIdAppUserFromEncryptedToken(token);
					if (idAppUser == null)
					{
						await RenderPageAsync(HttpContext.Current, new Dictionary<string, object>
							{ { "error", "Couldn't get IdAppUser based on token." } }, ViewName.Error);
						return null;
					}

					var authToken = AccountBL.GetAuthTokenFromEncryptedToken(token);
					var user = await AuthenticationManager.SetLoginUserByTokenAsync(authToken);
					if (user == null)
					{
						await RenderPageAsync(HttpContext.Current, new Dictionary<string, object>
							{ { "error", "Couldn't login user based on token." } }, ViewName.Error);
						return null;
					}

					await UserBL.MarkPrimaryEmailAsVerified(user.CurrentContext.IdAppUserContext);
					HttpContext.Current.Response.Redirect(
						$"{AuthenticationManager.DefaultEmailConfirmationPage}", true);

					return null;
				}

				case CheckIfUserEmailIsAvailable:
				{
					return new ProcessActionResult
					{
						Status = await AccountBL.CheckIfUserEmailIsAvailableAsync(
							ActionParameters.GetString("email")?.ToLower().Trim())
					};
				}

				case CreateAgentFromMarketingEmail:
				{
					var page = (HttpContext.Current.Request.Params["redirectPage"] ?? string.Empty).Trim();
					var redirectPage = string.IsNullOrEmpty(page)
						? AuthenticationManager.DefaultLandingPage
						: $"/{page}";


					var token = (HttpContext.Current.Request.Params["token"] ?? string.Empty).Trim();
					if (await AccountBL.IsValidLinkFromMarketingEmailAsync(token))
					{
						var email = await AccountBL.GetEmailFromMarketingEmailLinkAsync(token);
						if (string.IsNullOrWhiteSpace(email))
						{
							await RenderPageAsync(HttpContext.Current, new Dictionary<string, object>
								{ { "error", "No valid email found in this marketing link. Please contact support." } }, ViewName.Error);
							return null;
						}

						if (!await AccountBL.CreateNewAgentFromMarketingEmailLinkAsync(email, token))
						{
							await RenderPageAsync(HttpContext.Current, new Dictionary<string, object>
								{ { "error", "There was an error creating the agent from this marketing link. Please contact support." } }, ViewName.Error);
							return null;
						}
						else
						{
							await TryLoginNewAgentAsync(email, redirectPage);
						}
					}

					await RenderPageAsync(HttpContext.Current, new Dictionary<string, object>
						{ { "error", "You accessed an invalid or expired marketing link. Please contact support." } }, ViewName.Error);
					return null;
				}

				default:
				{
					throw new Exception($"Action implementation is missing for {action}.");
				}
			}
		}

		#region Agent - Create New Agent from Marketing Email Link

		private async Task TryLoginNewAgentAsync(string emailFromMarketingLink, string redirectPage)
		{
			var authenticationToken = await AccountBL.GetNewAgentFromMarketingEmailLinkAsync(emailFromMarketingLink);
			var counter = 0;

			while (string.IsNullOrWhiteSpace(authenticationToken) && counter <= 10)
			{
				await Task.Delay(2500);
				counter++;
				authenticationToken = await AccountBL.GetNewAgentFromMarketingEmailLinkAsync(emailFromMarketingLink);
			}

			if (!string.IsNullOrWhiteSpace(authenticationToken))
			{
				await AuthenticationManager.SetLoginUserByTokenAsync(authenticationToken);
				HttpContext.Current.Response.Redirect(string.IsNullOrWhiteSpace(redirectPage)
					? AuthenticationManager.DefaultLandingPage
					: redirectPage, true);
			}
			else
			{
				await RenderPageAsync(HttpContext.Current, new Dictionary<string, object>
					{ { "error", "Invalid token received" } }, ViewName.Error);
			}
		}

		#endregion Agent - Create New Agent from Marketing Email Link

		#region Agent - Data Link

		private async Task<ProcessActionResult> CompleteDataLinkActionResult(ApplicationUser currentUser)
		{
			try
			{
				var user = await AdminToolBL.TryGetUserFromAffinityAsync(
					LeadManagementHelper.AdminAPIUrl, currentUser.Email);

				if (user == null)
				{
					var newUser = await AdminToolBL.CreateUserInAffinityAsync(
						LeadManagementHelper.AdminAPIUrl, currentUser);

					if (newUser == null)
					{
						throw new Exception("User was not created successfully in Affinity.");
					}

					// update current user with Affinity data
					await AccountBL.UpdateDataLinkForRegisteredUser(currentUser.IdAppUser, newUser.IdAgent,
						newUser.IdAccountGroup, newUser.IdAccount);
				}
				else
				{
					// update current user with Affinity data
					await AccountBL.UpdateDataLinkForRegisteredUser(currentUser.IdAppUser, user.IdAgent,
						user.IdAccountGroup, user.IdAccount);
				}

				DynamicDataProviderFactory.CookieDataProvider.UpdateProfileDateTime = DateTime.Now;
				DynamicDataProviderFactory.HttpDataProvider.ForceUserProfileReload = true;

				return new ProcessActionResult
				{
					Status = true,
					Message = "Data Link was completed successfully!"
				};
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"Could not complete data link for {currentUser.Email}.", ex));
				return new ProcessActionResult
				{
					Status = false,
					Message = "Data Link was not completed successfully. " +
					          "Please try again and if the problem persists contact tech support!"
				};
			}
		}

		#endregion Agent - Data Link
	}
}
