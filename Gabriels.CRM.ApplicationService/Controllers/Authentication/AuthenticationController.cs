using Gabriels.CRM.ApplicationService.Responses;
using Gabriels.CRM.BusinessLayer.Account;
using Gabriels.CRM.BusinessLayer.Security;
using Gabriels.CRM.ModuleContainer;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;

namespace Gabriels.CRM.ApplicationService.Controllers.Authentication
{
    public class AuthenticationController : ApiController
    {        
        public async Task<ProcessResultAuthentication> Login(string email, string password, string domain = null)
        {            
            var hashedPwd = password == null ? null : Container.Resolve<IMD5Hasher>().GetHash(password);

            var result = await Container.Resolve<IAccountBL>().GetImpersonateByEmailAndPasswordAsync(email, hashedPwd, domain);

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
                            ? new { impersonate = result }
                            : null,
                Message = result != null ? string.Empty : "Incorrect email and password",
                Success = result != null
            };

        }
    }
}