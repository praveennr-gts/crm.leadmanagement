using System;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.Text;
using System.Web;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadService.Base;
using Gabriels.CRM.LeadService.BL;
using Gabriels.CRM.LeadService.DAL;
using Gabriels.CRM.LeadService.Entities;

namespace Gabriels.CRM.LeadService
{
	/// <summary>
	/// Lead service class.
	/// </summary>
	[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
	[ServiceBehavior(ConcurrencyMode = ConcurrencyMode.Multiple, InstanceContextMode = InstanceContextMode.PerCall)]
	public partial class LeadService : ILeadService
	{
		/*	Current production 3.1.0
			http://crm.service.gabriels.net/LeadService.svc/rest/crmsubmitlead?
			callback=jQuery17203581513259079675_1392927518589&
			RecordId=180-l-1182-cq2v5e&
			UserName=todd&
			UserEmail=tjerro%40gabriels.net&
			UserMessage=Please%2C+ignore+this+lead&
			UserPhone=2127410700&
			PreferredContactMethod=&
			DateTime1=&DateTime2=&DateTime3=&
			Referrer=http%3A%2F%2Fwww.sothebysrealty.com%2Feng%2Fsales%2Fdetail%2F180-l-1182-cq2v5e%2Fthe-penthouse-at-the-pierre-hotel-upper-east-side-new-york-ny-10065&
			RecipientAgentId=Elizabeth+Lee+Sample&
			RecordType=Listing&
			IdWebsite=180&
			IdUser=0&_=1392927654199

			TEST URL
			http://crm-dev.service.gabriels.net/LeadService.svc/rest/crmsubmitlead?callback=jQuery17208462103156614837_1389302768665&RecordId=180-a-733-4014734&UserName=Brian&UserEmail=Brian%40yahoo.com&UserMessage=interested+in+contacting+you+%26amp%3Bamp%3B+setting+up+an+appoinment&UserPhone=&PreferredContactMethod=&DateTime1=&DateTime2=&DateTime3=&Referrer=http%3A%2F%2Fwww.sothebysrealty.com%2Feng%2Fassociates%2Fusa&RecipientAgentId=Wright+%26+Kelley&RecordType=Agent&IdWebsite=180&IdUser=0&_=1389302826287
		*/

		// --- Interface implementations --------

		/// <summary>
		/// Method used for posting leads from Zillow.
		/// </summary>
		/// <returns>The string response message.</returns>
		public ResponseMessage CRMPostZtcLead(ZtcLead ztcLead)
		{
			string ztcPosted = "";
			try
			{
				DataContractJsonSerializer jsonSerializer = new DataContractJsonSerializer(typeof(ZtcLead));				
				using (MemoryStream ms = new MemoryStream())
				{
					jsonSerializer.WriteObject(ms, ztcLead);
					ztcPosted = Encoding.Default.GetString(ms.ToArray());
				}
				ExceptionLogger.LogInfo(new CRMException(String.Format("ZTCLeadData {0}", ztcPosted)));
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("CRMPostZtcLead", ex));
				// we should try to process lead anyways
			}

			try
			{				

				if (ztcLead.IdWebsite > 0
					&& !String.IsNullOrEmpty(ztcLead.Name)
					&& !String.IsNullOrEmpty(ztcLead.Email)
					&& !String.IsNullOrEmpty(ztcLead.IdRecord))
				{
					return LeadDAL.ProcessLead(ztcLead);
				}

				ExceptionLogger.LogInfo(new CRMException(String.Format("Invalid ZTCLeadData {0}", ztcPosted)));

				return new ResponseMessage { Success = false, Message = "Invalid ZTCLeadData" };

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException($"ZTCLeadData {ztcPosted}", ex));
				return new ResponseMessage { Success = false, Message = ex.Message };
			}
		}

		/// <summary>
		/// Method used for submitting leads
		/// </summary>
		/// <returns></returns>
		public ResponseMessage CRMSubmitLead()
		{
			var response = new ResponseMessage() {Success = false, IdLead = -1};
			var reqQueryStr = HttpContext.Current.Request.QueryString;
			var reqUserAgentHeader = HttpContext.Current.Request.UserAgent;

			try
			{
				ExceptionLogger.LogInfo(new CRMException($"LeadData {reqQueryStr}"));
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("Logging LeadData exception", ex));
				// we should try to process lead anyways
			}

			try
			{
				if (!Validate(reqQueryStr))
				{
					throw new HttpRequestValidationException("InvalidLeadData");
				}

				var lead = new LeadBL
				{
					Lead = {LeadDataRaw = reqQueryStr.ToString()} // TODO ...perhaps serialize the object
				};

				lead.GetDataFromQueryString(reqQueryStr).GetDataFromUserAgent(reqUserAgentHeader);
				response = lead.ProcessLead();
			}
			catch (Exception ex)
			{
				const string message = "Could not process the request!";
				ExceptionLogger.LogException(new CRMException($"{message} - LeadData [{reqQueryStr}]", ex));
				response.Message = $"{message} {Environment.NewLine} {ex.Message}";
			}

			return response;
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
					if (BaseConfiguration.Sites.Contains(idWebsite))
					{
						if (!String.IsNullOrEmpty(errorCode))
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
								return new ResponseMessage() { Success = true, IdLead = -1, Message = String.Format("{0}-inserted records {1}", errorCode, rowsAffected) };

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

		// --- Methods --------------------------

		private bool Validate(NameValueCollection postData)
		{
			try
			{
				if (!postData.HasKeys() ||
					!postData.AllKeys.Contains(RequestKeys.IdRecord) ||
					!postData.AllKeys.Contains(RequestKeys.Name) ||
					!postData.AllKeys.Contains(RequestKeys.Email) ||
					!postData.AllKeys.Contains(RequestKeys.ContactAgentId) ||
					!postData.AllKeys.Contains(RequestKeys.IdWebsite))
				{
					return false;
				}

				if (!BaseConfiguration.Sites.Contains(postData[RequestKeys.IdWebsite]))
				{
					return false;
				}

				return true;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException($"{postData} - Validate() function error", ex));
				return false;
			}

		}

	}
}
