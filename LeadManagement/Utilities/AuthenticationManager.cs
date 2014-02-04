using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Gabriels.CRM.LeadManagement
{
   
    public static class AuthenticationManager
    {
        private static List<KeyValuePair<string, string>> _loginUsers = new List<KeyValuePair<string, string>>();

        public static LoginUser GetLoginUser()
        {
            LoginUser user = null;
            string Token = "";

            try
            {
                if (HttpContext.Current != null) 
                {
                    if (HttpContext.Current.Request["token"] != null)
                    {
                        Token = HttpContext.Current.Request["token"];
                    }
                    if (!String.IsNullOrEmpty(Token)) //mobile request
                    {
                        //lets try and get user from the static collection
                        //user can be null in 1. if the page was requested from iphone
                        //if page was idle for sometime in the browser 

                        KeyValuePair<string, string> kvuser = new KeyValuePair<string, string>();
                        //try to find a user by  token
                        kvuser = _loginUsers.FirstOrDefault(KvpUser => KvpUser.Key == Token);
                        if (!kvuser.Equals(default(KeyValuePair<string, string>)))
                        {
                            //user is found - lets create a loginuser 
                            string username = kvuser.Value.Split('|')[0];

                            Website website = new Website()
                            {
                                IdWebsite = int.Parse(kvuser.Value.Split('|')[1]),
                                WebsiteUrl = kvuser.Value.Split('|')[2]
                            };

                            if (username.Split('-')[1] == "admin")
                            {
                                int idAccount = Convert.ToInt32(username.Split('-')[0]);
                                Broker broker = new Broker(idAccount, website);
                                if (broker.Exists())
                                {
                                    user = (LoginUser)broker;
                                }
                            }
                            else
                            {
                                Agent agent = new Agent(username, website);
                                if (agent.Exists())
                                {
                                    user = (LoginUser)agent;
                                }
                            }
                        }

                    }
                    else //browser request - lets try and return user from session
                    {
                        user = (HttpContext.Current.Session["CRM_LoginUser"] != null) ? (LoginUser)(HttpContext.Current.Session["CRM_LoginUser"]) : null;

                    }
                    
                }
            }
            catch(Exception ex)
            {
                //TODO: error authenticating
            }

            return user;


        }
        public static string SetLoginUser(ActionParams ActionParameters)
        {
            string token = "";
            bool result = false;
            try
            {
                int idAccountGroup = ActionParameters.account;
                string username = ActionParameters.username.ToLower();
                string password = ActionParameters.username.ToLower();

                int idAccount = int.Parse(username.Split('-')[0]);

                Website website = LeadManagementHelper.GetAccountWebsite(idAccountGroup, idAccount);

                if (website != null)
                {
                    if (username.Split('-')[1] == "admin")
                    {
                        Broker broker = new Broker(idAccount, website);
                        if (broker.Exists())
                        {
                            HttpContext.Current.Session["CRM_LoginUser"] = broker;
                            HttpContext.Current.Session["CRM_LoginUser_Agents"] = broker.GetAgents();
                            result = true;
                        }
                    }
                    else
                    {
                        Agent agent = new Agent(username, website);
                        if (agent.Exists())
                        {
                            HttpContext.Current.Session["CRM_LoginUser"] = agent;
                            HttpContext.Current.Session["CRM_LoginUser_Agents"] = agent.GetAgents();
                            result = true;
                        }
                    }
                    if (result)
                    {
                        token = SetAuthToken(username, website);
                    }

                }
            }
            catch (Exception ex)
            {
                //TODO: add error log
                token = "";
            }

            return token;
        }
        public static void Remove(string Token)
        {
            try
            {
                if (HttpContext.Current != null) { HttpContext.Current.Session.Clear(); }
                
                if (Exists(Token))
                {
                    _loginUsers.RemoveAll(KvpUser => KvpUser.Key == Token);
                }
            }
            catch (Exception ex)
            {
                //TODO: error handler - may happen if context is null
            }

        }

        private static bool Exists(string UserName, Website Website)
        {
            string value = String.Format("{0}|{1}|{2}", UserName, Website.IdWebsite.ToString(), Website.WebsiteUrl);
            KeyValuePair<string, string> kvpUser = _loginUsers.FirstOrDefault(KvpUser => KvpUser.Value == value);
            return !String.IsNullOrEmpty(kvpUser.Key);
        }
        private static bool Exists(string Token)
        {

            KeyValuePair<string, string> kvpUser = _loginUsers.FirstOrDefault(KvpUser => KvpUser.Key == Token);
            return !String.IsNullOrEmpty(kvpUser.Key);
        }
        private static string SetAuthToken(string UserName, Website Website)
        {
            //TODO: ask Brian if we want the same token or generate a new one ? 
            // we can remove the existing and generate a new one


            KeyValuePair<string, string> user = new KeyValuePair<string, string>();
            string value = String.Format("{0}|{1}|{2}", UserName, Website.IdWebsite.ToString(), Website.WebsiteUrl);
            if (!Exists(UserName, Website))
            {
                string token = Guid.NewGuid().ToString().Replace("-", "");
                user = new KeyValuePair<string, string>(token, value);
                _loginUsers.Add(user);
            }
            else
            {
                user = _loginUsers.FirstOrDefault(KvpUser => KvpUser.Value == value);
            }
            return user.Key;

        }

    }

    
}