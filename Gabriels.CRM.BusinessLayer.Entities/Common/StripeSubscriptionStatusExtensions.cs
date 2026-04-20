using Gabriels.CRM.BusinessLayer.Entities.Enums.Stripe;
using System;

namespace Gabriels.CRM.BusinessLayer.Entities.Common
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