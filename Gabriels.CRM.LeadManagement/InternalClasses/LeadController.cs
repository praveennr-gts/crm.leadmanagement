using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.ModuleContainer;
using LeadManagement.InternalClasses;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Gabriels.CRM.LeadManagement
{
	public static class LeadController
	{
		#region Authorization

		public static IAuthorizationManager AuthorizationManager => Container.Resolve<IAuthorizationManager>();

		#endregion
		
		public static bool DeleteLead(int idLead, int idContact, bool markAsSpam = false)
		{
			var idAppUser = AuthenticationManager.CurrentUser.IdAppUser;
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAppUser", idAppUser),
				new SqlParameter("@IdLead", idLead),
				new SqlParameter("@MarkSpam", markAsSpam ? 'Y' : 'N'),
				new SqlParameter("@RemoveContact", idContact != 0 ? 'Y' : 'N'),
				new SqlParameter("@IdContact ", idContact)
			};
			try
			{
				DbHelperSQL.RunProcedure("usp_CRM_DeleteLead", parameters, out var rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"Delete Lead {idLead} {(idContact == 0 ? " - with contact" : string.Empty)}",
					ex));
			}

			return false;
		}

		// This method is not used anywhere else. It can be removed after confirmation.
		[Obsolete]
		public static List<SavedEntry> GetSavedEntries(EntryType Type, int IdUser, Website Website)
		{
			List<SavedEntry> entries = new List<SavedEntry>();
			SqlParameter[] parameters = {
											new SqlParameter("@IdUser", IdUser),
											new SqlParameter("@IdWebsite", Website.IdWebsite),
											new SqlParameter("@EntryType", (Type == EntryType.Listing)?"Listing":"Search")
										};
			try
			{
				DataSet result = DbHelperSQL.RunProcedure("usp_CRM_GetSavedEntries", parameters, (Type == EntryType.Listing) ? "Listing" : "Search");
				entries.AddRange(from DataRow row in result.Tables[0].Rows select new SavedEntry(row, Type, Website));
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("GetSavedEntries IdUser={0} IdWebsite={1}", IdUser, Website.IdWebsite), ex));

			}
			return entries;
		}

		// This method is not used anywhere else. It can be removed after confirmation.
		[Obsolete]
		public static List<Activity> GetLeadActivities(int IdLead)
		{
			List<Activity> activities = new List<Activity>();
			SqlParameter[] parameters = {
											new SqlParameter("@IdLead", IdLead)
										};
			try
			{
				DataSet activitiesData = DbHelperSQL.RunProcedure("usp_CRM_GetLeadActivities", parameters, "Activities");
				if (activitiesData != null)
				{
					activities.AddRange(from DataRow record in activitiesData.Tables[0].Rows select new Activity(record));

				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("GetLeadActivities Lead {0}", IdLead), ex));
			}
			return activities;
		}

		// This method is not used anywhere else. It can be removed after confirmation.
		[Obsolete]
		public static List<ContactListing> GetContactListings(int IdLead, Website Website)
		{
			List<ContactListing> contactListings = new List<ContactListing>();
			if (IdLead > 0)
			{
				SqlParameter[] parameters = {
											new SqlParameter("@IdLead", IdLead )
										};
				try
				{
					DataSet listings = DbHelperSQL.RunProcedure("usp_CRM_GetContactListings", parameters, "ContactedListings");
					if (listings != null)
					{
						contactListings.AddRange(from DataRow record in listings.Tables[0].Rows select new ContactListing(record, Website.WebsiteUrl));
					}
				}
				catch (Exception ex)
				{
					ExceptionLogger.LogException(new CRMException(String.Format("LeadConteroller GetContactListings  IdLead={0}", IdLead), ex));
				}
			}

			return contactListings;
		}

		public static Tuple<int, int> ConvertPortfolioUserToLead(int IdUser)
		{
			var currentUser = AuthenticationManager.CurrentUser;

			int IdAccount = currentUser.IdAccount;
			int IdAccountGroup = currentUser.IdAccountGroup;
			int IdWebsite = currentUser.Website.IdWebsite;

			int idLead = -1;
			int idContact = -1;
			//TODO: procedure for getting registered users
			SqlParameter[] parameters = {
											new SqlParameter("@IdUser", IdUser),
											new SqlParameter("@IdWebsite", IdWebsite),
											new SqlParameter("@IdAccount", IdAccount),
											new SqlParameter("@IdAccountGroup", IdAccountGroup)
										 };
			try
			{
				DataSet lead = DbHelperSQL.RunProcedure("usp_CRM_ConvertMyPortfolioUserToLead", parameters, "Lead");
				if (lead != null)
				{
					DataRow r = lead.Tables[0].Rows[0];

					idLead = Convert.ToInt32(r["IdLead"]);
					idContact = Convert.ToInt32(r["IdContact"]);
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("ConvertPortfolioUserToLead:{0}", IdUser), ex));
			}

			return new Tuple<int, int>(idLead, idContact);
		}

		// This method is not used anywhere else. It can be removed after confirmation.
		[Obsolete]
		public static int CreateOpenHouseLead(Website Website,
			 int IdAccount,
			 int IdAccountGroup,
			 string Name,
			 string Email,
			 string Phone,
			 string IdRecord)
		{
			//TODO: Should we use usp_CRM_SaveLead procedure? Anyway I am passing all the parameters 
			//TODO: that we possible can have on the register form.

			return 1;
		}

		public static List<KeyValuePair<string, string>> GetLeadFlag(int IdAccount, int IdAccountGroup)
		{

			List<KeyValuePair<string, string>> leadFlag = new List<KeyValuePair<string, string>>();
			SqlParameter[] parameters = {
												new SqlParameter("@IdAccountGroup", IdAccountGroup),
												new SqlParameter("@IdAccount", IdAccount)
											};
			try
			{
				DataSet dealSSet = DbHelperSQL.RunProcedure("usp_Configuration_LeadFlag", parameters, "deals");
				if (dealSSet != null)
				{
					leadFlag.AddRange(from DataRow record in dealSSet.Tables[0].Rows select new KeyValuePair<string, string>(Convert.ToString(record["LabelClass"]), Convert.ToString(record["LeadFlag"])));
				}

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(String.Format("CRM GetLeadFlag for {0}-{1} Error ", IdAccount, IdAccountGroup), ex));

			}
			return leadFlag;

		}

		public static bool SaveCustomerAccountHealthSurvey(int IdLead,
			int RatingOverall,
			string CommentsOverall,
			int RatingAffinity,
			string CommentsAffinity,
			int RatingXcelerate,
			string CommentsXcelerate,
			int RatingCustomerService,
			string CommentsCustomerService)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			string IdUser = currentUser.IdUser;
			string strSqlProcedureLog = string.Empty;
			bool result = false;
			SqlParameter[] parameters = {
											new SqlParameter("@IdLead", IdLead),
											new SqlParameter("@CreatedBy", IdUser),
											new SqlParameter("@RatingOverall", RatingOverall),
											new SqlParameter("@CommentsOverall", CommentsOverall),
											new SqlParameter("@RatingAffinity", RatingAffinity),
											new SqlParameter("@CommentsAffinity", CommentsAffinity),
											new SqlParameter("@RatingXcelerate", RatingXcelerate),
											new SqlParameter("@CommentsXcelerate", CommentsXcelerate),
											new SqlParameter("@RatingCustomerService", RatingCustomerService),
											new SqlParameter("@CommentsCustomerService", CommentsCustomerService)

										};


			try
			{
				strSqlProcedureLog = "usp_GTS_SaveCustomerAccountHealthSurvey " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
				DbHelperSQL.RunProcedure("usp_GTS_SaveCustomerAccountHealthSurvey", parameters.ToArray(), "Survey");
				result = true;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("SaveCustomerAccountHealthSurvey DB ERROR  [{0}]", strSqlProcedureLog), ex));
			}

			return result;

		}

		public static LogMPSEmail GetMPSEmailById(int idEmail)
		{

			SqlParameter[] parameters = {
											   new SqlParameter("@IdLogMPSEmail", idEmail)
										   };
			try
			{
				DataSet logemail = DbHelperSQL.RunProcedure("usp_CRM_GetLogMPSEmailById", parameters, "emails");
				if (logemail != null && logemail.Tables.Count > 0 && logemail.Tables[0].Rows.Count > 0)
				{
					LogMPSEmail email = new LogMPSEmail(logemail.Tables[0].Rows[0]);
					return email;
				}

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("CRM  Calling GetMPSEmailById for {0} Error ", idEmail), ex));
			}

			return null;
		}
	}
}