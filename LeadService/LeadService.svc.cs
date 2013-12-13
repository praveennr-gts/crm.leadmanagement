using System;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.Web;
using Gabriels.CRM.LeadService;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadService.Entities;
using Gabriels.CRM.LeadCore;

namespace Gabriels.CRM.LeadService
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
        /// <returns>The string response message.</returns>
        public ResponseMessage CRMPostLead()
        {
            //Debugger.Break();
            string postInfo = "";
            try
            {
                postInfo = HttpContext.Current.Request.Form.ToString();
            }
            catch(Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("LeadService CRMPostLead paring post info", ex));
                return new ResponseMessage() { Success = false, IdLead = -1, Message = "ParsingError" };
            }
            
            Lead lead = new Lead();
            if(!lead.Valid(postInfo))
                return new ResponseMessage() { Success = false, IdLead = -1, Message = "InvalidLeadData" };

            lead.SetLead(System.Web.HttpUtility.UrlDecode(postInfo));

            //TODO we may want to return the leadId for reference? Do users care about that?

            return LeadController.ProcessLead(lead);
            
        }
        /// <summary>
        /// testing lead
        /// </summary>
        /// <returns></returns>
        public ResponseMessage CRMSubmitLead()
        {
            //Debugger.Break();
            string postInfo = "";
            try
            {
                postInfo = HttpContext.Current.Request.QueryString.ToString();
                //lets leave the service if the site is not found in the list
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("LeadService CRMSubmitLead parsing lead data ", ex));
                return new ResponseMessage() { Success = false, IdLead=-1, Message="ParsingError"};
            }

            Lead lead = new Lead();
            
            if (!lead.Valid(postInfo))
                return new ResponseMessage() { Success = false, IdLead = -1, Message = "InvalidLeadData - local?" };
            try
            {
                lead.SetLead(System.Web.HttpUtility.UrlDecode(postInfo));
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("Set Lead", ex));
                return new ResponseMessage() { Success = false, IdLead = -1, Message = "ParsingError" };
            }
            
           
            return LeadController.ProcessLead(lead);
           
        }
    }
}
