using System.ServiceModel;
using System.ServiceModel.Activation;

namespace LeadService
{
    /// <summary>
    /// Lead service class.
    /// </summary>
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    [ServiceBehavior(ConcurrencyMode = ConcurrencyMode.Multiple, InstanceContextMode = InstanceContextMode.PerCall)]
    public class LeadService : ILeadService
    {

        /// <summary>
        /// Method used for posting leads by dtx.
        /// </summary>
        /// <param>listingId</param>
        /// <returns>The xml response message.</returns>
        public string CRMPostLead(string listingId)
        {
            return listingId;
        }
    }
}
