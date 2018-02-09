using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadManagement;
using LeadManagement.Utilities;

namespace LeadManagement
{
	/// <summary>
	/// Summary description for RequestHandler
	/// </summary>
	public class RequestHandler : IHttpHandler
	{
		public bool IsReusable
		{
			get { return true; }
		}

		public void ProcessRequest(HttpContext context)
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

			context.Response.Write(ProcessTemplate(template, new Dictionary<string, string>
			{
				{"options", configuration},
				{"version", version},
				{"theme", theme},
				{"title", title},
				{"favicon", favicon}
			}, context));
		}

		private string ProcessTemplate(string templatePath, object data, HttpContext context)
		{
			return Nustache.Core.Render.FileToString(
				context.Server.MapPath(templatePath),
				data);
		}
	}
}