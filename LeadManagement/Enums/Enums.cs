namespace Gabriels.CRM.LeadManagement
{
    public enum Status
    {
        New,
        Warm, 
        Hot, 
        Closed,
        Dead
    }
    public enum EntryType
    {
        Listing,
        Search
    }

    public enum PageAction
    {
        Undefined,
        Login, 
        Logout,
        ViewAll,
        Detail,
        ReassignLead,
        AddLeadActivity,
        AddLeadNotes,
        GetLeadCount, 
        GetLeadMessage
    }

    public enum ActivityType
    {
        Undefined = 0,
        Reassigned = 1,
        EmailSent = 10,
        Called = 20, 
        AddNote = 30

    }



}