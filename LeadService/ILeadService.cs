using System.ServiceModel;
using System.ServiceModel.Web;


namespace LeadService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "ILeadService" in both code and config file together.
    [ServiceContract]
    public interface ILeadService
    {
        /// <summary>
        /// Method used for posting leads by dtx.
        /// </summary>
        /// <param>listingId</param>
        /// <returns>The xml response message.</returns>
        [OperationContract(Name = "CRMPostLead"), WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Xml, UriTemplate = "/crmpostlead/{listingId}", BodyStyle = WebMessageBodyStyle.Wrapped)]
        string CRMPostLead(string listingId);
    }
}
