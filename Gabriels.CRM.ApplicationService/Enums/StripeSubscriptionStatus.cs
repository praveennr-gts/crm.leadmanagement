namespace Gabriels.CRM.ApplicationService.Enums
{
    public enum StripeSubscriptionStatus
    {        
        Active,
        Canceled,
        Incomplete,
        IncompleteExpired,
        PastDue,
        Trialing,
        Unpaid,
        Paused
    }
}