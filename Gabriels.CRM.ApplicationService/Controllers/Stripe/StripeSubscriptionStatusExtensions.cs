using Gabriels.CRM.ApplicationService.Enums;
using System;

namespace Gabriels.CRM.ApplicationService.Controllers.Stripe
{
    public static class StripeSubscriptionStatusExtensions
    {
        public static StripeSubscriptionStatus? Parse(string status)
        {
            if (status == null)
                return null;

            StripeSubscriptionStatus result;
            return Enum.TryParse(status.Replace("_", ""), true, out result)
                ? result
                : (StripeSubscriptionStatus?)null;
        }
    }
}