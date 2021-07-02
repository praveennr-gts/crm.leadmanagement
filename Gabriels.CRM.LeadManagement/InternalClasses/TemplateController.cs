using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Gabriels.CRM.LeadManagement
{
	public static class TemplateController
	{
		public static List<TemplateListingSection> GetEmailTemplateListingSection()
		{
			var templateListingSection = new List<TemplateListingSection>();
			var parameters = new IDataParameter[] { };

			try
			{
				var sections = DbHelperSQL.RunProcedure("usp_Listing_GetEmailTemplateListingSection", parameters,
					"Templates");
				if (sections != null && sections.Tables.Count > 0)
				{
					templateListingSection.AddRange(from DataRow record in sections.Tables[0].Rows
						select new TemplateListingSection(record));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("CRM User GetEmailTemplateListingSection for Error ",
					ex));
			}

			return templateListingSection;
		}

		public static bool DeleteEmailTemplate(int idEmailTemplate)
		{
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdEmailTemplate", idEmailTemplate)
			};

			try
			{
				DbHelperSQL.RunProcedure("usp_CRM_DeleteEmailTemplate", parameters, out var rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException($"Delete Template {idEmailTemplate} ", ex));
			}

			return false;
		}

		public static List<KeyValuePair<string, int>> GetEmailTemplateGroups()
		{
			var currentUser = AuthenticationManager.CurrentUser;
			var idAccount = currentUser.CurrentContext.IdAccount;
			var idAccountGroup = currentUser.CurrentContext.IdAccountGroup;
			var idAgent = currentUser.CurrentContext.IdAgent;

			var templateGroups = new List<KeyValuePair<string, int>>();
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAccountGroup", idAccountGroup),
				new SqlParameter("@IdAccount", idAccount),
				new SqlParameter("@IdAgent", idAgent)
			};

			try
			{
				var tblTemplates = DbHelperSQL.RunProcedure("usp_CRM_GetEmailTemplateGroup", parameters, "Templates");
				if (tblTemplates != null)
				{
					templateGroups.AddRange(from DataRow record in tblTemplates.Tables[0].Rows
						select new KeyValuePair<string, int>(Convert.ToString(record["Name"]),
							Convert.ToInt32(record["IdEmailTemplateGroup"])));
				}

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"CRM User Retrieving template groups for {idAccount} Error ",
					ex));
			}

			return templateGroups;
		}

		public static bool MoveEmailTemplateGroup(string idEmailTemplates, int idEmailTemplateGroup)
		{
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdEmailTemplateGroup", idEmailTemplateGroup),
				new SqlParameter("@IdEmailTemplates", idEmailTemplates)
			};

			try
			{
				DbHelperSQL.RunProcedure("usp_CRM_MoveEmailTemplateGroup", parameters, out var rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"Update EmailTemplate IdEmailTemplates {idEmailTemplates} Move to Group {idEmailTemplateGroup} ",
					ex));
			}

			return false;
		}

		public static bool AddEventTemplateAssociation(int idEventType, int idEmailTemplate)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			var idAccount = currentUser.CurrentContext.IdAccount;
			var idAccountGroup = currentUser.CurrentContext.IdAccountGroup;

			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAccountGroup", idAccountGroup),
				new SqlParameter("@IdAccount", idAccount),
				new SqlParameter("@IdEventType", idEventType),
				new SqlParameter("@IdEmailTemplate", idEmailTemplate)
			};

			try
			{
				DbHelperSQL.RunProcedure("usp_CRM_CreateEventTemplateAssociation", parameters, out var rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException($"AddEventTemplateAssociation IdEventType {idEventType}",
					ex));
			}

			return false;
		}

		public static List<EventTemplateAssociation> GetEventTemplateAssociations()
		{
			var currentUser = AuthenticationManager.CurrentUser;
			var idAccount = currentUser.CurrentContext.IdAccount;
			var idAccountGroup = currentUser.CurrentContext.IdAccountGroup;

			var templates = new List<EventTemplateAssociation>();
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAccountGroup", idAccountGroup),
				new SqlParameter("@IdAccount", idAccount)
			};
			try
			{
				var eventAssociations = DbHelperSQL.RunProcedure("usp_CRM_GetEventTemplateAssociation", parameters,
					"eventassociations");
				if (eventAssociations != null)
				{
					templates.AddRange(from DataRow record in eventAssociations.Tables[0].Rows
						select new EventTemplateAssociation(record));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException($"CRM User Retrieving templates for {idAccount} Error ",
					ex));
			}

			return templates;
		}
	}
}
