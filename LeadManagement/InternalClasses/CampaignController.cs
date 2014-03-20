using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadManagement
{
    public static class CampaignController
    {
        /// <summary>
        /// Gets all campaigns by iduser or idaccount (for broker)
        /// </summary>
        /// <param name="IdAccount"></param>
        /// <param name="IdAccountGroup"></param>
        /// <param name="IdAgent"></param>
        /// <param name="Mode">Mode can be used to return active/inactive ?</param>
        /// <returns></returns>
        public static List<Campaign> GetCampaigns(int IdAccount, int IdAccountGroup, string IdAgent = null, int Mode = 0)
        {
            List<Campaign> lstCampaigns = new List<Campaign>();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdAgent", IdAgent),
                                               new SqlParameter("@IdAccount", IdAccount),
                                               new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                               //new SqlParameter("@Mode", Mode), 
                                           };

            try
            {
                DataSet campaigns = DbHelperSQL.RunProcedure("usp_CRM_GetCampaigns", parameters, "Campaigns");
                if (campaigns != null)
                {
                    lstCampaigns.AddRange(from DataRow record in campaigns.Tables[0].Rows select new Campaign(record));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("Retrieving Campaigns for {0} Error ", IdAgent ?? IdAccount.ToString()), ex));

            }

            return lstCampaigns;
            
        }

        public static bool AddLeadCompaign(int IdLead, string Id, string CampaignName, int Mode, string PropertyTypes, string Channel, string IdRegion, string PriceMax, string PriceMin, string Beds, string Baths, string Keyword, string SerializedFilters)
        {
            Int32 priceMax = 999000000;
            Int32 priceMin = 0;

            Int32.TryParse(PriceMax, out priceMin);
            Int32.TryParse(PriceMin, out priceMax);
            

            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@Name", CampaignName),
                                                new SqlParameter("@IdLead", IdLead),
                                                new SqlParameter("@Frequency ", Mode ),
                                                new SqlParameter("@SearchRegionId", IdRegion),
                                                new SqlParameter("@SearchKeyword", Keyword),
                                                new SqlParameter("@SearchPropertyType", PropertyTypes),
                                                new SqlParameter("@SearchChannel", Channel ),
                                                new SqlParameter("@SearchBedroom ", Beds ),
                                                new SqlParameter("@SearchBathroom", Baths),
                                                new SqlParameter("@SearchPriceMin", priceMin),
                                                new SqlParameter("@SearchPriceMax", priceMax),
                                                new SqlParameter("@SerializedFilters", SerializedFilters),
                                                new SqlParameter("@CreatedBy", Id ),
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_CreateCampaign", parameters, out rowsAffected);
                return (rowsAffected > 0);
            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("AddLeadCompaign Lead {0}-{1}", Id, SerializedFilters), ex));
            }
            return false;
        }
    }
}