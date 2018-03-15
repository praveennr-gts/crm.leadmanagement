using System;
using System.Collections.Generic;
using System.Data;
using LeadManagement.Utilities;
using Gabriels.CRM.LeadCore.Exceptions;

namespace Gabriels.CRM.LeadManagement
{
    [AttributeUsage(AttributeTargets.Method)]
    public class RequiresAuthenticationAttribute:Attribute
    {
        public RequiresAuthenticationAttribute()
        {
            var currentUser = ApplicationUser.Current;
            if (currentUser == null)
            {
                throw new CRMException("User not authenticated");
            }           
                
        }
    }
}