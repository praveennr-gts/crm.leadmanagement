using Gabriels.CRM.ApplicationService.Responses;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.ModuleContainer;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;

namespace Gabriels.CRM.ApplicationService.Controllers.Authentication
{
    public class AuthenticationController : ApiController
    {
        public readonly IAccountBL _accountBL;
        public AuthenticationController(IAccountBL accountBL) 
        {
            _accountBL = accountBL;
        }

        [AcceptVerbs(new[] { "GET", "POST" })]
        public async Task<ProcessResultAuthentication> Login(string email, string password, string domain = null)
        {            
            var hashedPwd = password == null ? null : Container.Resolve<IMD5Hasher>().GetHash(password);

            var result = await _accountBL.GTSUserLoginAsync(email, hashedPwd, domain);

            if (result.Count() > 1)
            {
                return new ProcessResultAuthentication
                {
                    Data = result != null
                            ? new { domains = result }
                            : null,
                    Success = true
                };
            }

            return new ProcessResultAuthentication
            {
                Data = result != null
                            ? new { impersonateLink = result.First() }
                            : null,
                Message = result != null ? string.Empty : "Incorrect email and password",
                Success = result != null
            };
        }

        [AcceptVerbs(new[] { "GET", "POST" })]
        public async Task<ProcessResultAuthentication> ForgotPassword(string email, string domain = null)
        {
            var result = await _accountBL.GTSUserForgotPasswordAsync(email, domain);

            if (result.Count() > 1)
            {
                return new ProcessResultAuthentication
                {
                    Data = result != null
                            ? new { domains = result }
                            : null,
                    Success = true
                };
            }

            var wasNotificationSend = await _accountBL.SendForgotPasswordNotificationAsync(null, email, Convert.ToInt32(result.First()));

            return new ProcessResultAuthentication
            {                
                Message = wasNotificationSend.Value,
                Success = wasNotificationSend.Key
            };
        }
    }
}