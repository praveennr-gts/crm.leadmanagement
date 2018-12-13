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
        [OperationContract(Name = "CRMPostZtcLead"), WebInvoke(Method = "POST", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json,  UriTemplate = "/crmpostztclead")]
        ResponseMessage CRMPostZtcLead(ZtcLead ztcLead);
        
		/// <summary>
        ///  Method used for posting email leads
        /// </summary>
        /// <returns>The ResponseMessage json object.</returns>
        [OperationContract(Name = "CRMSubmitLead"), WebGet(ResponseFormat = WebMessageFormat.Json, UriTemplate = "/crmsubmitlead")]
        ResponseMessage CRMSubmitLead();

		/// <summary>
		///  Method used for indexing leads
		/// </summary>
		/// <returns>The ResponseMessage json object.</returns>
		[OperationContract(Name = "CRMIndexLead"), WebGet(ResponseFormat = WebMessageFormat.Json, UriTemplate = "/crmindexlead")]
		ResponseMessage CRMIndexLead();

         /// <summary>
        ///  Method used for submitting error lead code
        /// </summary>
        /// <returns>The ResponseMessage json object.</returns>
        [OperationContract(Name = "CRMSubmitErrorCode"), WebGet(ResponseFormat = WebMessageFormat.Json, UriTemplate = "/crmsubmiterrorcode")]
        ResponseMessage CRMSubmitErrorCode();

    }
}
