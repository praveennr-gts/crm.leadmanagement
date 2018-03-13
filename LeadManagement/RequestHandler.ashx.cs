using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadManagement;
using LeadManagement.Utilities;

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


		/// <summary>
		/// When overridden in a derived class, provides code that handles an asynchronous task.
		/// </summary>
		/// <returns>The asynchronous task.</returns>
		/// <param name="context">The HTTP context.</param>
		public override async Task ProcessRequestAsync(HttpContext context)
		{
			var favicon = "/includes/favicon/" + context.Request.Url.Host + ".ico";
			var curLoginUser = ApplicationUser.Current;

			var template = "";
			var configuration = "";

			if (!string.IsNullOrEmpty(context.Request["view"]))
			{
				var config = new Dictionary<string, object>
				{
					["view"] = (context.Request["view"] + "View").ToLower()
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
						var redirectUrl = context.Request["view"] + (!string.IsNullOrEmpty(context.Request["id"]) ? "/" + context.Request["id"] : "");

						if (redirectUrl == "CalendarManager/AvailabilityAdminView")
						{
							redirectUrl = "AdminAvailabilityCalendar";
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
					if (curLoginUser.RestrictedViews.Contains(context.Request["view"].ToLower()))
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
					config["curUserTeam"] = curLoginUser.UserType == UserType.Agent ? string.Join(",", curLoginUser.Teams.Select(team => team.Name)) : "";

					config["RestrictedViews"] = curLoginUser.RestrictedViews;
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
							UserType = Enum.GetName(typeof(UserType), curLoginUser.UserType),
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
							IdPermissionGroup = curLoginUser.IdPermissionGroup,
							TemplateHeaderLogo = curLoginUser.HeaderLogo,
							IdNotificationPreference = curLoginUser.IdNotificationPreference,
							AgentDecodeSpokenLanguages = curLoginUser.AgentDecodeSpokenLanguages
							// ReSharper restore RedundantAnonymousTypePropertyName
						};

					config["id"] = context.Request["id"];
					config["action"] = context.Request["action"];
				}

				configuration = LeadManagementHelper.Serialize(config);
				template = "~/includes/templates/index.txt";
			}
			else if (!string.IsNullOrEmpty(context.Request["config"]))
			{
				// no cache
				context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
				context.Response.Cache.SetNoStore();
				context.Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));

				configuration = curLoginUser != null
					? curLoginUser.Configuration.JSONConfiguration
					: new Configuration().JSONConfiguration;

				template = "~/includes/templates/js/userconfig.txt";
			}

			// default theme is blue, add support for BHHS serials
			var theme = "blue";
			// partial title - we will prepend the page view to it on UIManager
			var title = "Xcelerate";

			if (curLoginUser != null)
				switch (curLoginUser.Website.IdWebsite)
				{
					// Atlanta
					case 258:
						theme = "afh";
						break;
					case 279:
						title = "Bloom — TTR Sotheby’s International Realty";
						theme = "bloom";
						break;
					// BHHS
					case 514:
					case 530:
						theme = "cabernet";
						break;
					// Warburg
					case 533:
						theme = "mandy";
						break;
					// CORE NYC
					case 562:
						theme = "frost";
						break;
					// TOWN
					case 567:
						theme = "town";
						break;
					default:
						theme = "blue";
						break;
				}

			var cacheObject = HttpContext.Current.Cache;
			var version = LeadManagementHelper.GetRefreshVersion(cacheObject);

			context.Response.Write(await ProcessTemplate(template, new Dictionary<string, string>
			{
				{"options", configuration},
				{"version", version},
				{"theme", theme},
				{"title", title},
				{"favicon", favicon}
			}));
		}

		/// <summary>
		/// Helper method to process a mustache template using nustache.
		/// </summary>
		/// <param name="relativeTemplatePath">Relative path to the template.</param>
		/// <param name="data"></param>
		/// <returns>The contents of the rendered template through nustache.</returns>
		private async Task<string> ProcessTemplate(string relativeTemplatePath, object data)
		{
			// get the template contents
			var templateContents = await ResourcesHandler.GetResourceFile(System.Web.Hosting.HostingEnvironment.MapPath(relativeTemplatePath));

			// transform it using Nustache
			return Nustache.Core.Render.StringToString(templateContents, data);
		}
	}
}