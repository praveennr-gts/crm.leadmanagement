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
    public enum View
    {
        Result,
        Detail
    }

    public enum EntryType
    {
        Listing,
        Search
    }

    public enum PageAction
    {
        Undefined,
        ViewAll,
        Detail,
        Reassign,
        AddLeadActivity

    }

   

}