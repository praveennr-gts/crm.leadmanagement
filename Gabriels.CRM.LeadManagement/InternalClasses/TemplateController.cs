using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadManagement
{
	public static class TemplateController
	{
		#region Move EmailTemplate Group
		public static bool MoveEmailTemplateGroup(string IdEmailTemplates, int IdEmailTemplateGroup)
		{
			SqlParameter[] parameters = new SqlParameter[]
											{
												new SqlParameter("@IdEmailTemplateGroup", IdEmailTemplateGroup),
												new SqlParameter("@IdEmailTemplates", IdEmailTemplates)

											};
			try
			{
				int rowsAffected = 0;
				DbHelperSQL.RunProcedure("usp_CRM_MoveEmailTemplateGroup", parameters, out rowsAffected);
				return (rowsAffected > 0);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("Update EmailTemplate IdEmailTemplates {0} Move to Group {1} ", IdEmailTemplates, IdEmailTemplateGroup), ex));
			}
			return false;
		}
		#endregion
		#region Get Template Listing Sections
		public static List<TemplateListingSection> GetEmailTemplateListingSection()
		{
			List<TemplateListingSection> templateListingSection = new List<TemplateListingSection>();
			SqlParameter[] parameters = new SqlParameter[] { };

			try
			{
				DataSet sections = DbHelperSQL.RunProcedure("usp_Listing_GetEmailTemplateListingSection", parameters, "Templates");
				if (sections != null && sections.Tables.Count > 0)
				{
					templateListingSection.AddRange(from DataRow record in sections.Tables[0].Rows select new TemplateListingSection(record));
				}

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException("CRM User GetEmailTemplateListingSection for {0} Error ", ex));

			}
			return templateListingSection;
		}
		#endregion
		#region Get Template Groups
		public static List<KeyValuePair<string, int>> GetEmailTemplateGroups()
		{
			var currentUser = AuthenticationManager.CurrentUser;
			int IdAppUser = currentUser.IdAppUser;
			int IdAccount = currentUser.CurrentContext.IdAccount;
			int IdAccountGroup = currentUser.CurrentContext.IdAccountGroup;
			string IdAgent = currentUser.CurrentContext.IdAgent;

			List<KeyValuePair<string, int>> templateGroups = new List<KeyValuePair<string, int>>();
			SqlParameter[] parameters = new SqlParameter[]
											{
												new SqlParameter("@IdAccountGroup", IdAccountGroup),
												new SqlParameter("@IdAccount", IdAccount),
												new SqlParameter("@IdAgent", IdAgent)
											};
			try
			{
				DataSet tblTemplates = DbHelperSQL.RunProcedure("usp_CRM_GetEmailTemplateGroup", parameters, "Templates");
				if (tblTemplates != null)
				{
					templateGroups.AddRange(from DataRow record in tblTemplates.Tables[0].Rows
											select new KeyValuePair<string, int>(Convert.ToString(record["Name"]), Convert.ToInt32(record["IdEmailTemplateGroup"])));
				}

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(String.Format("CRM User Retrieving template groups for {0} Error ", IdAccount), ex));

			}
			return templateGroups;

		}

		#endregion
		
		#region Delete Template
		public static bool DeleteTemplate(int IdEmailTemplate)
		{
			SqlParameter[] parameters = new SqlParameter[]
										{
											new SqlParameter("@IdEmailTemplate", IdEmailTemplate)};
			try
			{
				int rowsAffected = 0;
				DbHelperSQL.RunProcedure("usp_CRM_DeleteEmailTemplate", parameters, out rowsAffected);
				return (rowsAffected > 0);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("Delete Template {0} ", IdEmailTemplate), ex));
			}
			return false;

		}
		#endregion

		public static List<string> GetEmailTemplateTokens(int IdAccount, int IdAccountGroup)
		{
			List<string> tokens = new List<string>();
			SqlParameter[] parameters = new SqlParameter[]
											{
												new SqlParameter("@IdAccount", IdAccount),
												new SqlParameter("@IdAccountGroup", IdAccountGroup),

											};
			try
			{
				DataSet templatetokens = DbHelperSQL.RunProcedure("usp_CRM_GetEmailTemplateToken", parameters, "TemplateTokens");
				if (templatetokens.Tables.Count > 0)
				{
					DataRowCollection rows = templatetokens.Tables[0].Rows;
					//the id is unique identifier we should have one contact
					if (rows.Count > 0)
					{
						tokens.AddRange(from DataRow record in rows select record["Token"].ToString());
					}
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(String.Format("CRM User Retrieving tokens for {0} Error ", IdAccount), ex));

			}
			return tokens;
		}

		#region EventTemplateAssociation
		public static bool AddEventTemplateAssociation(int IdEventType, int IdEmailTemplate)
		{

			var currentUser = AuthenticationManager.CurrentUser;
			int IdAccount = currentUser.CurrentContext.IdAccount;
			int IdAccountGroup = currentUser.CurrentContext.IdAccountGroup;

			SqlParameter[] parameters = new SqlParameter[]
											{
												new SqlParameter("@IdAccountGroup", IdAccountGroup),
												new SqlParameter("@IdAccount", IdAccount),
												new SqlParameter("@IdEventType", IdEventType),
												new SqlParameter("@IdEmailTemplate", IdEmailTemplate)
											  };
			try
			{
				int rowsAffected = 0;
				DbHelperSQL.RunProcedure("usp_CRM_CreateEventTemplateAssociation", parameters, out rowsAffected);
				return (rowsAffected > 0);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("AddEventTemplateAssociation IdEventType {0}", IdEventType), ex));
			}
			return false;
		}
		public static List<EventTemplateAssociation> GetEventTemplateAssociations()
		{

			var currentUser = AuthenticationManager.CurrentUser;
			int IdAppUser = currentUser.IdAppUser;
			int IdAccount = currentUser.CurrentContext.IdAccount;
			int IdAccountGroup = currentUser.CurrentContext.IdAccountGroup;

			List<EventTemplateAssociation> templates = new List<EventTemplateAssociation>();
			SqlParameter[] parameters = new SqlParameter[]
											{
												new SqlParameter("@IdAccountGroup", IdAccountGroup),
												new SqlParameter("@IdAccount", IdAccount)
											};
			try
			{
				DataSet eventAssociations = DbHelperSQL.RunProcedure("usp_CRM_GetEventTemplateAssociation", parameters, "eventassociations");
				if (eventAssociations != null)
				{
					templates.AddRange(from DataRow record in eventAssociations.Tables[0].Rows select new EventTemplateAssociation(record));
				}

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(String.Format("CRM User Retrieving templates for {0} Error ", IdAccount), ex));

			}
			return templates;

		}

		#endregion
	}
}