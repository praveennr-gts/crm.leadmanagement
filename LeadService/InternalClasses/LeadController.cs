using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.LeadService.Entities;
using System.Net.Mail;
using System.Transactions;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadService
{
	public static class LeadController
	{
		public static ResponseMessage ProcessLead(Lead Lead)
		{

			ResponseMessage result = new ResponseMessage() { Success = false, IdLead = -1, Message = "" };
			string strSqlProcedureLog = "";
			string errorId = "";
			var parameters = new List<SqlParameter>
                                        {
                                            new SqlParameter("@IdWebsite", Lead.IdWebsite),
                                            new SqlParameter("@IdAccount", Lead.IdAccount),
                                            new SqlParameter("@Name", Lead.Name),
                                            new SqlParameter("@Email", Lead.Email),
                                            new SqlParameter("@Phone", Lead.Phone),
                                            new SqlParameter("@Message", Lead.Message),
                                            new SqlParameter("@ContactIdAgent", Lead.ContactIdAgent),
                                            new SqlParameter("@IdRecord", Lead.IdRecord),
                                            new SqlParameter("@IdUser", Lead.IdUser),
                                            new SqlParameter("@SEOUrl", Lead.SEOUrl),
                                            new SqlParameter("@Title", Lead.Title),
                                            new SqlParameter("@Address", Lead.Address),
                                            new SqlParameter("@PropertyThumbnail", Lead.PropertyThumbnail),
                                            new SqlParameter("@Channel", Lead.Channel),
                                            new SqlParameter("@ListingPrice", Lead.ListingPrice),
                                            new SqlParameter("@RecordType", (int)Lead.RecordType),
                                            new SqlParameter("@RequestDateTime", Lead.RequestDateTime),
                                            new SqlParameter("@PropertyLink", Lead.PropertyLink),
                                        };

			if (Lead.IdLeadType.HasValue)
			{
				parameters.Add(new SqlParameter("@IdLeadType", Lead.IdLeadType.Value));
			}

			try
			{
				strSqlProcedureLog = "usp_CRM_SaveLead " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());

				using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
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

							var indexTask = Container.Resolve<IContactsBL>().IndexByIdLeadAsync(idLead);

							indexTask.Wait();

							transaction.Complete();
						}
						else
						{
							result.IdLead = -1;
							result.Success = false;
							result.Message = "DBError";
							errorId = ExceptionLogger.LogException(new CRMException(String.Format("CRM LeadController DB handled Error - no result for : [{0}]", strSqlProcedureLog)), true);
							//SendErrorNotification(errorId, strSqlProcedureLog);
						}
					}
				}
			}
			catch (Exception ex)
			{
				errorId = ExceptionLogger.LogException(new CRMException(String.Format("CRM LeadController DB Error: [{0}]", strSqlProcedureLog), ex), true);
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
																	 String.Format("Failed Lead Error ID[{0}]", IdError),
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
