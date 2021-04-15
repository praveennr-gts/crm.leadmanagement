using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Transactions; // HACK Commenting out transaction
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadService.Entities;
using Gabriels.CRM.ModuleContainer;
using Gabriels.CRM.LeadService.Base;

namespace Gabriels.CRM.LeadService.DAL
{
	public static class LeadDAL
	{

		public static ResponseMessage ProcessLead(Lead lead)
		{
			return ProcessLeadData(lead.IdWebsite, lead.IdAccount, lead.Name, lead.Email, lead.Phone, lead.Message,
				lead.ContactIdAgent, lead.IdRecord, lead.IdUser, lead.SEOUrl, lead.Title, lead.Address, lead.PropertyThumbnail,
				lead.Channel, lead.PropertyType, lead.Bathroom, lead.Bedroom, lead.ListingPrice, (int)lead.RecordType, lead.RequestDateTime, lead.PropertyLink,
				appointmentType: lead.AppointmentType, isFromMobileApp: lead.IsFromMobileApp);
		}

		public static ResponseMessage ProcessLead(ZtcLead lead)
		{

			ResponseMessage message = ProcessLeadData(lead.IdWebsite, lead.IdAccount, lead.Name, lead.Email, lead.Phone, lead.Message,
				lead.ContactIdAgent, lead.IdRecord, 0, lead.SEOUrl, lead.Title, lead.Address, lead.PropertyThumbnail,
				lead.Channel, lead.PropertyType, lead.Bathroom, lead.Bedroom, lead.ListingPrice, 1, null, lead.SEOUrl, 36, lead.ContactDateTime);

			string strSqlProcedureLog = "";

			if (message.Success && message.IdLead > 0)
			{
				try
				{
					var parameters = new List<SqlParameter>
					{
						new SqlParameter("@IdAgent", lead.ContactIdAgent),
						new SqlParameter("@IdLead", message.IdLead ),
						new SqlParameter("@ActivityType", 30),
						new SqlParameter("@Comments", lead.SearchCriteria)
					};

					strSqlProcedureLog = "usp_CRM_AppendLeadActivity " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());

				}
				catch (Exception ex)
				{
					ExceptionLogger.LogException(new CRMException(String.Format("CRM LeadController DB Error: [{0}]", strSqlProcedureLog), ex));
					// We will return the original response message from the save lead, regardless of the success of saving the activity
				}

			}

			return message;
		}

		private static ResponseMessage ProcessLeadData(int idWebsite,
			int idAccount,
			string name,
			string email,
			string phone,
			string message,
			string contactIdAgent,
			string idRecord,
			int idUser,
			string seoUrl,
			string title,
			string address,
			string propertyThumbnail,
			string channel,
			string propertyType,
			string bathroom,
			string bedroom,
			decimal? listingPrice,
			int recordType,
			string requestDateTime,
			string propertyLink,
			int? idLeadType = null,
			string contactDateTime = null,
			string appointmentType = null,
			bool isFromMobileApp = false
		)
		{

			ResponseMessage result = new ResponseMessage() { Success = false, IdLead = -1, Message = "" };
			string strSqlProcedureLog = "";
			var parameters = new List<SqlParameter>
			{
				new SqlParameter("@IdWebsite", idWebsite),
				new SqlParameter("@IdAccount", idAccount),
				new SqlParameter("@Name", name),
				new SqlParameter("@Email", email),
				new SqlParameter("@Phone", phone),
				new SqlParameter("@Message", message),
				new SqlParameter("@ContactIdAgent", contactIdAgent),
				new SqlParameter("@IdRecord", idRecord),
				new SqlParameter("@IdUser", idUser),
				new SqlParameter("@SEOUrl", seoUrl),
				new SqlParameter("@Title", title),
				new SqlParameter("@Address", address),
				new SqlParameter("@PropertyThumbnail", propertyThumbnail),
				new SqlParameter("@Channel", channel),
				new SqlParameter("@PropertyType", propertyType),
				new SqlParameter("@Bathroom", bathroom),
				new SqlParameter("@Bedroom", bedroom),
				new SqlParameter("@ListingPrice", listingPrice),
				new SqlParameter("@RecordType", recordType),
				new SqlParameter("@RequestDateTime", requestDateTime),
				new SqlParameter("@PropertyLink", propertyLink),
				new SqlParameter("@DateCreated", contactDateTime),
				new SqlParameter("@AppointmentType", appointmentType),
				new SqlParameter("@IsFromMobileApp", isFromMobileApp ? 1 : 0),
			};

			if (idLeadType.HasValue)
			{
				parameters.Add(new SqlParameter("@IdLeadType", idLeadType.Value));
			}

			try
			{
				strSqlProcedureLog = "usp_CRM_SaveLead " + string.Join(" ,",
					parameters.Select(T => string.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());

				// HACK Commenting out transaction - enable once configuring distributed transaction issue has been resolved
				//using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
				{
					DataSet ds = DbHelperSQL.RunProcedure("usp_CRM_SaveLead", parameters.ToArray(), "Lead");

					if (ds != null && ds.Tables[0] != null)
					{
						int idLead = Convert.ToInt32(ds.Tables[0].Rows[0]["Result"]);
						if (idLead > 0)
						{
							result.IdLead = idLead;
							result.Success = true;
							result.Message = "Success";

							var indexTask = Container.Resolve<IContactsBL>().UpdatePartialByIdLeadAsync(idLead);

							indexTask.Wait();

							// HACK Commenting out transaction
							//transaction.Complete();
						}
						else
						{
							result.IdLead = -1;
							result.Success = false;
							result.Message = "DBError";
							ExceptionLogger.LogInfo(new CRMException(string.Format("CRM LeadController DB handled Error - no result for : [{0}]", strSqlProcedureLog)));
							//SendErrorNotification(errorId, strSqlProcedureLog);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("CRM LeadController DB Error: [{0}]", strSqlProcedureLog), ex));
				//SendErrorNotification(errorId, strSqlProcedureLog);

				result.IdLead = -1;
				result.Success = false;
				result.Message = "DBError";
			}

			return result;
		}

		private static void SendErrorNotification(string IdError, string Message)
		{
			try
			{
				SmtpClient smtpClient = MailUtility.GetSmtpClient(BaseConfiguration.SmtpPort, BaseConfiguration.SmtpHost);
				MailMessage mailMessage = MailUtility.GetMailMessage(BaseConfiguration.ErrorInfoEmail,
																	 string.Format("Failed Lead Error ID[{0}]", IdError),
																	 Message);

				//smtpClient.Send(mailMessage);

				smtpClient.SendCompleted += (S, E) =>
				{
					smtpClient.Dispose();
					mailMessage.Dispose();
				};
				smtpClient.SendAsync(mailMessage, null);

			}
			catch (Exception emailException)
			{
				ExceptionLogger.LogException(new CRMException(string.Format("Error notification email {0}[{1}]", IdError, Message), emailException));
			}
		}

	}
}
