using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadManagement;
using System.Web.SessionState;

namespace LeadManagement
{
    /// <summary>
    /// Summary description for RequestHandlerashx
    /// </summary>
    public class RequestHandlerashx : IHttpHandler, IReadOnlySessionState
    {
        protected string DEFAULT_LOGIN_PAGE = "/Home";
        protected string DEFAULT_LANDING_PAGE = "/Dashboard";
        protected string SSO_PAGE = "/SSO";
        public bool IsReusable
        {
            get {return false;}
        }

        public void ProcessRequest(HttpContext context)
        {
            string favicon = "/includes/favicon/" + context.Request.Url.Host + ".ico";                      
            ILoginUser curLoginUser = (context.Session["CRM_LoginUser"] != null) ? (ILoginUser)(context.Session["CRM_LoginUser"]) : null;
            string template = "";
            string configuration = "";
           
            if (!String.IsNullOrEmpty(context.Request["view"]))
            {
                var config = new Dictionary<string, object>();
                config = new Dictionary<string, object>();
                bool ssoLogin = (context.Request["id"] == "SSOLogin");
                config["view"] = (context.Request["view"] + "View").ToLower();
                
                List<string> temp = new List<string>();
                if (!String.IsNullOrEmpty(context.Request["action"]))
                {
                    temp.Add("action=" + context.Request["action"]);
                }
                if (!String.IsNullOrEmpty(context.Request["referer"]))
                {
                    temp.Add("referer=" + context.Request["referer"]);
                }
                string qs = String.Join("&", temp.ToArray());


                if (curLoginUser == null)
                {
                    if (config["view"].ToString() != "homeview" && config["view"].ToString() != "signupview")
                    {
                        string redirectUrl = context.Request["view"] + (!String.IsNullOrEmpty(context.Request["id"]) ? "/" + context.Request["id"]:"");
                        if (redirectUrl == "CalendarManager/AvailabilityAdminView")
                        {
                            redirectUrl = "AdminAvailabilityCalendar";

                        }
                        else if (redirectUrl == "ProjectManager/3")
                        {
                            redirectUrl = "PMPTaskManager";
                        }
                        else if (redirectUrl == "ProjectManager/2")
                        {
                            redirectUrl = "AODTaskManager";
                        }
                        else if (redirectUrl == "ProjectManager/1")
                        {
                            redirectUrl = "AEProjectManager";
                        }
                        else if (redirectUrl=="ListingManager/AgentListings")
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
                        //redirectUrl += String.IsNullOrEmpty(qs) ? "" : "?" + context.Server.UrlEncode(qs);
                        redirectUrl += String.IsNullOrEmpty(qs) ? "" : "?" + qs;
                        context.Response.Redirect(DEFAULT_LOGIN_PAGE + "?redirectUrl=" + redirectUrl, true);                                              
                        return;
                    }
                }
                else
                {
                    if(curLoginUser.RestrictedViews.Contains(context.Request["view"].ToLower()))
                    {
                        //TODO: should we create different page? PermissionError perhaps?
                        context.Response.Redirect(DEFAULT_LANDING_PAGE, true);
                        return;
                    }
                    else
                    {
                        if (config["view"].ToString() == "homeview" || config["view"].ToString() == "signupview")
                        {
                            context.Response.Redirect(DEFAULT_LANDING_PAGE, true);
                            return;
                        }

                        config["curUser"] = curLoginUser.AppUserName;
                        config["PhotoUrl"] = curLoginUser.PhotoUrl;
                        config["ProfileImageUrl"] = curLoginUser.ProfileImageUrl;
                        config["curUserTeam"] = curLoginUser.UserType == UserType.Agent ? curLoginUser.DisplayTeams : "";
                        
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
                    
                    

                };
                configuration = LeadManagementHelper.Serialize(config);
                template = "~/includes/templates/index.txt";

            }
            else if (!String.IsNullOrEmpty(context.Request["config"]))
            {
                //TODO: not to cache...

                // Stop Caching in IE
                context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
                context.Response.Cache.SetNoStore();
                context.Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));

                configuration = curLoginUser != null
                                    ? curLoginUser.Configuration.JSONConfiguration
                                    : (new Configuration()).JSONConfiguration;
                
                template = "~/includes/templates/js/userconfig.txt";

            }

            // default theme is blue, add support for BHHS serials
            string theme = "blue";
            string title = "Xcelerate"; // partial title - we will prepend the page view to it on UIManager
            if (curLoginUser!=null)
                switch (curLoginUser.Website.IdWebsite)
                {
                    case 258:
                        theme = "afh"; // Athlanta
                        break;
                    case 279:
                        title = "Bloom — TTR Sotheby’s International Realty";
                        theme = "bloom";
                        break;
                    case 514:
                    case 530:
                        theme = "cabernet"; // BHHS
                        break;
                    case 533:
                        theme = "mandy"; // Warburg
                        break;
                    case 562:
                        theme = "frost"; // CORE NYC'
                        break;
                    case 567:
                        theme = "town"; // TOWN
                        break;
                    default:
                        theme = "blue";
                        break;
                }

            System.Web.Caching.Cache cacheObject = System.Web.HttpContext.Current.Cache;
            string version = LeadManagementHelper.GetRefreshVersion(cacheObject);
            //queston to ask - fallback - should we use the key to turn off the caching? and then use baseconfig

            context.Response.Write(ProcessTemplate(template, new Dictionary<string, string>()
                                                                         {
                                                                             {"options", configuration},
                                                                             {"version", version},
                                                                             {"theme", theme},
                                                                             {"title", title},
                                                                             {"favicon", favicon}
                                                                         }, context));

            
           
        }

        private string ProcessTemplate(string TemplatePath, Object Data, HttpContext Context)
        {
            return Nustache.Core.Render.FileToString(
                Context.Server.MapPath(TemplatePath),
                Data);
        }
      }
}