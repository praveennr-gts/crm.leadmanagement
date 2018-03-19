using System;
using Gabriels.CRM.Common.Logging;

namespace Gabriels.CRM.LeadManagement
{
    [AttributeUsage(AttributeTargets.Method)]
    public class RequiresAuthenticationAttribute:Attribute
    {
        public RequiresAuthenticationAttribute()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            if (currentUser == null)
            {
                throw new CRMException("User not authenticated");
            }           
                
        }
    }
}