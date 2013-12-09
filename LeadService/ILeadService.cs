using System.ServiceModel;
using System.ServiceModel.Web;
using Gabriels.CRM.LeadService.Entities;


namespace Gabriels.CRM.LeadService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "ILeadService" in both code and config file together.
    [ServiceContract]
    public interface ILeadService
    {
        /// <summary>
        /// Method used for posting email leads
        /// </summary>
        /// <returns>The string message.</returns>
        [OperationContract(Name = "CRMPostLead"), WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Xml, UriTemplate = "/crmpostlead", BodyStyle = WebMessageBodyStyle.Wrapped)]
        ResponseMessage CRMPostLead();
        /// <summary>
        /// Testing
        /// </summary>
        /// <returns>The string message.</returns>
        [OperationContract(Name = "CRMTestLead"), WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, UriTemplate = "/crmtestlead", BodyStyle = WebMessageBodyStyle.Wrapped)]
        string CRMTestLead();
    }
}
