using System;
using System.Collections.Generic;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadCore.Utilities;
using LeadManagement.InternalClasses;

namespace Gabriels.CRM.LeadManagement
{
    public interface ILoginUser
    {
        string Token { get; }
        string Name { get; }
        string AppUserName { get;  }
        string ProfileImageUrl { get; set; }        
        string FirstName { get; }
        string LastName { get; }
        string AgentDecodeSpokenLanguages { get; } 
        List<Team> Teams { get; }
        string IdUser { get; }
        int IdAppUser { get; }
        int IdAccount { get; }
        int IdAccountGroup { get; }
        int IdPermissionGroup { get; }
        List<string> RestrictedViews { get; }
        
        RecordType RecordType { get; }
        string Phone { get; }
        string LeadRoutingEnabled { get; }
        string OfficePhone { get; }
        string PhotoUrl { get; }
        string Email { get;  }
        string FacebookUrl { get; }
        string TwitterUrl { get; }
        string LinkedInUrl { get;  }
        string RealtorProfileUrl { get; }
        string InstagramUrl { get; set; }
        string ContactEmail { get; set; }
        string ContactMobile { get; set; }
        string ContactWebsite { get; set; }
        string IdNotificationPreference { get; }
        
        Website Website { get; } 

        string HeaderLogo { get; }

        //FormConfig GetFormConfiguration(int IdFormType);
       
        bool Exists { get; }
        Configuration Configuration { get; }
        bool GoogleSyncEnabled { get; set; }
        
        ProcessActionResult ProcessAction(PageAction action, ActionParams actionParameters);

        
       
    
        
       
        

    }

    
}