namespace Gabriels.CRM.LeadManagement
{
    public enum CampaignType
    {
        ListingSearch = 10, 
        DripMarketing = 50,
        MassEmail = 1000
    }

    public enum ValidationStatus
    {   Unread = 0,
        Opened = 1,
        Unsubscribed = -1,
        Clicked = 10
    }

    public enum EventStatus
    {
        Deleted = -10,
        Scheduled = 10,
        Completed = 100
    }

    public enum EmailTemplateType
    {
        Listings = 10,
        Customized = 20
    }

    public enum EntryType
    {
        Listing,
        Search
    }

    public enum UserType
    {
        Broker = 1, 
        Agent = 2
    }

    public enum PageAction
    {
        Undefined ,
        //auth
        Login , 
        Logout,
        Signup,
        ForgotPassword,
       
        Unsubscribe,


        GetAccounts,

        ViewAll,
        ViewAllGroups,
        Detail,
        ViewAllPortfolioUsers,



        DeleteLead,
        DeleteContact,
        DeleteContactGroup,
        DeleteEvent,
       
        UpdateProfile,
        UpdateContact,
        UpdateTemplate,
        Update,
        UpdateCampaignFilters,
        UpdateCampaignStatus,
        UpdateCampaignFrequency,
        UpdateCampaignName,
        UpdateEvent,
        ConvertPortfolioUserToLead,

        GetSearchFilters,
        GetSuggest,
       
        ReassignLead,
        AddLeadActivity,
        AddLeadCampaign,
        AddContactGroup,
        AddContact,
        AddTemplate,

    
        MoveContactGroup,
        CreateLead,

        RegisterPushNotification,
        UnRegisterPushNotification,

        //stats
        GetLeadStatusCount,
        GetLeadStatus,
        GetLeadType,
        GetLeadCount,
        GetLeadMessage,
        GetCampaignEmails,
        GetChildContacts,
        //calendar
        AddEvent,

        Email,
        GetLeadRouting, 
        UpdateLeadRouting,
        AcknowledgeLeadRouting,
        UpdateLeadCampaign,
        PreviewEmailTemplate,
        GetEmailRecipientsCount,
        FilteredAgentsToCSV,
        FilteredAgents,
        GetWizardContext,
        MarkAsCompleted,
        ViewScheduled,
        
        GetInstructions,
        UpdateInstructions,
        GetShowings,
        UpdateShowing,
        AddShowing, 
        DeleteShowing,
        ImportLead,
        ViewAllNotifications,
        GetTags,
        GetUtilityServiceContext,
        GetProtectedFiles,
        GetFiles,
        DeleteTemplate,
        RunReport,
        GetLaunchAllStatus,
        GetLaunchStatusById,
        UpdateLaunchStatus,
        DeleteFile,
        AddDeal,
        UpdateDeal,
        GetMassEmailStats,
        CreateOpenHouseLead,
        GetActivityType,
        GetActivityCount,
        DeleteDeal,
        ConvertToCustomer,
        GetAgentActivitySummary,
        GetShowingAgents,
        GetCustomerInfo,
        SaveCustomerInfo,
        UpdateCustomerInfo,
        GetBrokerAgents,
        ConvertContactToLead,
        AddEventTemplateAssociation,
        GetEventTemplateAssociations,
        AddDripMarketingCampaign,
        GetWorkflows,
        CreateFolder,
        UpdateFile,
        ValidateSignature,
        AddPocketListing,
        PocketListingDetail,
        UpdatePocketListing,
        SendFeedback,
        GenerateTemplate,
        PreviewGeneratedTemplate,
        GetTemplates,
        ToCSV,
        GetTeams,
        GetCustomerDocumentTypes,
        DeleteProtectedFile,
        GetWidgetsConfigurations,
        GetWidgetData,
        GetSuggestMLS,
        GetListingByMLSId
    }

    public enum ActivityType
    {
        Undefined = 0,
        Reassigned = 1,
        EmailSent = 10,
        Called = 20, 
        AddNote = 30,
        StatusChanged = 40,
        LeadEntered = 1000,
        LeadUpdated = 1010
    }



}