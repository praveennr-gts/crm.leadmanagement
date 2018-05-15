using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{
    public static class CampaignController
    {
		#region Authorization

	    public static IAuthorizationManager AuthorizationManager => Container.Resolve<IAuthorizationManager>();

	    #endregion

        [RequiresAuthentication]
        public static QueueDripEmailPending GetQueueDripEmailPending(int IdCampaign)
        {
			if (!AuthorizationManager.IsUserAuthorized(PermissionKey.ViewMassEmailDetails))
                return null;

            IDataParameter[] parameters =
            {
                new SqlParameter("@IdCampaign", IdCampaign)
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
                    new CRMException(string.Format("Retrieving GetQueueDrip IdDripEmail {0} Error", IdCampaign), ex));
            }
            return null;
        }
        #region Campaign Email Tracking
        public static bool TrackCampaignEmail(string ValidationGuid)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@ValidationGuid", ValidationGuid)
                                                
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_TrackCampaignEmail", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("TrackCampaignEmail Campaign {0}", ValidationGuid), ex));
            }
            return false;
            
        }
        /// <summary>
        /// used to get guid for campaign email - now being used only on the test page
        /// </summary>
        /// <param name="IdCampaign"></param>
        /// <param name="IdRecords"></param>
        /// <returns></returns>
        public static string GetCampaignGuid(int IdCampaign, string IdRecords)
        {
            string returnGuid = "";
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdCampaign", IdCampaign),
                                               new SqlParameter("@IdRecords", IdRecords)
                                           };

            try
            {
                DataSet result = DbHelperSQL.RunProcedure("usp_CRM_CreateCampaignEmail", parameters, "guid");
                if (result != null)
                {
                    returnGuid = result.Tables[0].Rows[0]["ValidationGuid"].ToString();
                }


            }
            catch (Exception ex)
            {
               //do nothing for now

            }

            return returnGuid;
        }

        #endregion

        #region UpdateDripEmail subject and body for peding campaigns
        public static bool UpdateQueueDripEmail(int IdDripEmail,  string Subject, string Body)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdDripEmail", IdDripEmail),
                                                //new SqlParameter("@AuthenticationToken",AuthenticationToken),
                                                new SqlParameter("@Body",Body),
                                                new SqlParameter("@Subject",Subject)
                                            };

            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_UpdateQueueDripEmail", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Update UpdateQueueDripEmail (body or subject) {0}", IdDripEmail), ex));
            }
            return false;
            
        }
        #endregion

        #region UpdateDripEmailStatus - approve/reject
        public static bool UpdateDripEmailStatus(int IdDripEmail, int ProcessStatus)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdDripEmail", IdDripEmail),
                                                new SqlParameter("@ProcessStatus",ProcessStatus)
                                            };
           
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Utility_UpdateDripEmailStatus", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Update Drip Status (approve or reject) {0}", IdDripEmail), ex));
            }
            return false;
            
        }
        #endregion

        #region Update Campaign
        
        /// <summary>
        /// Enables/Disables campaign 
        /// </summary>
        /// <param name="IdCampaign"></param>
        /// <param name="Type"></param>
        /// <param name="Status"></param>
        /// <param name="Reset"></param>
        /// <returns></returns>
        public static bool UpdateCampaignStatus(int IdCampaign, CampaignType Type, bool Status)
        {
            char? active = Status? 'Y': 'N';
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdCampaign", IdCampaign),
                                                new SqlParameter("@Active", active)
                                            };


            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_UpdateCampaign", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Update Campaign {0}", IdCampaign), ex));
            }
            return false;

        }


       

        #endregion

        
        #region Get Campaigns
        /// <summary>
        /// Gets all campaigns by iduser or idaccount (for broker)
        /// </summary>
        /// <param name="IdAccount"></param>
        /// <param name="IdAccountGroup"></param>
        /// <param name="IdAgent"></param>
        /// <returns></returns>
        /// 
        [RequiresAuthentication]
        public static List<ListingSearchCampaign> GetListingSearches()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string AuthenticationToken = currentUser.Token;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;
            List<ListingSearchCampaign> lstSearches = new List<ListingSearchCampaign>();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdAgent", IdAgent),
                                               new SqlParameter("@IdAccount", IdAccount),
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                               new SqlParameter("@IdCampaignType", (int)CampaignType.ListingSearch)
                                           };

            try
            {
                DataSet searches = DbHelperSQL.RunProcedure("usp_CRM_GetCampaigns", parameters, "Searches");
                if (searches != null)
                {
                    lstSearches.AddRange(from DataRow record in searches.Tables[0].Rows select new ListingSearchCampaign(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Retrieving ListingSearches for {0} Error ", IdAgent ?? IdAccount.ToString()), ex));

            }

            return lstSearches;
            
        }
        /// <summary>
        /// Gets Mass Email Campaigns
        /// </summary>
        /// <param name="IdAccountGroup"></param>
        /// <param name="IdAccount"></param>
        /// <param name="IdAgent"></param>
        /// <returns></returns>
        /// 
        public static List<MassEmailCampaign> GetMassEmailCampaign()
        {
            var currentUser = AuthenticationManager.CurrentUser;
            
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;           
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;

            List<MassEmailCampaign> lstMassCampaigns = new List<MassEmailCampaign>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup ),
                                                new SqlParameter("@IdAccount", IdAccount ),
                                                new SqlParameter("@IdAgent", IdAgent ),
                                                new SqlParameter("@IdCampaignType", (int)CampaignType.MassEmail)
                                                
                                            };
            try
            {
                DataSet masscampaigns = DbHelperSQL.RunProcedure("usp_CRM_GetCampaigns", parameters, "MassEmailCampaign");

                if (masscampaigns != null)
                {
                    lstMassCampaigns.AddRange(from DataRow record in masscampaigns.Tables[0].Rows select new MassEmailCampaign(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM Getting MassEmailCampaign for {0} Error ", IdAccount), ex));

            }
            return lstMassCampaigns;
        }


        /// <summary>
        /// Gets all campaigns by iduser or idaccount (for broker)
        /// </summary>
        /// <param name="IdAccount"></param>
        /// <param name="IdAccountGroup"></param>
        /// <param name="IdCampaignType"></param>
        /// <returns></returns>
               
        [RequiresAuthentication]
        public static List<DripMarketingWorkflow> GetDripMarketingWorkflows(int IdCampaignType)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;
            List<DripMarketingWorkflow> lstWorkflows = new List<DripMarketingWorkflow>();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdAccount", IdAccount),
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                               new SqlParameter("@IdCampaignType", IdCampaignType),
                                               new SqlParameter("@IdAgent", IdAgent),
                                           };

            try
            {
                DataSet workflows = DbHelperSQL.RunProcedure("usp_CRM_GetDripMarketingWorkflow", parameters, "Workflows");
                if (workflows != null)
                {
                    lstWorkflows.AddRange(from DataRow record in workflows.Tables[0].Rows select new DripMarketingWorkflow(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Retrieving Workflows for {0} Error ", IdAccount.ToString()), ex));

            }

            return lstWorkflows;

        }
        [RequiresAuthentication]
        public static DripMarketingWorkflow GetDripMarketingWorkflowById(int IdDripMarketingWorkflow)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;

            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdDripMarketingWorkflow", IdDripMarketingWorkflow),
                                               new SqlParameter("@AuthenticationToken", AuthenticationToken)
                                           };

            try
            {
                DataSet workflow = DbHelperSQL.RunProcedure("usp_CRM_GetDripMarketingWorkflowById", parameters, "Workflow");
                if (workflow != null)
                {
                    DataRow record = workflow.Tables[0].Rows[0];
                    return new DripMarketingWorkflow(record);

                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Retrieving Workflow for {0}; IdDripMarketingWorkflow {1} Error ", AuthenticationToken, IdDripMarketingWorkflow), ex));

            }
            return null;

        }
        [RequiresAuthentication]
        public static List<DripMarketingCampaign> GetDripMarketingCampaigns()
        {
            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;

            List<DripMarketingCampaign> lstCampaigns = new List<DripMarketingCampaign>();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdAgent", IdAgent),
                                               new SqlParameter("@IdAccount", IdAccount),
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                               new SqlParameter("@IdCampaignType", (int)CampaignType.DripMarketing )
                                           };

            try
            {
                string parametersValues = String.Join(",", parameters.Select(P => String.Format("{0}='{1}'", P.ParameterName, (P.Value != null) ? P.Value.ToString() : null)).ToArray());
           
                DataSet drips = DbHelperSQL.RunProcedure("usp_CRM_GetCampaigns", parameters, "DripMarketing");
                if (drips != null)
                {
                    int count = drips.Tables[0].Rows.Count;
                    lstCampaigns.AddRange(from DataRow record in drips.Tables[0].Rows select new DripMarketingCampaign(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Retrieving Drip Marketing workflows for {0} Error ", IdAgent ?? IdAccount.ToString()), ex));

            }

            return lstCampaigns;
        }

        #endregion

        #region Get Campaigns By IdLead
        public static List<Campaign> GetCampaignsByIdLead(int IdLead, string AuthenticationToken, CampaignType CType = CampaignType.ListingSearch)
        {
            List<Campaign> lstCampaigns = new List<Campaign>();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdLead", IdLead),
                                               new SqlParameter("@IdCampaignType", (int)CType),
                                               new SqlParameter("@AuthenticationToken", AuthenticationToken)
                                           };

            try
            {
                DataSet leadCampaigns = DbHelperSQL.RunProcedure("usp_CRM_GetCampaignByIdLead", parameters, "LeadCampaigns");
                if (leadCampaigns != null)
                {
                    lstCampaigns.AddRange(from DataRow record in leadCampaigns.Tables[0].Rows select new Campaign(record, CType));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Retrieving Lead Campaigns for {0} Error ", IdLead), ex));

            }

            return lstCampaigns;
        }
        public static List<ListingSearchCampaign> GetListingSearchCampaignsByIdLead(int IdLead, string AuthenticationToken)
        {
            List<ListingSearchCampaign> lstCampaigns = new List<ListingSearchCampaign>();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdLead", IdLead),
                                               new SqlParameter("@IdCampaignType", (int)CampaignType.ListingSearch),
                                               new SqlParameter("@AuthenticationToken", AuthenticationToken)
                                           };

            try
            {
                DataSet leadCampaigns = DbHelperSQL.RunProcedure("usp_CRM_GetCampaignByIdLead", parameters, "LeadCampaigns");
                if (leadCampaigns != null)
                {
                    lstCampaigns.AddRange(from DataRow record in leadCampaigns.Tables[0].Rows select new ListingSearchCampaign(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Retrieving Lead Campaigns for {0} Error ", IdLead), ex));

            }

            return lstCampaigns;
        }
        [RequiresAuthentication]
        public static List<DripMarketingCampaign> GetDripMarketingCampaignsByIdLead(int IdLead)
        {

            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;

            List<DripMarketingCampaign> lstCampaigns = new List<DripMarketingCampaign>();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdLead", IdLead),
                                               new SqlParameter("@IdCampaignType", (int)CampaignType.DripMarketing),
                                               new SqlParameter("@AuthenticationToken", AuthenticationToken)
                                           };

            try
            {
                DataSet leadCampaigns = DbHelperSQL.RunProcedure("usp_CRM_GetCampaignByIdLead", parameters, "LeadCampaigns");
                if (leadCampaigns != null)
                {
                    lstCampaigns.AddRange(from DataRow record in leadCampaigns.Tables[0].Rows select new DripMarketingCampaign(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Retrieving Lead Campaigns for {0} Error ", IdLead), ex));

            }

            return lstCampaigns;
        }
        [RequiresAuthentication]
        public static List<DripMarketingCampaign> GetDripMarketingCampaignsByIdListing(string IdListing)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;
            List<DripMarketingCampaign> lstCampaigns = new List<DripMarketingCampaign>();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdListing", IdListing),
                                               new SqlParameter("@AuthenticationToken", AuthenticationToken)
                                           };

            try
            {
                DataSet leadCampaigns = DbHelperSQL.RunProcedure("usp_CRM_GetCampaignsByIdListing", parameters, "ListingCampaigns");
                if (leadCampaigns != null)
                {
                    lstCampaigns.AddRange(from DataRow record in leadCampaigns.Tables[0].Rows select new DripMarketingCampaign(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Retrieving Listing Campaigns for {0} Error ", IdListing), ex));

            }

            return lstCampaigns;
        }
        #endregion

        #region Get Campaign / CampaignEmails By Id Campaign
        //GET ListingSearchCampaign or GetWorkflowCampaign - must pass campaignType
        //public static Campaign GetCampaignById(int IdCampaign, string AuthenticationToken)
        //{
        //    SqlParameter[] parameters = new SqlParameter[]
        //                                   {
        //                                       new SqlParameter("@IdCampaign", IdCampaign),
        //                                       new SqlParameter("@AuthenticationToken", IdCampaign)
        //                                   };

        //    try
        //    {
        //        DataSet result = DbHelperSQL.RunProcedure("usp_CRM_GetCampaignById", parameters, "campaign");
        //        if (result != null)
        //        {
        //            Campaign campaign = new Campaign(result.Tables[0].Rows[0]);
        //            return campaign;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        return new Campaign();
        //    }

        //    return null;

        //}

        [RequiresAuthentication]
        public static ListingSearchCampaign GetListingSearchById(int Id)
        {

            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;
            
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdCampaign", Id),
                                               new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                               new SqlParameter("@IdCampaignType", CampaignType.ListingSearch)
                                           };

            try
            {
                DataSet result = DbHelperSQL.RunProcedure("usp_CRM_GetCampaignById", parameters, "campaign");
                if (result != null)
                {
                    ListingSearchCampaign campaign = new ListingSearchCampaign(result.Tables[0].Rows[0]);
                    return campaign;
                }
                else
                {
                    return null;
                }

            }
            catch (Exception ex)
            {
                return null;
            }

            return null;

        }
        public static DataRowCollection GetCampaignEmails(int ID)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdCampaign", ID)
                                           };

            try
            {
                DataSet emails = DbHelperSQL.RunProcedure("usp_CRM_GetCampaignEmails", parameters, "Emails");
                if (emails != null)
                {
                    return emails.Tables[0].Rows;
                }
            }
            catch (Exception ex)
            {

                ExceptionLogger.LogException(new CRMException(String.Format("Retrieving Emails for Campaign id {0} Error ", ID , ex)));

            }

            return null;
        }
        public static DataRowCollection GetCampaignEmailImpressions(int ID)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdCampaign", ID)
                                           };

            try
            {
                DataSet emails = DbHelperSQL.RunProcedure("usp_CRM_GetCampaignEmailImpressions", parameters, "Emails");
                if (emails != null)
                {
                    return emails.Tables[0].Rows;
                }
            }
            catch (Exception ex)
            {

                ExceptionLogger.LogException(new CRMException(String.Format("Retrieving listing impressions for Campaign id {0} Error ", ID, ex)));

            }

            return null;
        }
        #endregion



        #region Add Campaign
        /// <summary>
        /// AddLeadCampaign - adds campgaign AKA listing search alert 
        /// </summary>
        /// <param name="IdAccount"></param>
        /// <param name="IdAccountGroup"></param>
        /// <param name="IdLead"></param>
        /// <param name="CreatedBy"></param>
        /// <param name="Name"></param>
        /// <param name="Frequency"></param>
        /// <param name="SerializedSearchParameters"></param>
        /// <returns></returns>
        public static int AddLeadCampaign(  int IdAppUser,
                                            int IdAccountGroup,
                                            string CreatedBy,
                                            string Name, 
                                            int IdLead,                                            
                                            int Frequency, 
                                            string SerializedSearchParameters,
                                            bool? Active 
                                            )
        {
                      
           
            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser),
                                                new SqlParameter("@Name", Name),
                                                new SqlParameter("@IdLead", IdLead),                                                                                        
                                                new SqlParameter("@SerializedSearchParameters", SerializedSearchParameters),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@CreatedBy", CreatedBy ),
                                                new SqlParameter("@Active", Active ),
                                            };
            SqlParameter p = new SqlParameter("@Frequency", SqlDbType.Int);
            p.Value = Frequency;
            parameters.Add(p);

            try
            {
                string strSqlProcedureLog = "usp_CRM_CreateCampaign_ListingSearch  " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
                ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));

                DataSet campaign = DbHelperSQL.RunProcedure("usp_CRM_CreateCampaign_ListingSearch", parameters.ToArray(), "campaign", BaseConfiguration.CRMListingAlertConnectionString);

                if (campaign != null && campaign.Tables.Count > 0 && campaign.Tables[0].Rows.Count>0)
                {
                    return Convert.ToInt32(campaign.Tables[0].Rows[0]["IdCampaign"]);
                }
                
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("AddLeadCompaign Lead {0}-{1}", IdAppUser, SerializedSearchParameters), ex));
            }
            return 0;
        }
        #endregion


        #region DeleteListingSearchCampaign
        public static bool DeleteListingSearchCampaign(
                int IdAppUser,               
                int IdCampaign,              
                string IdAgent
            )

        {

            List<SqlParameter> parameters = new List<SqlParameter>
                                                {
                                                    new SqlParameter("@IdCampaign", IdCampaign),
                                                    new SqlParameter("@IdAppUser", IdAppUser),                                                   
                                                    new SqlParameter("@IdAgent", IdAgent)                                                    
                                                };

            string strSqlProcedureLog = "usp_CRM_DeleteCampaign_ListingSearch  " + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
            ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));

            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_DeleteCampaign_ListingSearch", parameters.ToArray(), out rowsAffected, BaseConfiguration.CRMListingAlertConnectionString);
                return true;  //(rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Delete Campaign {0}", IdCampaign), ex));
            }
            return false;

        }
        #endregion
        #region Update Listing Search Campaign

        public static bool UpdateListingSearchCampaign(
                int IdAppUser,
                int IdAccountGroup,
                int IdCampaign,
                string SerializedSearchParameters,
                string IdAgent,
                string Name,
                int? Frequency,
                bool? Active,
                bool? Reset
            )

        {

            List<SqlParameter> parameters = new List<SqlParameter>
                                                {
                                                    new SqlParameter("@IdCampaign", IdCampaign),
                                                    new SqlParameter("@IdAppUser", IdAppUser),
                                                    new SqlParameter("@IdAccountGroup", IdAccountGroup ),
                                                    new SqlParameter("@SerializedSearchParameters", SerializedSearchParameters),
                                                    new SqlParameter("@IdAgent", IdAgent),
                                                    new SqlParameter("@Name", Name),
                                                    new SqlParameter("@Active", Active),
                                                    new SqlParameter("@Reset", Reset)
                                                };
            if (Frequency != null)
            {
                SqlParameter p = new SqlParameter("@Frequency", SqlDbType.Int);
                p.Value = Frequency;
                parameters.Add(p);
            }

            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_UpdateCampaign_ListingSearch", parameters.ToArray(), out rowsAffected, BaseConfiguration.CRMListingAlertConnectionString);
                return true;  //(rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Update Campaign {0}", IdCampaign), ex));
            }
            return false;


        }
        #endregion

        #region UpdateCampaign
        public static bool UpdateDripMarketingCampaign(int IdDripEmail, 
            string Subject, 
            string Body, 
            string ProcessStatus)
        {
            try
            {
                int rowsAffected = 0;
                SqlParameter[]  parameters = new SqlParameter[]
                                                    {
                                                        new SqlParameter("@IdDripEmail", IdDripEmail),
                                                        new SqlParameter("@Subject", Subject),
                                                        new SqlParameter("@Body", Body),
                                                        new SqlParameter("@ProcessStatus", ProcessStatus)
                                                    };

                DbHelperSQL.RunProcedure("usp_CRM_UpdateDripEmail", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("UpdateDripMarketingCampaign Lead {0}", IdDripEmail), ex));
            }
            return false;
        }
        [RequiresAuthentication]
        public static bool AddDripMarketingCampaign(int IdLead, 
            int IdDripMarketingWorkflow,             
            string StartDate, 
            string IdListing, 
            int IdCampaignType)
        {
            try
            {
                var currentUser = AuthenticationManager.CurrentUser;

                int IdAccount = currentUser.IdAccount;
                int IdAccountGroup = currentUser.IdAccountGroup;
                string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;
                int IdAppUser = currentUser.IdAppUser;
                string CreatedBy = currentUser.IdUser;
                int rowsAffected = 0;

				var timezoneBL = Container.Resolve<ITimeZoneBL>();
                SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser),
                                                new SqlParameter("@IdLead", IdLead),
                                                new SqlParameter("@IdDripMarketingWorkflow", IdDripMarketingWorkflow),
                                                new SqlParameter("@CreatedBy ", CreatedBy),
                                                new SqlParameter("@StartDate", timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(StartDate), currentUser.UTCOffsetMinutes)),
                                                new SqlParameter("@IdListing", IdListing),
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAgent", String.IsNullOrEmpty(IdAgent)? "":IdAgent),
                                                new SqlParameter("@IdCampaignType", IdCampaignType)
                                            };
            
                DbHelperSQL.RunProcedure("usp_CRM_CreateCampaign_DripMarketing", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("AddDripMarketingCompaign Lead {0}-{1}", IdLead, IdDripMarketingWorkflow), ex));
            }
            return false;
        }

        #endregion

        #region Mass Email Campaign
        [RequiresAuthentication]
        public static List<CampaignStats> GetMassEmailUserStatusDetail(int IdCampaign)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;
            List<CampaignStats> userGroups = new List<CampaignStats>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdCampaign", IdCampaign ),
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                                new SqlParameter("@IdCampaignType", CampaignType.MassEmail)
                                            };
            try
            {
                DataSet users = DbHelperSQL.RunProcedure("usp_CRM_GetCampaignById", parameters, "stats");

                if (users != null)
                {
                    userGroups.AddRange(from DataRow record in users.Tables[0].Rows select new CampaignStats(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM Getting MassEmailCampaign Status Details for {0} Error ", IdCampaign), ex));
            }

            return userGroups;
        }
        [RequiresAuthentication]
        public static int AddMassEmailCampaign(string CampaignName,int IdEmailTemplate,string PreviewEmailHTML, string PreviewEmailSubject, bool postToYapmo= false)
        {

            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdUser = currentUser.IdUser;
            int IdAppUser = currentUser.IdAppUser;

	        int IdWebsite = currentUser.Website.IdWebsite;

            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@Name", CampaignName ),
                                                new SqlParameter("@CreatedBy", IdUser ),
                                                new SqlParameter("@PreviewEmailHTML", PreviewEmailHTML ),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup ),
                                                new SqlParameter("@PreviewEmailSubject", PreviewEmailSubject ),
                                                new SqlParameter("@IdAppUser", IdAppUser ),
												new SqlParameter("@PostToYapmo", postToYapmo ? 1 : 0 )
                                            };
            if (IdEmailTemplate > 0)
            {
                parameters.Add(new SqlParameter("@IdEmailTemplate", IdEmailTemplate));
            } 
            try
            {
                string parametersValues = String.Join(",", parameters.Select(P => String.Format("{0}='{1}'", P.ParameterName, (P.Value != null) ? P.Value.ToString() : null)).ToArray());
                DataSet newCampaign = DbHelperSQL.RunProcedure("usp_CRM_CreateCampaign_MassEmail", parameters.ToArray(), "MassEmailCampaign");
                if (newCampaign != null)
                {
                    DataRow row = newCampaign.Tables[0].Rows[0];
                    return Convert.ToInt32(row["IdCampaign"]);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM Adding MassEmailCampaign by {0} Error ", IdUser), ex));

            }
            return 0;
        }
        
        #endregion

        #region workflowtasks

      

        
        #endregion

        public static CampaignReciepientGroups GetMassEmailReciepientGroups(int IdCampaign)
        {
            
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdCampaign", IdCampaign )
                                            };
            try
            {
                DataSet groups = DbHelperSQL.RunProcedure("usp_CRM_GetCampaignMassEmailById", parameters, "groups");

                if (groups != null && groups.Tables.Count > 0)
                {
                    return new CampaignReciepientGroups(groups.Tables[0].Rows[0]);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM Getting MassEmailCampaign Reciepient Groups Details for {0} Error ", IdCampaign), ex));
            }

            return new CampaignReciepientGroups(); 
        }
        [RequiresAuthentication]
        public static int CreateDripMarketingWorkflow(string Name, 
            string Description, 
            int? IdDripMarketingWorkflowCopySource, 
            int IdCampaignType = 50,
            string FixedDate = "N")
        {

            var currentUser = AuthenticationManager.CurrentUser;

            int IdAccount = currentUser.IdAccount;
            int IdAccountGroup = currentUser.IdAccountGroup;
            string IdAgent = currentUser.RecordType == RecordType.Agent ? currentUser.IdUser : null;

            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@Name",Name),
                                                new SqlParameter("@Description", Description),
                                                new SqlParameter("@IdDripMarketingWorkflowCopySource", IdDripMarketingWorkflowCopySource ),
                                                new SqlParameter("@IdAccount", IdAccount),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAgent", IdAgent),
                                                new SqlParameter("@IdCampaignType", IdCampaignType),
                                                new SqlParameter("@FixedDate", FixedDate)
                                            };

            string parametersValues = String.Join(",", parameters.Select(P => String.Format("{0}='{1}',", P.ParameterName, (P.Value != null) ? P.Value.ToString() : "null")).ToArray());
            try
            {
                DataSet workflow = DbHelperSQL.RunProcedure("usp_CRM_CreateDripMarketingWorkflow", parameters, "workflow");
                if (workflow != null && workflow.Tables.Count > 0 && workflow.Tables[0].Rows.Count > 0)
                {
                    return Convert.ToInt32(workflow.Tables[0].Rows[0]["IdDripMarketingWorkflow"]);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Create new workflow {0}-{1}-{2}", Name, IdAccount, !String.IsNullOrEmpty(IdAgent)? IdAgent:"Admin"), ex));
            }
            return 0;
        }
        [RequiresAuthentication]
        public static int CreateDripMarketingWorkflowTask(
            int IdDripMarketingWorkflow, 
            int TaskType, 
            int DelayUnit,
            int DelayValue,
            string ScheduledDate,
            string Description,
            string EmailSubject,
            string EmailBody,
            string CalendarEventTitle,
            string CalendarEventDescription)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;
            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@AuthenticationToken",AuthenticationToken),
                                                new SqlParameter("@IdDripMarketingWorkflow", IdDripMarketingWorkflow ),
                                                new SqlParameter("@TaskType", TaskType ),                                                
                                                new SqlParameter("@Description", Description ),
                                                new SqlParameter("@Email_Subject", EmailSubject),
                                                new SqlParameter("@Email_Body", EmailBody),
                                                new SqlParameter("@CalendarEvent_Title", CalendarEventTitle), 
                                                new SqlParameter("@CalendarEvent_Description", CalendarEventDescription), 

                                            };

            if (DelayUnit > 0 && DelayValue > 0)
            {
                parameters.Add(new SqlParameter("@DelayUnit", DelayUnit));
                parameters.Add(new SqlParameter("@DelayValue", DelayValue));
            }
            if (!String.IsNullOrEmpty(ScheduledDate))
            {
				var timezoneBL = Container.Resolve<ITimeZoneBL>();
                parameters.Add(new SqlParameter("@ScheduledDate", timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(ScheduledDate), currentUser.UTCOffsetMinutes)));
            }           

            try
            {
                DataSet workflowtask = DbHelperSQL.RunProcedure("usp_CRM_CreateDripMarketingWorkflowTask", parameters.ToArray(), "workflowtask");
                if (workflowtask != null && workflowtask.Tables.Count > 0 && workflowtask.Tables[0].Rows.Count > 0)
                {
                    return Convert.ToInt32(workflowtask.Tables[0].Rows[0]["IdDripMarketingWorkflowTask"]);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Create new workflow task user[{0}]- workflow[{1}]", AuthenticationToken, IdDripMarketingWorkflow), ex));
            }
            return 0;
        }
        [RequiresAuthentication]
        public static bool UpdateDripMarketingWorkflowTask(           
           int IdDripMarketingWorkflow,
           int IdDripMarketingWorkflowTask,
           int TaskType,
           int DelayUnit,
           int DelayValue,
           string ScheduledDate,
           string Description,
           string EmailSubject,
           string EmailBody,
           string CalendarEventTitle,
           string CalendarEventDescription)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;

            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@AuthenticationToken",AuthenticationToken),
                                                new SqlParameter("@IdDripMarketingWorkflow", IdDripMarketingWorkflow ),
                                                new SqlParameter("@IdDripMarketingWorkflowTask", IdDripMarketingWorkflowTask ),
                                                new SqlParameter("@TaskType", TaskType ),
                                                new SqlParameter("@Description", Description ),
                                                new SqlParameter("@Email_Subject", EmailSubject),
                                                new SqlParameter("@Email_Body", EmailBody),
                                                new SqlParameter("@CalendarEvent_Title", CalendarEventTitle), 
                                                new SqlParameter("@CalendarEvent_Description", CalendarEventDescription), 
                                            };

            if (DelayUnit > 0 && DelayValue > 0)
            {
                parameters.Add(new SqlParameter("@DelayUnit", DelayUnit));
                parameters.Add(new SqlParameter("@DelayValue", DelayValue));
            }
            if (!String.IsNullOrEmpty(ScheduledDate))
            {
				var timezoneBL = Container.Resolve<ITimeZoneBL>();
				parameters.Add(new SqlParameter("@ScheduledDate", timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(ScheduledDate), currentUser.UTCOffsetMinutes)));
            }
            try
            {
                int recordsAffected;
                DbHelperSQL.RunProcedure("usp_CRM_UpdateDripMarketingWorkflowTask", parameters.ToArray(), out recordsAffected);
                return recordsAffected > 0;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Create new workflow task user[{0}]- workflow[{1}]", AuthenticationToken, IdDripMarketingWorkflow), ex));
            }
            return false;
        }

        public static List<WorkflowTask> GetDripMarketingWorkflowTasks(int IdDripMarketingWorkflow)
        {
            List<WorkflowTask> tasks = new List<WorkflowTask>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                               
                                                new SqlParameter("@IdDripMarketingWorkflow", IdDripMarketingWorkflow)
                                            };
            try
            {
                DataSet workflowtasks = DbHelperSQL.RunProcedure("usp_CRM_GetDripMarketingWorkflowTasks", parameters, "tasks");

                if (workflowtasks != null)
                {
                   tasks.AddRange(from DataRow record in workflowtasks.Tables[0].Rows select new WorkflowTask(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CRM Getting GetDripMarketingWorkflowTasks  Details for {0} Error ", IdDripMarketingWorkflow), ex));
            }

            return tasks;
        }
        [RequiresAuthentication]
        public static bool RemoveWorkflowTask(int IdDripMarketingWorkflowTask, int IdDripMarketingWorkflow)
        {
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                                new SqlParameter("@IdDripMarketingWorkflow", IdDripMarketingWorkflow),
                                                new SqlParameter("@IdDripMarketingWorkflowTask", IdDripMarketingWorkflowTask)
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_DeleteDripMarketingWorkflowTask", parameters, out rowsAffected);
                return (rowsAffected > 0);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CampaignController DeleteTask  Error - IdDripMarketingWorkflowTask [{0}-{1}-{2}]", IdDripMarketingWorkflowTask, IdDripMarketingWorkflow, AuthenticationToken), ex));

            }
            return false;
        }
        [RequiresAuthentication]
        public static bool RemoveWorkflow(int IdDripMarketingWorkflow)
        {

            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                                new SqlParameter("@IdDripMarketingWorkflow", IdDripMarketingWorkflow)
                                                
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_DeleteDripMarketingWorkflow", parameters, out rowsAffected);
                return (rowsAffected > 0);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CampaignController RemoveWorkflow  Error - IdDripMarketingWorkflow [{0}-{1}]",  IdDripMarketingWorkflow, AuthenticationToken), ex));

            }
            return false;
        }

        [RequiresAuthentication]
        public static bool UpdateDripMarketingWorkflow(int IdDripMarketingWorkflow, 
            string Name, 
            string Description,           
            char FixedDate = 'N')
        {
            var currentUser = AuthenticationManager.CurrentUser;
            string AuthenticationToken = currentUser.Token;


            SqlParameter[] parameters = new SqlParameter[]
                                             {
                                               new SqlParameter("@IdDripMarketingWorkflow", IdDripMarketingWorkflow),
                                               new SqlParameter("@Name", Name),
                                               new SqlParameter("@Description", Description)  ,
                                               new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                               new SqlParameter("@FixedDate", FixedDate)
                                             };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_UpdateDripMarketingWorkflow", parameters, out rowsAffected);
                return (rowsAffected > 0);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("CampaignController usp_CRM_UpdateDripMarketingWorkflow  Error - IdDripMarketingWorkflow [{0}-{1}]", IdDripMarketingWorkflow, AuthenticationToken), ex));

            }
            return false;
        }
    }

    
}