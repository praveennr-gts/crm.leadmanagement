using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.ModuleContainer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

// ReSharper disable once CheckNamespace
namespace Gabriels.CRM.LeadManagement
{
	using Gabriels.CRM.Common.Entities.Enums;

	[SuppressMessage("ReSharper", "CoVariantArrayConversion")]
    public static class CampaignController
    {
        #region Authorization

        public static IAuthorizationManager AuthorizationManager => Container.Resolve<IAuthorizationManager>();

        #endregion

        public static QueueDripEmailPending GetQueueDripEmailPending(int idCampaign)
        {
            if (!AuthorizationManager.IsUserAuthorized(PermissionKey.ViewMassEmailDetails))
                return null;

            IDataParameter[] parameters =
            {
                new SqlParameter("@IdCampaign", idCampaign)
            };

            try
            {
                var dripEmail = DbHelperSQL.RunProcedure("usp_CRM_GetQueueDripEmailPending", parameters, "DripEmail");
                if (dripEmail != null && dripEmail.Tables.Count > 0 && dripEmail.Tables[0].Rows.Count > 0)
                {
                    return new QueueDripEmailPending(dripEmail.Tables[0].Rows[0]);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException($"Retrieving GetQueueDrip IdDripEmail {idCampaign} Error", ex));
            }

            return null;
        }

        #region UpdateDripEmail subject and body for peding campaigns

        public static bool UpdateQueueDripEmail(int idDripEmail, string subject, string body)
        {
            var parameters = new[]
            {
                new SqlParameter("@IdDripEmail", idDripEmail),
                //new SqlParameter("@AuthenticationToken",AuthenticationToken),
                new SqlParameter("@Body", body),
                new SqlParameter("@Subject", subject)
            };

            try
            {
                int rowsAffected;
                DbHelperSQL.RunProcedure("usp_CRM_UpdateQueueDripEmail", parameters, out rowsAffected);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException($"Update UpdateQueueDripEmail (body or subject) {idDripEmail}", ex));
            }

            return false;
        }

        #endregion

        #region UpdateDripEmailStatus - approve/reject

        public static bool UpdateDripEmailStatus(int idDripEmail, int processStatus)
        {
            SqlParameter[] parameters = new[]
            {
                new SqlParameter("@IdDripEmail", idDripEmail),
                new SqlParameter("@ProcessStatus", processStatus)
            };

            try
            {
                int rowsAffected;
                DbHelperSQL.RunProcedure("usp_Utility_UpdateDripEmailStatus", parameters, out rowsAffected);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException($"Update Drip Status (approve or reject) {idDripEmail}", ex));
            }

            return false;
        }

        #endregion

        #region Update Campaign

        /// <summary>
        /// Enables/Disables campaign 
        /// </summary>
        /// <param name="idCampaign"></param>
        /// <param name="type"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public static bool UpdateCampaignStatus(int idCampaign, CampaignType type, bool status)
        {
            var active = status ? 'Y' : 'N';
            var parameters = new[]
            {
                new SqlParameter("@IdAppUserContext", AuthenticationManager.CurrentUser.CurrentContext.IdAppUserContext),
                new SqlParameter("@IdCampaign", idCampaign),
                new SqlParameter("@Active", active)
            };

            try
            {
                int rowsAffected;
                DbHelperSQL.RunProcedure("usp_CRM_UpdateCampaign", parameters, out rowsAffected);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException($"Update Campaign {idCampaign}", ex));
            }

            return false;
        }

        #endregion


        #region Get Campaigns

        /// <summary>
        /// Gets all campaigns by idUser or idAccount (for broker)
        /// </summary>
        /// <returns></returns>
        public static List<ListingSearchCampaign> GetListingSearches()
        {
            var currentUser = AuthenticationManager.CurrentUser;

            var lstSearches = new List<ListingSearchCampaign>();

            var parameters = new[]
            {
                new SqlParameter("@IdAppUserContext", currentUser.CurrentContext.IdAppUserContext),
                new SqlParameter("@IdCampaignType", (int) CampaignType.ListingSearch)
            };

            try
            {
                var searches = DbHelperSQL.RunProcedure("usp_CRM_GetCampaigns", parameters, "Searches");
                if (searches != null)
                {
                    lstSearches.AddRange(from DataRow record in searches.Tables[0].Rows
                        select new ListingSearchCampaign(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(
                    $"Retrieving ListingSearches for {currentUser.CurrentContext.IdAppUserContext} Error ", ex));

            }

            return lstSearches;

        }

        /// <summary>
        /// Gets Mass Email Campaigns
        /// </summary>
        /// <param name="recordsFrom"></param>
        /// <param name="recordsTo"></param>
        /// <param name="showActive"></param>
        /// <param name="searchTerm"></param>
        /// <param name="orderBy"></param>
        /// <param name="orderAscending"></param>
        /// <returns></returns>
        public static Tuple<List<MassEmailCampaign>, int> GetMassEmailCampaign(
            int recordsFrom, int recordsTo, string showActive, string searchTerm, string orderBy, bool orderAscending)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            var emailCampaigns = new List<MassEmailCampaign>();
            var parameters = new[]
            {
                new SqlParameter("@IdAppUserContext", currentUser.CurrentContext.IdAppUserContext),
                new SqlParameter("@IdCampaignType", (int) CampaignType.MassEmail),
                new SqlParameter("@RecordsFrom", recordsFrom),
                new SqlParameter("@RecordsTo", recordsTo),
                new SqlParameter("@ShowActive", showActive),
                new SqlParameter("@SearchTerm", searchTerm),
                new SqlParameter("@OrderBy", orderBy),
                new SqlParameter("@OrderAscending", orderAscending)
            };

            try
            {
                var massCampaignsData = DbHelperSQL.RunProcedure(
                    "usp_CRM_GetCampaigns", parameters, "MassEmailCampaign");
                if (massCampaignsData != null)
                {
                    emailCampaigns.AddRange(from DataRow record in massCampaignsData.Tables[0].Rows
                        select new MassEmailCampaign(record));
                    var totalResults = Convert.ToInt32(massCampaignsData.Tables[1].Rows[0]["TotalResults"]);
                    return new Tuple<List<MassEmailCampaign>, int>(emailCampaigns, totalResults);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(
                    $"CRM Getting MassEmailCampaign for {currentUser.CurrentContext.IdAppUserContext} Error ", ex));
            }

            return new Tuple<List<MassEmailCampaign>, int>(emailCampaigns, 0);
        }

       
        

        public static List<DripMarketingCampaign> GetDripMarketingCampaigns()
        {
            var currentUser = AuthenticationManager.CurrentUser;

            var lstCampaigns = new List<DripMarketingCampaign>();
            var parameters = new[]
            {
                new SqlParameter("@IdAppUserContext", currentUser.CurrentContext.IdAppUserContext),
                new SqlParameter("@IdCampaignType", (int) CampaignType.DripMarketing)
            };

            try
            {
                var drips = DbHelperSQL.RunProcedure("usp_CRM_GetCampaigns", parameters, "DripMarketing");
                if (drips != null)
                {
                    lstCampaigns.AddRange(from DataRow record in drips.Tables[0].Rows
                        select new DripMarketingCampaign(record));
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(
                    $"Retrieving Drip Marketing workflows for {currentUser.CurrentContext.IdAppUserContext} Error ",
                    ex));
            }

            return lstCampaigns;
        }

        #endregion
       
        #region Get Campaign / CampaignEmails By Id Campaign

        public static ListingSearchCampaign GetListingSearchById(int id)
        {

            var currentUser = AuthenticationManager.CurrentUser;

            var parameters = new[]
            {
                new SqlParameter("@IdCampaign", id),
                new SqlParameter("@IdAppUserContext", currentUser.CurrentContext.IdAppUserContext)
            };

            try
            {
                var result = DbHelperSQL.RunProcedure("usp_CRM_GetCampaignById", parameters, "campaign");
                if (result != null)
                {
                    var campaign = new ListingSearchCampaign(result.Tables[0].Rows[0]);
                    return campaign;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static DataRowCollection GetCampaignEmails(int idCampaign, int idContact)
        {
            var parameters = new[]
            {
                new SqlParameter("@IdCampaign", idCampaign),
				new SqlParameter("@IdContact", idContact)
			};

            try
            {
                var emails = DbHelperSQL.RunProcedure("usp_CRM_GetCampaignEmails", parameters, "Emails");
                if (emails != null)
                {
                    return emails.Tables[0].Rows;
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException($"Retrieving Emails for Campaign id {idCampaign} - idContact {idContact} Error ", ex));
            }

            return null;
        }

        public static DataRowCollection GetCampaignEmailImpressions(int idCampaign, int idContact)
        {
            var parameters = new[]
            {
                new SqlParameter("@IdCampaign", idCampaign),
				new SqlParameter("@IdContact", idContact)
			};

            try
            {
                var emails = DbHelperSQL.RunProcedure("usp_CRM_GetCampaignEmailImpressions", parameters, "Emails");
                if (emails != null)
                {
                    return emails.Tables[0].Rows;
                }
            }
            catch (Exception)
            {
                ExceptionLogger.LogException(new CRMException(
                    $"Retrieving listing impressions for Campaign id {idCampaign} - idContact {idContact} Error "));
            }

            return null;
        }

        #endregion

        #region Add Campaign

        /// <summary>
        /// AddLeadCampaign - adds campaign AKA listing search alert 
        /// </summary>
        /// <param name="idAppUser"></param>
        /// <param name="idAccountGroup"></param>
        /// <param name="idLeads"></param>
        /// <param name="createdBy"></param>
        /// <param name="name"></param>
        /// <param name="frequency"></param>
        /// <param name="serializedSearchParameters"></param>
        /// <param name="active"></param>
        /// <returns></returns>
        public static int AddLeadCampaign(int idAppUserContext,
            int idAccountGroup,
            string createdBy,
            string name,
            List<IntValue> idContacts,
            int frequency,
			int idTemplate, 
			int idAlertType,
            string serializedSearchParameters,
            bool? active
        )
        {
			

			var parameters = new List<SqlParameter>
            {
                new SqlParameter("@IdAppUserContext", idAppUserContext),
                new SqlParameter("@Name", name),
                new SqlParameter("@SerializedSearchParameters", serializedSearchParameters),
                new SqlParameter("@IdAccountGroup", idAccountGroup),
				new SqlParameter("@IdTemplate", idTemplate),
				new SqlParameter("@IdAlertType", idAlertType),
				new SqlParameter("@CreatedBy", createdBy),
                new SqlParameter("@Active", active),
            };
            var p = new SqlParameter("@Frequency", SqlDbType.Int)
            {
                Value = frequency
            };
            parameters.Add(p);

			if (idContacts != null && idContacts.Count > 0)
			{
				var dtIdContacts = LeadManagementHelper.ConvertToDataTable(idContacts);
				var leadsParameter = new SqlParameter("@idContact", dtIdContacts) { SqlDbType = SqlDbType.Structured };
				parameters.Add(leadsParameter);
			}
			try
            {
              
                var campaign = DbHelperSQL.RunProcedure("usp_CRM_CreateCampaign_ListingSearch",
                    parameters.ToArray(), "campaign", BaseConfiguration.CRMListingAlertConnectionString);

                if (campaign != null && campaign.Tables.Count > 0 && campaign.Tables[0].Rows.Count > 0)
                {
                    return Convert.ToInt32(campaign.Tables[0].Rows[0]["IdCampaign"]);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(
                    $"AddLeadCompaign Lead {idAppUserContext}-{serializedSearchParameters}", ex));
            }

            return 0;
        }

        #endregion


        #region DeleteListingSearchCampaign

        public static bool DeleteListingSearchCampaign(int idAppUserContext, int idCampaign, string idAgent)
        {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@IdCampaign", idCampaign),
                new SqlParameter("@IdAppUserContext", idAppUserContext),
                new SqlParameter("@IdAgent", idAgent)
            };

            try
            {
                int rowsAffected;
                DbHelperSQL.RunProcedure("usp_CRM_DeleteCampaign_ListingSearch",
                    parameters.ToArray(), out rowsAffected, BaseConfiguration.CRMListingAlertConnectionString);
                return true; //(rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException($"Delete Campaign {idCampaign}", ex));
            }

            return false;
        }

        #endregion

        #region Update Listing Search Campaign

        public static bool UpdateListingSearchCampaign(int idAppUser, int idAccountGroup, int idCampaign,
            string idAgent, string name, List<IntValue> idContacts, int? frequency, int? idAlertType, int? idTemplate)
        {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@IdCampaign", idCampaign),
                new SqlParameter("@IdAppUser", idAppUser),
                new SqlParameter("@IdAccountGroup", idAccountGroup),
                new SqlParameter("@IdAgent", idAgent),
                new SqlParameter("@Name", name)
            };

			if (idContacts != null && idContacts.Count > 0)
			{
				var dtIdContacts = LeadManagementHelper.ConvertToDataTable(idContacts);
				var leadsParameter = new SqlParameter("@idContact", dtIdContacts) { SqlDbType = SqlDbType.Structured };
				parameters.Add(leadsParameter);
			}

			if (frequency != null)
            {
                var frequencyParameter = new SqlParameter("@Frequency", SqlDbType.Int) {Value = frequency};
                parameters.Add(frequencyParameter);
            }

            if (idAlertType != null)
            {
                var idAlertTypeParameter = new SqlParameter("@IdAlertType", SqlDbType.Int) { Value = idAlertType };
                parameters.Add(idAlertTypeParameter);
            }

            if (idTemplate != null)
            {
                var idTemplateParameter = new SqlParameter("@IdTemplate", SqlDbType.Int) { Value = idTemplate };
                parameters.Add(idTemplateParameter);
            }

            try
            {
                int rowsAffected;
                DbHelperSQL.RunProcedure("usp_CRM_UpdateCampaign_ListingSearch", parameters.ToArray(), out rowsAffected,
                    BaseConfiguration.CRMListingAlertConnectionString);
                return true; //rowsAffected > 0;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException($"Update Campaign {idCampaign}", ex));
            }

            return false;
        }

        #endregion

        #region UpdateCampaign

        public static bool UpdateDripMarketingCampaign(int idDripEmail, string subject, string body,
            string processStatus)
        {
            try
            {
                int rowsAffected;
                var parameters = new[]
                {
                    new SqlParameter("@IdDripEmail", idDripEmail),
                    new SqlParameter("@Subject", subject),
                    new SqlParameter("@Body", body),
                    new SqlParameter("@ProcessStatus", processStatus)
                };
                DbHelperSQL.RunProcedure("usp_CRM_UpdateDripEmail", parameters, out rowsAffected);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException($"UpdateDripMarketingCampaign Lead {idDripEmail}", ex));
            }

            return false;
        }

        public static bool AddDripMarketingCampaign(int idContact,int idDripMarketingWorkflow,string startDate,string idListing,int idCampaignType)
        {
            try
            {
                var currentUser = AuthenticationManager.CurrentUser;

                var idAgent = currentUser.CurrentContext.IdAgent;
                var createdBy = currentUser.IdUser;
                int rowsAffected;

                var timezoneBL = Container.Resolve<ITimeZoneBL>();
                SqlParameter[] parameters = new[]
                {
                    new SqlParameter("@IdAppUserContext", currentUser.CurrentContext.IdAppUserContext),
                    new SqlParameter("@IdContact", idContact),
                    new SqlParameter("@IdDripMarketingWorkflow", idDripMarketingWorkflow),
                    new SqlParameter("@CreatedBy ", createdBy),
                    new SqlParameter("@StartDate",
                        timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(startDate),
                            currentUser.UTCOffsetMinutes)),
                    new SqlParameter("@IdListing", idListing),
                    new SqlParameter("@IdAgent", string.IsNullOrEmpty(idAgent) ? "" : idAgent),
                    new SqlParameter("@IdCampaignType", idCampaignType)
                };

                DbHelperSQL.RunProcedure("usp_CRM_CreateCampaign_DripMarketing", parameters, out rowsAffected);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(
                    $"AddDripMarketingCompaign Lead {idContact}-{idDripMarketingWorkflow}", ex));
            }

            return false;
        }

        #endregion

        #region Mass Email Campaign

        public static int AddMassEmailCampaign(string campaignName, int idEmailTemplate, string previewEmailHtml,
            string previewEmailSubject, bool postToYapmo = false)
        {
            var currentUser = AuthenticationManager.CurrentUser;

            var idAccountGroup = currentUser.CurrentContext.IdAccountGroup;
            var idUser = currentUser.IdUser;

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Name", campaignName),
                new SqlParameter("@CreatedBy", idUser),
                new SqlParameter("@PreviewEmailHTML", previewEmailHtml),
                new SqlParameter("@IdAccountGroup", idAccountGroup),
                new SqlParameter("@PreviewEmailSubject", previewEmailSubject),
                new SqlParameter("@IdAppUserContext", currentUser.CurrentContext.IdAppUserContext),
                new SqlParameter("@PostToYapmo", postToYapmo ? 1 : 0)
            };
            if (idEmailTemplate > 0)
            {
                parameters.Add(new SqlParameter("@IdEmailTemplate", idEmailTemplate));
            }

            try
            {
                var newCampaign = DbHelperSQL.RunProcedure("usp_CRM_CreateCampaign_MassEmail", parameters.ToArray(),
                    "MassEmailCampaign");
                if (newCampaign != null)
                {
                    var row = newCampaign.Tables[0].Rows[0];
                    return Convert.ToInt32(row["IdCampaign"]);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException($"CRM Adding MassEmailCampaign by {idUser} Error ", ex));

            }

            return 0;
        }

        #endregion



        public static CampaignReciepientGroups GetMassEmailRecipientGroups(int idCampaign)
        {
			var currentUser = AuthenticationManager.CurrentUser;

			var parameters = new[]
            {
                new SqlParameter("@IdCampaign", idCampaign),
				new SqlParameter("@IdAppUserContext", currentUser.CurrentContext.IdAppUserContext)
			};

            try
            {
                var groups = DbHelperSQL.RunProcedure("usp_CRM_GetCampaignMassEmailById", parameters, "groups");
                if (groups != null && groups.Tables != null && groups.Tables.Count > 0)
                {
                    return new CampaignReciepientGroups(groups.Tables[0].Rows[0]);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(
                    $"CRM Getting MassEmailCampaign Reciepient Groups Details for {idCampaign} Error ", ex));
            }

            return null;
        }
    }
}