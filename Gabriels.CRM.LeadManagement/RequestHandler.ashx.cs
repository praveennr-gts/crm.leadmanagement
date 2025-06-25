using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Saml;
using Gabriels.CRM.BusinessLayer.Views.Validators;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadManagement;
using LeadManagement.Base;
using LeadManagement.Utilities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;

namespace LeadManagement
{
	/// <summary>
	/// Summary description for RequestHandler
	/// </summary>
	public class RequestHandler : BaseHttpTaskAsyncHandler, IReadOnlySessionState
	{
		public IConfigurationBL ConfigurationBL { get; set; }

		public IViewValidatorFactory ViewValidatorFactory { get; set; }

		public IIdentityProviderBL IdentityProviderBL { get; set; }

		public IAccountUrlBL AccountUrlBL { get; set; }

		private const string HeaderXVelocityLoginPingURL = "X-Velocity-Login-Ping-URL";
		private const string HeaderXVelocityLoginAuthenticateURL = "X-Velocity-Login-Authenticate-URL";
		private const string HeaderXVelocityLogoutURL = "X-Velocity-Logout-URL";
        
		/// <summary>
		/// When overridden in a derived class, provides code that handles an asynchronous task.
		/// </summary>
		/// <returns>The asynchronous task.</returns>
		/// <param name="context">The HTTP context.</param>
		public override async Task ProcessRequestAsync(HttpContext context)
		{
			await base.ProcessRequestAsync(context);

			var currentSiteSettings = await WebsiteSettingsBL.GetWebsiteSettingsAsync();

			var curLoginUser = AuthenticationManager.CurrentUser;

			var template = "";
			var configuration = "";
			var view = context.Request["view"]?.ToLower();

			if (!string.IsNullOrEmpty(view))
			{
				var config = new Dictionary<string, object>
				{
					{"view", (view + "View").ToLower()}
				};

				var temp = new List<string>();
				if (!string.IsNullOrEmpty(context.Request["action"]))
				{
					temp.Add("action=" + context.Request["action"]);
				}
				if (!string.IsNullOrEmpty(context.Request["referer"]))
				{
					temp.Add("referer=" + context.Request["referer"]);
				}
				var qs = string.Join("&", temp.ToArray());

				if (curLoginUser == null)
				{
					if (ConfigurationBL.IsConfigurationFeatureEnabled(FeatureFlags.EnableIdentityProviderRedirect,
						    GetCurrentConfiguration(currentSiteSettings.Configuration))
					    && config["view"].ToString() != "homeview"
					    && config["view"].ToString() != "privacypolicyview"
					    && config["view"].ToString() != "termsandconditionsview")
					{
						var identityProvider = await IdentityProviderBL.GetIdentityProviderInfoByIdWebsiteAsync(currentSiteSettings.IdWebsite);
						if (identityProvider != null && !string.IsNullOrEmpty(identityProvider.SSOHttpRedirectBinding))
						{
							context.Response.Redirect(identityProvider.SSOHttpRedirectBinding);
						}
					}

					if (config["view"].ToString() != "homeview"
					    && config["view"].ToString() != "loginview"
					    && config["view"].ToString() != "signupview"
					    && config["view"].ToString() != "resetpasswordview"
					    && config["view"].ToString() != "privacypolicyview"
					    && config["view"].ToString() != "termsandconditionsview"
					    && config["view"].ToString() != "registercityhomesuserview")
					{
						var redirectUrl = view + (!string.IsNullOrEmpty(context.Request["id"]) ? "/" + context.Request["id"] : "");

						if (context.Request.RawUrl.ToLower().StartsWith("/requesthandler.ashx"))
						{
							redirectUrl = context.Request.RawUrl;
						}
						else
						{

							if (redirectUrl.Equals("CalendarManager/AvailabilityAdminView", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "AdminAvailabilityCalendar";
							}
							else if (redirectUrl.Equals("contactmanager-contacts", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "contactmanager/contacts";
							}
							else if (redirectUrl.Equals("contactmanager-sellers", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "contactmanager/sellers";
							}
							else if (redirectUrl.Equals("contactmanager-renters", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "contactmanager/renters";
							}
							else if (redirectUrl.Equals("contactmanager-buyers", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "contactmanager/buyers";
							}
							else if (redirectUrl.Equals("contactmanager-landlords", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "contactmanager/landlords";
							}
							else if (redirectUrl.Equals("contactManager-newly-added-leads", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "contactmanager/newly-added-leads";
							}
							else if (redirectUrl.Equals("contactmanager-customers", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "contactmanager/customers";
							}
							else if (redirectUrl.Equals("contactmanager-vendors", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "contactmanager/vendors";
							}
							else if (redirectUrl.Equals("contactmanager-myelliman", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "contactmanager/myelliman";
							}
							else if (redirectUrl.Equals("contactmanager-lessors", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "contactmanager/lessors";
							}
							else if (redirectUrl.Equals("contactmanager-lessees", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "contactmanager/lessees";
							}
							else if (redirectUrl.Equals("contactmanager-agents", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "contactmanager/agents";
							}

							else if (redirectUrl.Equals("ProjectManager-AQ", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "AQProjectManager";
							}
							else if (redirectUrl.Equals("ProjectManager-PMP", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "PMPTaskManager";
							}
							else if (redirectUrl.Equals("ProjectManager-AOD", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "AODTaskManager";
							}
							else if (redirectUrl.Equals("ProjectManager-AE", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "AEProjectManager";
							}
							else if (redirectUrl.Equals("ListingManager/AgentListings", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "MyListingManager";
							}
							else if (redirectUrl.Equals("CalendarManager/AODCalendar", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "AODCalendarManager";
							}
							else if (redirectUrl.Equals("ListingManager/SoldListings", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "SoldListingManager";
							}
							else if (redirectUrl.Equals("ListingManager/CompanyListings", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "CompanyListingManager";
							}
							else if (redirectUrl.Equals("ListingManager/MlsListings", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "MlsListingManager";
							}
							else if (redirectUrl.Equals("OfflineListingManager/MyPrivate", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "MyOfflineListingManager";
							}
							else if (redirectUrl.Equals("ListingManager/NotOnMLSCompanyListings", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "NotOnMLSCompanyListings";
							}
							else if (redirectUrl.Equals("ListingManager/CrossMarketingListings", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "CrossMarketingListings";
							}
							else if (redirectUrl.Equals("OfflineListingManager/DBPrivate", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "DBOfflineListingManager";
							}
							else if (redirectUrl.Equals("LeadManager/Transaction", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "TransactionManager";
							}
							else if (redirectUrl.Equals("ProjectManager-PMP/PmpApprovals", StringComparison.CurrentCultureIgnoreCase))
							{
								redirectUrl = "PMPTaskManager";
							}
							else if (Regex.IsMatch(redirectUrl, @"CustomerDetail/([0-9]+)-vendor", RegexOptions.IgnoreCase))
							{
								redirectUrl = redirectUrl.Split('-')[0].Replace("CustomerDetail", "VendorDetail");
							}
                            else if (redirectUrl.Equals("contactmanager-website-inquiry-for-sale", StringComparison.CurrentCultureIgnoreCase))
                            {
                                redirectUrl = "contactmanager/website-inquiry-for-sale";
                            }
                            else if (redirectUrl.Equals("contactmanager-website-inquiry-for-rent", StringComparison.CurrentCultureIgnoreCase))
                            {
                                redirectUrl = "contactmanager/website-inquiry-for-rent";
                            }
                            else if (redirectUrl.Equals("contactmanager-website-inquiry-for-others", StringComparison.CurrentCultureIgnoreCase))
                            {
                                redirectUrl = "contactmanager/website-inquiry-for-others";
                            }
                            else if (redirectUrl.Equals("ContactManager-unassigned-lead", StringComparison.CurrentCultureIgnoreCase))
                            {
                                redirectUrl = "contactmanager/unassigned-lead";
                            }
                            redirectUrl += string.IsNullOrEmpty(qs) ? "" : "?" + qs;
						}

						context.Response.Redirect(AuthenticationManager.DefaultLoginPage + "?redirectUrl=" + redirectUrl, true);
						return;
					}
				}
				else
				{
					if (string.Equals(view, "login", StringComparison.InvariantCultureIgnoreCase) || 
					    string.Equals(view, "signup", StringComparison.InvariantCultureIgnoreCase) ||
						string.Equals(view, "registercityhomesuser", StringComparison.InvariantCultureIgnoreCase))
					{
						context.Response.Redirect(AuthenticationManager.DefaultLandingPage, true);
						return;
					}

					AddMobileResponseHeaders();

					config["curUser"] = curLoginUser.AppUserName;
					config["PhotoUrl"] = curLoginUser.PhotoUrl;
					config["ProfileImageUrl"] = curLoginUser.ProfileImageUrl;
					config["UserDetail"] = new
					{
						// ReSharper disable RedundantAnonymousTypePropertyName
						// disabling redundant type property name to protect from issues when refactoring, as this dynamic is used directly by the resources code
						curLoginUser.CurrentContext.IdAccount,
						curLoginUser.CurrentContext.IdAccountGroup,
						curLoginUser.IdUser,
						curLoginUser.IdAppUser,
						curLoginUser.AppUserName,
						curLoginUser.ProfileImageUrl,
						//UserType = Enum.GetName(typeof(UserType), curLoginUser.UserType),
						RecordType = Enum.GetName(typeof(RecordType), curLoginUser.RecordType),
						curLoginUser.Name,
						curLoginUser.LastName,
						curLoginUser.FirstName,
						curLoginUser.Email,
						curLoginUser.PhotoUrl,
						curLoginUser.TwitterUrl,
						curLoginUser.FacebookUrl,
						curLoginUser.LinkedInUrl,
						curLoginUser.Website.IdWebsite,
						curLoginUser.InstagramUrl,
						ContactEmail = curLoginUser.PrimaryEmail,
						curLoginUser.PrimaryPhone,
						ContactMobile = curLoginUser.MobilePhone,
						ContactWebsite = curLoginUser.WebsiteName,
						curLoginUser.TemplateHeaderLogo,
						curLoginUser.TemplateHeaderLogoDark,
						curLoginUser.IdNotificationPreference,
						curLoginUser.AgentDecodeSpokenLanguages,
						curLoginUser.DateFormat,
						curLoginUser.TimeFormat,
						curLoginUser.SalesGoal,
						curLoginUser.RentalsGoal,
						curLoginUser.SalesCommissionGoal,
						curLoginUser.RentalsCommissionGoal,
						curLoginUser.FollowUpSMS,
						curLoginUser.FollowUpEmail,
						curLoginUser.FollowUpCalendar,
						curLoginUser.ConfluenceHelpEnabled,
						curLoginUser.IncludeMyListingInDailyQuickLook,
						curLoginUser.AuthorizeLogInAs,
						curLoginUser.ReferenceAgentId,
						curLoginUser.Year,
						curLoginUser.PAWIdAgent,
						// ReSharper restore RedundantAnonymousTypePropertyName
					};

					config["id"] = context.Request["id"];
					config["action"] = context.Request["action"];

					if (!await ViewValidatorFactory.ViewFeatureValidator.IsValidAsync(view)
					    || !await ViewValidatorFactory.ViewPermissionValidator.IsValidAsync(view))
					{
						config["error"] = "Not authorized!";
						await RenderPageAsync(context, config, ViewName.Error);
						return;
					}
				}

				config["siteSettings"] = currentSiteSettings;
				config["AdminMode"] = curLoginUser != null && curLoginUser.RecordType == RecordType.Broker;
				
				config["FormData"] = context.Request.Form.ToString();

				configuration = LeadManagementHelper.Serialize(config);
				template = "~/includes/templates/index.txt";
			}
			else if (!string.IsNullOrEmpty(context.Request["config"]))
			{
				// no cache
				context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
				context.Response.Cache.SetNoStore();
				context.Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));

				var config = GetCurrentConfiguration(currentSiteSettings.Configuration);

				if (!config.Current.ContainsKey("siteSettings"))
				{
					config.Current.Add("siteSettings", JObject.FromObject(currentSiteSettings));
				}

				if (!config.Current.ContainsKey("templates"))
				{
					var siteCustomTemplates = LeadManagementHelper.CustomTemplateCollection.TryGetValue(
						currentSiteSettings.IdWebsite, out var value)
						? value
						: null;

					if (siteCustomTemplates != null)
					{
						config.Current.Add("templates", siteCustomTemplates);
					}
				}

				if (!config.Current.ContainsKey("views"))
				{
					var siteCustomViews = LeadManagementHelper.CustomViewsCollection.TryGetValue(
						currentSiteSettings.IdWebsite, out var value)
						? value
						: null;

					if (siteCustomViews != null)
					{
						config.Current.Add("views", siteCustomViews);
					}
				}

				config.Current.Add("AdminMode", curLoginUser != null && curLoginUser.RecordType == RecordType.Broker);
				config.Current.Add("isMobile", IsMobile(context));

				configuration = ConfigurationBL.GetJsonConfiguration(config);

				template = "~/includes/templates/js/userconfig.txt";
			}

			var cacheObject = HttpContext.Current.Cache;
			var version = LeadManagementHelper.GetRefreshVersion(cacheObject);

			context.Response.Write(await ProcessTemplate(template, new Dictionary<string, string>
			{
				{ "options", configuration },
				{ "version", version },
				{ "theme", currentSiteSettings.Theme },
				{ "title", currentSiteSettings.Name },
				{ "title_as_string", JsonConvert.SerializeObject(currentSiteSettings.Name, Formatting.None) },
				{ "favicon", currentSiteSettings.FavIconUrl },
				{ "view", (view ?? "").ToLower() },
				{ "idWebsite", currentSiteSettings.IdWebsite.ToString() }
			}));
		}

		/// <summary>
		/// Helper method to process a mustache template using Nustache.
		/// </summary>
		/// <param name="relativeTemplatePath">Relative path to the template.</param>
		/// <param name="data"></param>
		/// <returns>The contents of the rendered template through Nustache.</returns>
		private static async Task<string> ProcessTemplate(string relativeTemplatePath, object data)
		{
			// get the template contents
			var templateContents = await ResourcesHandler.GetResourceFile(System.Web.Hosting.HostingEnvironment.MapPath(relativeTemplatePath));

			// transform it using Nustache
			return Nustache.Core.Render.StringToString(templateContents, data);
		}

		private Configuration GetCurrentConfiguration(string configuration)
		{
			var config = AuthenticationManager.CurrentUser != null
				? AuthenticationManager.CurrentUser.Configuration
				: ConfigurationBL.GetConfiguration(configuration);

			return new Configuration
			{
				Current = config.Current.ToDictionary(kvp => kvp.Key, kvp => kvp.Value)
			};
		}

		private void AddMobileResponseHeaders()
		{
			var user = AuthenticationManager.CurrentUser;

			ExceptionLogger.LogInfo(new CRMException($"Mobile response info{Environment.NewLine}" +
			                                         $"IsMobile:{IsMobile(HttpContext.Current)}{Environment.NewLine}" +
			                                         $"Header:{HttpContext.Current.Request.UserAgent}"));

			if (user == null || !IsMobile(HttpContext.Current))
			{
				return;
			}

			HttpContext.Current.Response.Headers.Add(HeaderXVelocityLoginPingURL, AccountUrlBL.GetLoginPingUrl());
			HttpContext.Current.Response.Headers.Add(HeaderXVelocityLoginAuthenticateURL, AccountUrlBL.GetLoginAuthenticateUrl());
			HttpContext.Current.Response.Headers.Add(HeaderXVelocityLogoutURL, AccountUrlBL.GetLogoutUrl());
		}

		private static bool IsMobile(HttpContext context)
			=> context?.Request != null &&
			   (context.Request.Browser.IsMobileDevice ||
			    (context.Request.UserAgent?.ToLowerInvariant().Contains("mobile") ?? false));
	}
}
