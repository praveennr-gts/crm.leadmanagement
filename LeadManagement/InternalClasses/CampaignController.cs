using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;
using LeadManagement.Utilities;
using Gabriels.CRM.LeadCore;
namespace Gabriels.CRM.LeadManagement
{
    public static class CampaignController
    {
        [RequiresAuthenticationAttribute]
        public static QueueDripEmailPending GetQueueDripEmailPending(int IdCampaign)
        {
            var currentUser = ApplicationUser.Current;
            if (currentUser.RecordType == RecordType.Agent)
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
        /// updates Campaign Name
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="Type"></param>
        /// <param name="Name"></param>
        /// <returns></returns>
        public static bool UpdateCampaignName (int Id, CampaignType Type, string Name)
        {
            return UpdateCampaign(Id, Type, Name);
        }
       /// <summary>
       /// 
       /// </summary>
       /// <param name="IdCampaign"></param>
       /// <param name="RegionId"></param>
       /// <param name="SearchAddress"></param>
       /// <param name="SearchKeyword"></param>
       /// <param name="PropertyType"></param>
       /// <param name="LifeStyles"></param>
       /// <param name="Channel"></param>
       /// <param name="OpenHouse"></param>
       /// <param name="DataSourceType"></param>
       /// <param name="Beds"></param>
       /// <param name="Baths"></param>
       /// <param name="PriceMin"></param>
       /// <param name="PriceMax"></param>
       /// <param name="Parking"></param>
       /// <param name="LotAcreage"></param>
       /// <param name="SerializedFilters"></param>
       /// <returns></returns>
        public static bool UpdateFilters(int IdCampaign,
            string RegionId,
            string SearchAddress, 
            string SearchKeyword, 
            string PropertyType,
            string LifeStyles,
            string Channel,
            string OpenHouse,
            string DataSourceType,
            int Beds, 
            int Baths, 
            string PriceMin, 
            string PriceMax,
            string Parking, 
            string LotAcreage,
            string SerializedFilters)
        {
            Int32 priceMax, priceMin;

            return UpdateCampaign(IdCampaign, 
                                  Type:CampaignType.ListingSearch,
                                  SearchRegionId: RegionId,
                                   SearchAddress: SearchAddress,
                                  SearchKeyword: SearchKeyword,
                                  SearchPropertyTypes: PropertyType, 
                                  SearchLifeStyles:LifeStyles ,
                                  SearchChannel: Channel,
                                  OpenHouse:OpenHouse ,
                                  DataSourceType:DataSourceType,
                                  SearchBedroom: Beds,
                                  SearchBathroom: Baths,
                                  SearchPriceMax: (Int32.TryParse(PriceMax, out priceMax) && !String.IsNullOrEmpty(PriceMax) ? priceMax.ToString() : null),
                                  SearchPriceMin: (Int32.TryParse(PriceMin, out priceMin) && !String.IsNullOrEmpty(PriceMin) ? priceMin.ToString() : null),
                                  SearchParking:Parking,
                                  SearchLotAcreage: LotAcreage,
                                  SerializedFilters: SerializedFilters);
        }
        /// <summary>
        /// update Campaign Frequency
        /// </summary>
        /// <param name="IdCampaign"></param>
        /// <param name="Frequency"></param>
        /// <returns></returns>
        public static bool UpdateFrequency(int IdCampaign, int Frequency )
        {
            return UpdateCampaign(IdCampaign, Type:CampaignType.ListingSearch,  Frequency: Frequency);
        }
        /// <summary>
        /// Enables/Disables campaign 
        /// </summary>
        /// <param name="IdCampaign"></param>
        /// <param name="Type"></param>
        /// <param name="Status"></param>
        /// <param name="Reset"></param>
        /// <returns></returns>
        public static bool UpdateCampaignStatus(int IdCampaign, CampaignType Type, bool Status, bool Reset)
        {
            char? active = Status? 'Y': 'N';
            return (Reset)?  
                UpdateCampaign(IdCampaign, Type: Type, Active: active, Reset:'Y'): 
                UpdateCampaign(IdCampaign, Type: Type, Active: active);
            }


        public static bool UpdateLeadCampaign(int IdCampaign, int IdLead, CampaignType Type, string Name, int Frequency)
        {
            return UpdateCampaign(IdCampaign, Type, Name, IdLead:IdLead,  Frequency: Frequency);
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
        [RequiresAuthenticationAttribute]
        public static List<ListingSearchCampaign> GetListingSearches()
        {
            var currentUser = ApplicationUser.Current;
            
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
        public static List<MassEmailCampaign> GetMassEmailCampaign(int IdAccountGroup, int IdAccount, string IdAgent)
        {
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
        /// 

       
        [RequiresAuthenticationAttribute]
        public static List<DripMarketingWorkflow> GetDripMarketingWorkflows(int IdCampaignType)
        {
            var currentUser = ApplicationUser.Current;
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
        public static DripMarketingWorkflow GetDripMarketingWorkflowById(int IdDripMarketingWorkflow, string AuthenticationToken)
        {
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
        public static List<DripMarketingCampaign> GetDripMarketingCampaigns(int IdAccountGroup, int IdAccount, string IdAgent = null)
        {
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

        public static List<DripMarketingCampaign> GetDripMarketingCampaignsByIdLead(int IdLead, string AuthenticationToken)
        {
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
        public static List<DripMarketingCampaign> GetDripMarketingCampaignsByIdListing(string IdListing, string AuthenticationToken)
        {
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

        [RequiresAuthenticationAttribute]
        public static ListingSearchCampaign GetListingSearchById(int Id)
        {

            var currentUser = ApplicationUser.Current;
            string AuthenticationToken = currentUser.Token;
            
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdCampaign", Id),
                                               new SqlParameter("@AuthenticationToken", AuthenticationToken)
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
        /// AddLeadCompaign - adds campgaign AKA listing search alert 
        /// </summary>
        /// <param name="IdAccount"></param>
        /// <param name="IdAccountGroup"></param>
        /// <param name="IdLead"></param>
        /// <param name="Id"></param>
        /// <param name="Name"></param>
        /// <param name="Mode"></param>
        /// <param name="PropertyTypes"></param>
        /// <param name="LifeStyles"></param>
        /// <param name="Channel"></param>
        /// <param name="OpenHouse"></param>
        /// <param name="DataSourceType"></param>
        /// <param name="IdRegion"></param>
        /// <param name="PriceMax"></param>
        /// <param name="PriceMin"></param>
        /// <param name="Beds"></param>
        /// <param name="Baths"></param>
        /// <param name="SearchAddress"></param>
        /// <param name="SearchKeyword"></param>
        /// <param name="Parking"></param>
        /// <param name="LotAcreage"></param>
        /// <param name="SerializedFilters"></param>
        /// <returns></returns>
        public static int AddLeadCompaign(int IdAccount, 
                                            int IdAccountGroup, 
                                            int IdLead, 
                                            string Id, 
                                            string Name, 
                                            int Mode, 
                                            string PropertyTypes, 
                                            string LifeStyles,
                                            string Channel, 
                                            string OpenHouse, 
                                            string DataSourceType,
                                            string IdRegion, 
                                            string PriceMax, 
                                            string PriceMin, 
                                            string Beds, 
                                            string Baths, 
                                            string SearchAddress,
                                            string SearchKeyword,
                                            string SearchParking, 
                                            string SearchLotAcreage,
                                            string SerializedFilters)
        {
            Int32 priceMax = 999000000;
            Int32 priceMin = 0;

            Int32.TryParse(PriceMax, out priceMax);
            Int32.TryParse(PriceMin, out priceMin);
            
            //TODO: pass lifestyles to createcampaign
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@Name", Name),
                                                new SqlParameter("@IdLead", IdLead),
                                                new SqlParameter("@Frequency ", Mode ),
                                                new SqlParameter("@SearchRegionId", IdRegion),
                                                new SqlParameter("@SearchKeyword", SearchKeyword),
                                                new SqlParameter("@SearchAddress", SearchAddress),
                                                new SqlParameter("@SearchPropertyType", PropertyTypes),
                                                new SqlParameter("@SearchLifeStyle", LifeStyles),
                                                new SqlParameter("@SearchChannel", Channel ),
                                                new SqlParameter("@OpenHouse", OpenHouse ),
                                                new SqlParameter("@DataSourceType", DataSourceType ),
                                                new SqlParameter("@SearchBedroom ", Beds ),
                                                new SqlParameter("@SearchBathroom", Baths),
                                                new SqlParameter("@SearchPriceMin", priceMin),
                                                new SqlParameter("@SearchPriceMax", priceMax),
                                                new SqlParameter("@SearchParking", SearchParking),
                                                new SqlParameter("@SearchLotAcreage", SearchLotAcreage),
                                                new SqlParameter("@SerializedFilters", SerializedFilters),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@CreatedBy", Id )
                                            };
            try
            {

                DataSet campaign = DbHelperSQL.RunProcedure("usp_CRM_CreateCampaign_ListingSearch", parameters, "campaign");

                if (campaign != null && campaign.Tables.Count > 0 && campaign.Tables[0].Rows.Count>0)
                {
                    return Convert.ToInt32(campaign.Tables[0].Rows[0]["IdCampaign"]);
                }
                
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("AddLeadCompaign Lead {0}-{1}", Id, SerializedFilters), ex));
            }
            return 0;
        }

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

        public static bool AddDripMarketingCampaign(int IdAppUser, int IdLead, 
            int IdDripMarketingWorkflow, 
            string CreatedBy, 
            string StartDate, 
            string IdListing, 
            int IdAccount, int IdAccountGroup, string IdAgent, int IdCampaignType)
        {
            try
            {                
                int rowsAffected = 0;

                SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAppUser", IdAppUser),
                                                new SqlParameter("@IdLead", IdLead),
                                                new SqlParameter("@IdDripMarketingWorkflow", IdDripMarketingWorkflow),
                                                new SqlParameter("@CreatedBy ", CreatedBy),
                                                new SqlParameter("@StartDate", StartDate),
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

        #region Helper Methods
        private static bool UpdateCampaign(int IdCampaign,
                            CampaignType Type,
                            string Name = null,
                            int? IdLead = null,
                            int? Frequency = null,
                            string SearchRegionId = null,
                            string SearchAddress = null,
                            string SearchKeyword = null,
                            string SearchPropertyTypes = null,
                            string SearchLifeStyles = null,
                            string SearchChannel = null,
                            string OpenHouse = null,
                            string DataSourceType = null, 
                            int? SearchBedroom = null,
                            int? SearchBathroom = null,
                            string SearchPriceMin = null,
                            string SearchPriceMax = null,
                            string SearchLotAcreage = null,
                            string SearchParking = null,
                            string SerializedFilters = null,
                            string CreatedBy = null,
                            char? Active = null,
                            char? Reset = null)
        {
            //TODO: pass SearchLifeStyles into the procedure
            string procedure = "usp_CRM_UpdateCampaign";
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdCampaign", IdCampaign),
                                                new SqlParameter("@Name",Name),
                                                new SqlParameter("@IdLead", IdLead),
                                                new SqlParameter("@Frequency ", Frequency ),
                                                new SqlParameter("@SearchRegionId", SearchRegionId),
                                                new SqlParameter("@SearchKeyword", SearchKeyword),
                                                new SqlParameter("@SearchAddress", SearchAddress),
                                                new SqlParameter("@SearchPropertyType", SearchPropertyTypes),
                                                new SqlParameter("@SearchLifeStyle", SearchLifeStyles),
                                                new SqlParameter("@SearchChannel", SearchChannel ),
                                                new SqlParameter("@OpenHouse", OpenHouse), 
                                                new SqlParameter("@DataSourceType", DataSourceType), 
                                                new SqlParameter("@SearchBedroom ", SearchBedroom ),
                                                new SqlParameter("@SearchBathroom", SearchBathroom),
                                                new SqlParameter("@SearchPriceMin", SearchPriceMin),
                                                new SqlParameter("@SearchPriceMax", SearchPriceMax),
                                                new SqlParameter("@SearchParking", SearchPriceMax),
                                                new SqlParameter("@SearchLotAcreage", SearchLotAcreage),
                                                new SqlParameter("@SerializedFilters", SerializedFilters),
                                                new SqlParameter("@Active", Active),
                                                new SqlParameter("@Reset", Reset),
                                                new SqlParameter("@CreatedBy", CreatedBy),
                                            };
           
            
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure(procedure, parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Update Campaign {0}", IdCampaign), ex));
            }
            return false;

        }
        #endregion

        #region Mass Email Campaign

        public static List<CampaignStats> GetMassEmailUserStatusDetail(int IdCampaign, string AuthenticationToken)
        {
            List<CampaignStats> userGroups = new List<CampaignStats>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdCampaign", IdCampaign ),
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken), 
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
        public static int AddMassEmailCampaign(int IdAppUser, int IdAccount, int IdAccountGroup, int IdEmailTemplate, string CampaignName, string PreviewEmailHTML, string PreviewEmailSubject,  string IdUser)
        {

            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@Name", CampaignName ),
                                                new SqlParameter("@CreatedBy", IdUser ),
                                                new SqlParameter("@PreviewEmailHTML", PreviewEmailHTML ),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup ),
                                                new SqlParameter("@PreviewEmailSubject", PreviewEmailSubject ),
                                                new SqlParameter("@IdAppUser", IdAppUser )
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

        public static int CreateDripMarketingWorkflow(string Name, 
            string Description, 
            int? IdDripMarketingWorkflowCopySource, 
            int IdAccount, 
            int IdAccountGroup, 
            string IdAgent, 
            int IdCampaignType = 50,
            string FixedDate = "N")
        {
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

        public static int CreateDripMarketingWorkflowTask(
            string Token, 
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
            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@AuthenticationToken",Token),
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
                parameters.Add(new SqlParameter("@ScheduledDate", ScheduledDate));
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
                ExceptionLogger.LogException(new CRMException(String.Format("Create new workflow task user[{0}]- workflow[{1}]", Token, IdDripMarketingWorkflow), ex));
            }
            return 0;
        }
        public static bool UpdateDripMarketingWorkflowTask(
           string Token,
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
            List<SqlParameter> parameters = new List<SqlParameter>
                                            {
                                                new SqlParameter("@AuthenticationToken",Token),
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
                parameters.Add(new SqlParameter("@ScheduledDate", ScheduledDate));
            }
            try
            {
                int recordsAffected;
                DbHelperSQL.RunProcedure("usp_CRM_UpdateDripMarketingWorkflowTask", parameters.ToArray(), out recordsAffected);
                return recordsAffected > 0;
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Create new workflow task user[{0}]- workflow[{1}]", Token, IdDripMarketingWorkflow), ex));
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

        public static bool RemoveWorkflowTask(string AuthenticationToken, int IdDripMarketingWorkflowTask, int IdDripMarketingWorkflow)
        {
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

        public static bool RemoveWorkflow(string AuthenticationToken, int IdDripMarketingWorkflow)
        {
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

        public static bool UpdateDripMarketingWorkflow(int IdDripMarketingWorkflow, 
            string Name, 
            string Description,
            string AuthenticationToken,
            char FixedDate = 'N')
        {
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