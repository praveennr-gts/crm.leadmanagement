using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Gabriels.CRM.LeadManagement
{
   
    public static class AuthenticationManager
    {   
        //TODO: refactor this into <token, LoginUser> collection
        // Archive existing code for fallback options
        private static List<LoginUser> _loginUsers = new List<LoginUser>();

        public static LoginUser GetLoginUser(string Token)
        {       
            return _loginUsers.FirstOrDefault(User => User.Token == Token);                 
        }

        public static LoginUser SetLoginUser(ActionParams ActionParameters)
        {
            LoginUser user = null;

            int idAccountGroup = ActionParameters.account;
            string username = ActionParameters.username.ToLower();
            string password = ActionParameters.username.ToLower();

            int idAccount = int.Parse(username.Split('-')[0]);

            Website website = LeadManagementHelper.GetAccountWebsite(idAccountGroup, idAccount);

            if (website != null)
            {
                user = (username.Split('-')[1] == "admin") ? (LoginUser)new Broker(idAccount, website) : (LoginUser)new Agent(username, website);

                if (user.Exists()) _loginUsers.Add(user);
            }

            return user;
        }

        public static void Remove(string Token)
        {
            _loginUsers.RemoveAll(user => user.Token == Token);
        }
    }
}