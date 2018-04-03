using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadManagement;
using Gabriels.CRM.ModuleContainer;
using LeadManagement.Utilities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LeadManagement
{
	/// <summary>
	/// Summary description for RequestHandler
	/// </summary>
	public class RequestHandler : HttpTaskAsyncHandler, IReadOnlySessionState
	{
		/// <summary>
		/// When overridden in a derived class, gets a value that indicates whether the task handler class instance can be reused for another asynchronous task.
		/// </summary>
		/// <returns>true if the handler can be reused; otherwise, false.  The default is false.</returns>
		public override bool IsReusable => true;

		/// <summary>
		/// When overridden in a derived class, provides code that handles a synchronous task.
		/// </summary>
		/// <param name="context">The HTTP context.</param>
		/// <exception cref="T:System.NotSupportedException">The method is implemented but does not provide any default handling for synchronous tasks.</exception>
		public override void ProcessRequest(HttpContext context)
		{
			throw new Exception("The ProcessRequest method has no implementation.");
		}

		public IConfigurationBL ConfigurationBL { get; set; }

		public IAuthorizationBL AuthorizationBL { get; set; }

		public IAuthorizationManager AuthorizationManager { get; set; }

		private static IReadOnlyDictionary<string, View> ViewsDictionary;

		/// <summary>
		/// When overridden in a derived class, provides code that handles an asynchronous task.
		/// </summary>
		/// <returns>The asynchronous task.</returns>
		/// <param name="context">The HTTP context.</param>
		public override async Task ProcessRequestAsync(HttpContext context)
		{
			var currentSiteSettings = SiteSettings.Current;

			var curLoginUser = AuthenticationManager.CurrentUser;

			var template = "";
			var configuration = "";
			var view = context.Request["view"]?.ToLower() ?? string.Empty;

			if (!string.IsNullOrEmpty(view))
			{
				var config = new Dictionary<string, object>
				{
					["view"] = (view + "View").ToLower()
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
					if (config["view"].ToString() != "homeview" && config["view"].ToString() != "signupview")
					{
						var redirectUrl = view + (!string.IsNullOrEmpty(context.Request["id"]) ? "/" + context.Request["id"] : "");

						if (redirectUrl == "CalendarManager/AvailabilityAdminView")
						{
							redirectUrl = "AdminAvailabilityCalendar";
						}
                        else if (redirectUrl == "ProjectManager-AQ")
                        {
                            redirectUrl = "AQProjectManager";
                        }
                        else if (redirectUrl == "ProjectManager-PMP")
						{
							redirectUrl = "PMPTaskManager";
						}
						else if (redirectUrl == "ProjectManager-AOD")
						{
							redirectUrl = "AODTaskManager";
						}
						else if (redirectUrl == "ProjectManager-AE")
						{
							redirectUrl = "AEProjectManager";
						}
						else if (redirectUrl == "ListingManager/AgentListings")
						{
							redirectUrl = "MyListingManager";
						}
						else if (redirectUrl == "CalendarManager/AODCalendar")
						{
							redirectUrl = "AODCalendarManager";
						}
						else if (redirectUrl == "ListingManager/SoldListings")
						{
							redirectUrl = "SoldListingManager";
						}
						else if (redirectUrl == "ListingManager/CompanyListings")
						{
							redirectUrl = "CompanyListingManager";
						}
						else if (redirectUrl == "OfflineListingManager/MyPrivate")
						{
							redirectUrl = "MyOfflineListingManager";
						}
						else if (redirectUrl == "OfflineListingManager/DBPrivate")
						{
							redirectUrl = "DBOfflineListingManager";
						}
						else if (redirectUrl == "LeadManager/Transaction")
						{
							redirectUrl = "TransactionManager";
						}
						else if (redirectUrl == "CustomerManager/Vendor")
						{
							redirectUrl = "VendorManager";
						}else if(redirectUrl == "ProjectManager-PMP/PmpApprovals")
                        {
                            redirectUrl = "PMPTaskManager";
                        }
						else if (Regex.IsMatch(redirectUrl, @"CustomerDetail/([0-9]+)-vendor"))
						{
							redirectUrl = redirectUrl.Split('-')[0].Replace("CustomerDetail", "VendorDetail");
						}

						redirectUrl += string.IsNullOrEmpty(qs) ? "" : "?" + qs;
						context.Response.Redirect(AuthenticationManager.DefaultLoginPage + "?redirectUrl=" + redirectUrl, true);
						return;
					}
				}
				else
				{
					if (ViewsDictionary == null) ViewsDictionary = await AuthorizationBL.GetViewsDictionaryAsync();

					if(!ViewsDictionary.ContainsKey(view))
						ExceptionLogger.LogException(new AuthorizationException(view));


					if (!String.Equals(view, ViewName.Dashboard, StringComparison.CurrentCultureIgnoreCase) 
						&& !(ViewsDictionary.ContainsKey(view) && AuthorizationManager.IsUserAuthorized(ViewsDictionary[view].PermissionKeys)))
					{
						//TODO: should we create different page? PermissionError perhaps?
						context.Response.Redirect(AuthenticationManager.DefaultLandingPage, true);
						return;
					}

					if (config["view"].ToString() == "homeview" || config["view"].ToString() == "signupview")
					{
						context.Response.Redirect(AuthenticationManager.DefaultLandingPage, true);
						return;
					}

					config["curUser"] = curLoginUser.AppUserName;
					config["PhotoUrl"] = curLoginUser.PhotoUrl;
					config["ProfileImageUrl"] = curLoginUser.ProfileImageUrl;

                    //config["curUserTeam"] = curLoginUser.UserType == UserType.Agent ? string.Join(",", curLoginUser.Teams.Select(team => team.Name)) : "";
                    
					config["UserDetail"] =
						new
						{
							// ReSharper disable RedundantAnonymousTypePropertyName
							// disabling redundant type property name to protect from issues when refactoring, as this dynamic is used directly by the resources code
							IdAccount = curLoginUser.IdAccount,
							IdAccountGroup = curLoginUser.IdAccountGroup,
							IdUser = curLoginUser.IdUser,
							IdAppUser = curLoginUser.IdAppUser,
							AppUserName = curLoginUser.AppUserName,
							ProfileImageUrl = curLoginUser.ProfileImageUrl,
							//UserType = Enum.GetName(typeof(UserType), curLoginUser.UserType),
							RecordType = Enum.GetName(typeof(RecordType), curLoginUser.RecordType),
							Name = curLoginUser.Name,
							LastName = curLoginUser.LastName,
							FirstName = curLoginUser.FirstName,
							Email = curLoginUser.Email,
							PhotoUrl = curLoginUser.PhotoUrl,
							TwitterUrl = curLoginUser.TwitterUrl,
							FacebookUrl = curLoginUser.FacebookUrl,
							LinkedInUrl = curLoginUser.LinkedInUrl,
							IdWebsite = curLoginUser.Website.IdWebsite,
							InstagramUrl = curLoginUser.InstagramUrl,
							ContactEmail = curLoginUser.ContactEmail,
							ContactMobile = curLoginUser.ContactMobile,
							ContactWebsite = curLoginUser.ContactWebsite,
							TemplateHeaderLogo = curLoginUser.HeaderLogo,
							IdNotificationPreference = curLoginUser.IdNotificationPreference,
							AgentDecodeSpokenLanguages = curLoginUser.AgentDecodeSpokenLanguages
							// ReSharper restore RedundantAnonymousTypePropertyName
						};

					config["id"] = context.Request["id"];
					config["action"] = context.Request["action"];
				}

				config["siteSettings"] = currentSiteSettings;
				configuration = LeadManagementHelper.Serialize(config);
				template = "~/includes/templates/index.txt";
			}
			else if (!string.IsNullOrEmpty(context.Request["config"]))
			{
				// no cache
				context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
				context.Response.Cache.SetNoStore();
				context.Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));

				var config = new Configuration
				{
					Current = AuthenticationManager.CurrentUser?.Configuration?.Current != null
						? AuthenticationManager.CurrentUser?.Configuration?.Current.ToDictionary(kvp => kvp.Key, kvp => kvp.Value)
						: ConfigurationBL.GetConfiguration().Current
				};
				
				if(!config.Current.ContainsKey("siteSettings")) config.Current.Add("siteSettings", JObject.FromObject(SiteSettings.Current));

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
		private async Task<string> ProcessTemplate(string relativeTemplatePath, object data)
		{
			// get the template contents
			var templateContents = await ResourcesHandler.GetResourceFile(System.Web.Hosting.HostingEnvironment.MapPath(relativeTemplatePath));

			// transform it using Nustache
			return Nustache.Core.Render.StringToString(templateContents, data);
		}
	}
}