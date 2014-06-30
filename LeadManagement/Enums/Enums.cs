namespace Gabriels.CRM.LeadManagement
{
    public enum CampaignType
    {
        ListingSearch = 0, 
        Workflow = 1
    }

    public enum ValidationStatus
    {   Unread = 0,
        Read = 1,
        Unsubscribed = -1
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

    public enum Status
    {
        Undefined = 0,
        New = 10,
        Pending = 20,
        Future = 30, 
        Active = 40,
        Closed = 50,
        Removed = 100,
        ActiveCustomer = 1000,
        InactiveCustomer = 1100
    }

    public enum LeadType
    {
        Undefined = 0,
        Web = 10,
        CHecht = 20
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
        AddLeadNotes,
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
        ToCSV,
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
        ViewScheduled
    }

    public enum ActivityType
    {
        Undefined = 0,
        Reassigned = 1,
        EmailSent = 10,
        Called = 20, 
        AddNote = 30,
        LeadEntered = 1000,
        LeadUpdated = 1010
    }



}