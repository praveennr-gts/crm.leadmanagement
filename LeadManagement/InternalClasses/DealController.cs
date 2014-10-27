using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using Gabriels.CRM.LeadCore.Exceptions;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.LeadManagement
{
    public static class DealController
    {
        #region AddDeal
        public static bool AddDeal(int IdAccount, 
                            int IdAccountGroup, 
                            int IdLead, 
                            string IdListing,
                            int? IdDealStatus,
                            string DisplayAddress,
                            string PropertyThumbnail,
                            double ListingPrice,
                            string MLSId,
                            double ContractPrice,
                            string ClosingDate,
                            int IdDealSide,
                            int IdAgentBuy,
                            string IdAgentList,
                            double CommissionRateBuy,
                            double CommissionRateList,
                            string IdUser
                            )
        {
            
            List<KeyValuePair<string, int>> leadcounts = new List<KeyValuePair<string, int>>();
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                                                {
                                                    new SqlParameter("@IdRecord", IdListing),
                                                    new SqlParameter("@PropertyThumbnail", PropertyThumbnail),
                                                    new SqlParameter("@Title", DisplayAddress )
                                                };
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_Utility_AppendRecordLookup", parameters, out rowsAffected);
                parameters = new SqlParameter[]
                                               {
                                                   new SqlParameter("@IdLead", IdLead),
                                                   new SqlParameter("@IdAccount", IdAccount),
                                                   new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                   new SqlParameter("@AddressDisplay", DisplayAddress),
                                                   new SqlParameter("@IdListing", IdListing),
                                                   new SqlParameter("@IdDealStatus", IdDealStatus),
                                                   new SqlParameter("@ListingPrice", ListingPrice),
                                                   new SqlParameter("@MLSId", MLSId),
                                                   new SqlParameter("@ContractPrice", ContractPrice),
                                                   new SqlParameter("@ClosingDate", ClosingDate),
                                                   new SqlParameter("@IdDealSide", IdDealSide),
                                                   new SqlParameter("@IdAgentBuy ", IdAgentBuy),
                                                   new SqlParameter("@IdAgentList", IdAgentList),
                                                   new SqlParameter("@CommissionRateBuy", CommissionRateBuy),
                                                   new SqlParameter("@CommissionRateList ", CommissionRateList),
                                                   new SqlParameter( "@CreatedBy", IdUser)
                                               };
            
                rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_CreateDeal", parameters, out rowsAffected);
                return (rowsAffected > 0);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("DealController AddDeal  Error for IdLead[{0}] IdListing[{1}] created by [{2}]",  IdLead, IdListing, IdUser), ex));

            }
            return false;

        }
        #endregion
        #region UpdateDeal

        public static bool UpdateDeal(int IdDeal,
                            int? IdLead,
                            string IdListing,
                            int? IdDealStatus,
                            string DisplayAddress,
                            double? ListingPrice,
                            string MLSId,
                            double? ContractPrice,
                            string ClosingDate,
                            string DealSide,
                            string IdAgentBuy,
                            string IdAgentList,
                            double? CommissionRateBuy,
                            double? CommissionRateList
                            )
        {

            int? idDealSide = null;
            if (DealSide!=null)
            {
                switch (DealSide.ToLower())
                {
                    case "both":
                        idDealSide = 3;
                        break;
                    case "list":
                        idDealSide = 2;
                        break;
                    case "buy":
                        idDealSide = 1;
                        break;
                }
            }
            
            List<KeyValuePair<string, int>> leadcounts = new List<KeyValuePair<string, int>>();
            SqlParameter[] parameters = new SqlParameter[]
                                           {
                                               new SqlParameter("@IdDeal", IdDeal),
                                               new SqlParameter("@AddressDisplay", DisplayAddress),
                                               new SqlParameter("@IdListing", IdListing),
                                               new SqlParameter("@IdDealStatus", IdDealStatus),
                                               new SqlParameter("@IdLead", IdLead),
                                               new SqlParameter("@ListingPrice", ListingPrice),
                                               new SqlParameter("@MLSId", MLSId),
                                               new SqlParameter("@ContractPrice", ContractPrice),
                                               new SqlParameter("@ClosingDate", ClosingDate),
                                               new SqlParameter("@IdDealSide", idDealSide),
                                               new SqlParameter("@IdAgentBuy ", IdAgentBuy),
                                               new SqlParameter("@IdAgentList", IdAgentList),
                                               new SqlParameter("@CommissionRateBuy", CommissionRateBuy),
                                               new SqlParameter("@CommissionRateList ", CommissionRateList)
                                           };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_UpdateDeal", parameters, out rowsAffected);
                return (rowsAffected > 0);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("DealController UpdateDeal  Error - IdDeal [{0}]", IdDeal), ex));

            }
            return false;

        }
        #endregion
        #region GetDeals
        public static List<Deal> GetDeals(int IdAccount, int IdAccountGroup, string IdUser, Website Website)
        {
            List<Deal> deals = new List<Deal>();
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdAgent", IdUser),
                                                new SqlParameter("@IdAccountGroup", IdAccountGroup),
                                                new SqlParameter("@IdAccount", IdAccount)
                                            };
            try
            {
                DataSet dealsSet = DbHelperSQL.RunProcedure("usp_CRM_GetDeals", parameters, "deals");
                if (dealsSet != null)
                {
                    deals.AddRange(from DataRow record in dealsSet.Tables[0].Rows select new Deal(record, Website.WebsiteUrl));
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM Agent Retrieving deals for {0} Error ", IdUser), ex));

            }
            return deals;
        }
        public static Deal GetDeal(int IdDeal, Website Website, string AuthenticationToken)
        {
            Deal deal = null;
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdDeal", IdDeal),
                                                new SqlParameter("@AuthenticationToken", AuthenticationToken),
                                            };
            try
            {
                DataSet dealSet = DbHelperSQL.RunProcedure("usp_CRM_GetDealById", parameters, "deal");
                if (dealSet != null)
                {
                    deal = new Deal(dealSet.Tables[0].Rows[0], Website.WebsiteUrl);
                }

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(
                    new CRMException(String.Format("CRM Agent Retrieving deal IdDeal {0} Error ", IdDeal), ex));

            }
            return deal;
        }
        #endregion
        #region DeleteDeal
        public static bool DeleteDeal(int IdDeal)
        {
            SqlParameter[] parameters = new SqlParameter[]
                                            {
                                                new SqlParameter("@IdDeal", IdDeal)
                                            };
            try
            {
                int rowsAffected = 0;
                DbHelperSQL.RunProcedure("usp_CRM_DeleteDeal", parameters, out rowsAffected);
                return (rowsAffected > 0);

            }
            catch (Exception ex)
            {
                ExceptionLogger.LogException(new CRMException(String.Format("DealController DeleteDeal  Error - IdDeal [{0}]", IdDeal), ex));

            }
            return false;
        }
        #endregion
    }
}