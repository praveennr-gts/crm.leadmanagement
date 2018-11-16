using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.Web;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadService.Entities;
using Gabriels.CRM.LeadCore.Utilities;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.ModuleContainer;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace Gabriels.CRM.LeadService
{
    /// <summary>
    /// Lead service class.
    /// </summary>
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    [ServiceBehavior(ConcurrencyMode = ConcurrencyMode.Multiple, InstanceContextMode = InstanceContextMode.PerCall)]
    public class LeadService : ILeadService
    {
        //Current production 3.1.0
        //http://crm.service.gabriels.net/LeadService.svc/rest/crmsubmitlead?
        //callback=jQuery17203581513259079675_1392927518589&
        //RecordId=180-l-1182-cq2v5e&
        //UserName=todd&
        //UserEmail=tjerro%40gabriels.net&
        //UserMessage=Please%2C+ignore+this+lead&
        //UserPhone=2127410700&
        //PreferredContactMethod=&
        //DateTime1=&DateTime2=&DateTime3=&
        //Referrer=http%3A%2F%2Fwww.sothebysrealty.com%2Feng%2Fsales%2Fdetail%2F180-l-1182-cq2v5e%2Fthe-penthouse-at-the-pierre-hotel-upper-east-side-new-york-ny-10065&
        //RecipientAgentId=Elizabeth+Lee+Sample&
        //RecordType=Listing&
        //IdWebsite=180&
        //IdUser=0&_=1392927654199
        

        //TEST URL
        //http://crm-dev.service.gabriels.net/LeadService.svc/rest/crmsubmitlead?callback=jQuery17208462103156614837_1389302768665&RecordId=180-a-733-4014734&UserName=Brian&UserEmail=Brian%40yahoo.com&UserMessage=interested+in+contacting+you+%26amp%3Bamp%3B+setting+up+an+appoinment&UserPhone=&PreferredContactMethod=&DateTime1=&DateTime2=&DateTime3=&Referrer=http%3A%2F%2Fwww.sothebysrealty.com%2Feng%2Fassociates%2Fusa&RecipientAgentId=Wright+%26+Kelley&RecordType=Agent&IdWebsite=180&IdUser=0&_=1389302826287

        /// <summary>
        /// Method used for posting leads.
        /// </summary>
        /// <returns>The string response message.</returns>
        public ResponseMessage CRMPostZtcLead(ZtcLead ztcLead)
        {
			Debugger.Break();
	        try
			{
				if (ztcLead.IdWebsite > 0
					&& !String.IsNullOrEmpty(ztcLead.Name)
					&& !String.IsNullOrEmpty(ztcLead.Email)
					&& !String.IsNullOrEmpty(ztcLead.IdRecord))
				{
					return LeadController.ProcessLead(ztcLead);
				}
				
					DataContractJsonSerializer s = new DataContractJsonSerializer(typeof (ZtcLead));
					string ztcPosted = "";
					using (MemoryStream ms = new MemoryStream())
					{
						s.WriteObject(ms, ztcLead);
						ztcPosted = Encoding.Default.GetString(ms.ToArray());
					}
					ExceptionLogger.LogException(new CRMException(String.Format("Invalid ZTCLeadData {0}", ztcPosted)));
					return new ResponseMessage { Success = false, Message = "Invalid ZTCLeadData" };
				
				
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(ex));
				return new ResponseMessage { Success = false, Message = ex.Message };
			}
		}

        /// <summary>
        /// Method used for submitting leads
        /// </summary>
        /// <returns></returns>
        public ResponseMessage CRMSubmitLead()
        {
			System.Collections.Specialized.NameValueCollection postData = HttpContext.Current.Request.QueryString;
            
			return SetProcessLead(postData);
        }

	    public ResponseMessage CRMIndexLead()
	    {
		    try
		    {
				var idLead = Convert.ToInt32(HttpContext.Current.Request.QueryString["IdLead"]);

			    if (idLead <= 0) throw new Exception("Invalid IdLead!");

			    var indexTask = Container.Resolve<IContactsBL>().IndexByIdLeadAsync(idLead);

			    indexTask.Wait();

			    return new ResponseMessage { Success = true, IdLead = idLead, Message = "Success" };
		    }
		    catch (Exception ex)
		    {
				ExceptionLogger.LogException(new CRMException(ex));
				return new ResponseMessage { Success = false, Message = ex.Message };
		    }
	    }

	    public ResponseMessage CRMSubmitErrorCode()
        {
            string postInfo = "";
            string errorCode = "";
            string idWebsite = "";
            try
            {
                postInfo = HttpContext.Current.Request.QueryString.ToString();
                if (!String.IsNullOrEmpty(postInfo) && HttpContext.Current.Request.QueryString.HasKeys())
                {
                    errorCode = HttpContext.Current.Request.QueryString["ResponseCode"];
                    idWebsite = HttpContext.Current.Request.QueryString["IdWebsite"];
                    if(BaseConfiguration.Sites.Contains("|" + idWebsite + "|"))
                    {
                        if(!String.IsNullOrEmpty(errorCode) )
                        {
                            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@ResponseCode", errorCode),
                                                new SqlParameter("@IdWebsite", idWebsite)
                                            };
                            try
                            {
                                int rowsAffected = 0;
                                DbHelperSQL.RunProcedure("usp_CRM_LogFailedRequest", parameters, out rowsAffected);
                                return new ResponseMessage() { Success = true, IdLead = -1, Message = String.Format("{0}-inserted records {1}",errorCode, rowsAffected) };
                            
                            }
                            catch (Exception ex)
                            {
                                ExceptionLogger.LogException(new CRMException(String.Format("CRM CRMSubmitErrorCode {0}", errorCode), ex));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("LeadService CRMSubmitLead parsing lead data ", ex));
                return new ResponseMessage() { Success = false, IdLead = -1, Message = "ParsingError" };
            }
            return new ResponseMessage() { Success = true, IdLead = -1, Message = errorCode };

        }

        private ResponseMessage SetProcessLead(System.Collections.Specialized.NameValueCollection postData) {
            string postInfo = "";
            try
            {
                postInfo = postData.ToString();

                //lets leave the service if the site is not found in the list
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException("LeadService SetProcessLead parsing lead data ", ex));
                return new ResponseMessage() { Success = false, IdLead = -1, Message = "ParsingError" };
            }
            Lead lead = new Lead { LeadDataRaw = postInfo };

            if (!lead.Valid(postData))
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Invalid Lead - Valid() returns false for :{0}", postInfo)), true);
                return new ResponseMessage() { Success = false, IdLead = -1, Message = "InvalidLeadData" };
            }
            try
            {
                lead.SetLead(postData);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Set Lead PostInfo:{0}", postInfo), ex), true);
                return new ResponseMessage() { Success = false, IdLead = -1, Message = "ParsingError" };
            }
            return LeadController.ProcessLead(lead);
        }
    }
}
