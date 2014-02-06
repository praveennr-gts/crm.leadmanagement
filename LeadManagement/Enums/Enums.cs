namespace Gabriels.CRM.LeadManagement
{
    public enum Status
    {
        Undefined = 0,
        New = 10
    }

    public enum LeadType
    {
        Undefined = 0,
        Web = 10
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
        Login , 
        Logout,
        GetAccounts, 
        GetAgents, 
        ViewAll,
        Detail,
        ReassignLead,
        AddLeadActivity,
        AddLeadNotes,
        GetLeadCount, 
        GetLeadMessage,
        UpdateLead, 
        CreateLead,

        RegisterPushNotification,
        UnRegisterPushNotification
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