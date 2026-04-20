namespace Gabriels.CRM.BusinessLayer.Entities.Enums.Stripe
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