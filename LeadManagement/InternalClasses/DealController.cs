using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.ModuleContainer;

namespace Gabriels.CRM.LeadManagement
{
	public static class DealController
	{
		#region AddDeal
		public static bool AddDeal(int IdAppUser,
							int IdLead,
							string IdListing,
							int? IdDealStatus,
							string DisplayAddress,
							double ListingPrice,
							string MLSId,
							double ContractPrice,
							DateTime? startDate,
							DateTime? closingDate,
							int IdDealSide,
							string IdAgentBuy,
							string IdAgentList,
							int? IdDealType,
							double? ReferralAmount,
							decimal? ReferralRate
							)
		{
			var currentUser = AuthenticationManager.CurrentUser;

			int IdAccount = currentUser.IdAccount;
			int IdAccountGroup = currentUser.IdAccountGroup;
			string IdUser = currentUser.IdUser;
			List<KeyValuePair<string, int>> leadcounts = new List<KeyValuePair<string, int>>();
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			try
			{
				int rowsAffected = 0;

				SqlParameter[] parameters = new SqlParameter[]
												{
													new SqlParameter("@IdAppUser", IdAppUser),
													new SqlParameter("@IdLead", IdLead),
													new SqlParameter("@IdAccount", IdAccount),
													new SqlParameter("@IdAccountGroup", IdAccountGroup),
													new SqlParameter("@AddressDisplay", DisplayAddress),
													new SqlParameter("@IdListing", IdListing),
													new SqlParameter("@IdDealStatus", IdDealStatus),
													new SqlParameter("@ListingPrice", ListingPrice),
													new SqlParameter("@MLSId", MLSId),
													new SqlParameter("@ContractPrice", ContractPrice),
													new SqlParameter("@StartDate", timezoneBL.ConvertToServerTimeZone(startDate, currentUser.UTCOffsetMinutes)),
													new SqlParameter("@ClosingDate", timezoneBL.ConvertToServerTimeZone(closingDate, currentUser.UTCOffsetMinutes)),
													new SqlParameter("@IdDealSide", IdDealSide),
													new SqlParameter("@IdAgentBuy ", IdAgentBuy),
													new SqlParameter("@IdAgentList", IdAgentList),
													new SqlParameter("@CreatedBy", IdUser),
													new SqlParameter("@IdDealType", IdDealType),
													new SqlParameter("@ReferralAmount", ReferralAmount),
													new SqlParameter("@ReferralRate", ReferralRate)
												};

				rowsAffected = 0;
				DbHelperSQL.RunProcedure("usp_CRM_CreateDeal", parameters, out rowsAffected);
				return (rowsAffected > 0);

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("DealController AddDeal  Error for IdLead[{0}] IdListing[{1}] created by [{2}]", IdLead, IdListing, IdUser), ex));

			}
			return false;

		}
		#endregion
		#region UpdateDeal

		public static bool UpdateDeal(int IdDeal,
							int? IdLead,
							int? IdDealStatus,
							double? ListingPrice,
							double? ContractPrice,
							DateTime? startDate,
							DateTime? closingDate,
							int? idDealSide,
							string IdAgentBuy,
							string IdAgentList,
							double? CommissionBuy,
							double? CommissionList,
							int? IdDealType,
							string PaidDate,
							double? ReferralAmount,
							decimal? ReferralRate
							)
		{
			List<KeyValuePair<string, int>> leadcounts = new List<KeyValuePair<string, int>>();
			var currentUser = AuthenticationManager.CurrentUser;
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			SqlParameter[] parameters = new SqlParameter[]
											{
												new SqlParameter("@IdDeal", IdDeal),
												//the following fields will not modify - for wrong address recreate the deal
												//new SqlParameter("@AddressDisplay", DisplayAddress),
												//new SqlParameter("@IdListing", IdListing),
												new SqlParameter("@IdDealStatus", IdDealStatus),
												new SqlParameter("@IdDealType", IdDealType),
												new SqlParameter("@IdLead", IdLead),
												new SqlParameter("@ListingPrice", ListingPrice),
												//new SqlParameter("@MLSId", MLSId),
												new SqlParameter("@ContractPrice", ContractPrice),
												new SqlParameter("@StartDate", timezoneBL.ConvertToServerTimeZone(startDate, currentUser.UTCOffsetMinutes)),
												new SqlParameter("@ClosingDate", timezoneBL.ConvertToServerTimeZone(closingDate, currentUser.UTCOffsetMinutes)),
												new SqlParameter("@IdDealSide", idDealSide),
												new SqlParameter("@IdAgentBuy ", IdAgentBuy),
												new SqlParameter("@IdAgentList", IdAgentList),
												new SqlParameter("@CommissionBuy", CommissionBuy),
												new SqlParameter("@CommissionList", CommissionList),
												new SqlParameter("@PaidDate", timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(PaidDate), currentUser.UTCOffsetMinutes)),
												new SqlParameter("@ReferralAmount", ReferralAmount),
												new SqlParameter("@ReferralRate", ReferralRate)
											};
			try
			{
				string strSqlProcedureLog = "usp_CRM_UpdateDeal" + String.Join(" ,", parameters.Select(T => String.Format(" {0}='{1}' ", T.ParameterName, Convert.ToString(T.Value))).ToArray());
				ExceptionLogger.LogException(new CRMException(strSqlProcedureLog));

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
		#region GetLeadDeals
		public static List<Deal> GetLeadDeals(int IdLead, string WebsiteUrl)
		{
			List<Deal> deals = new List<Deal>();
			SqlParameter[] parameters = new SqlParameter[]
											{
												new SqlParameter("@IdLead", IdLead)
											};
			try
			{
				DataSet dealsSet = DbHelperSQL.RunProcedure("usp_CRM_GetDealsByIdLead", parameters, "deals");
				if (dealsSet != null)
				{
					deals.AddRange(from DataRow record in dealsSet.Tables[0].Rows select new Deal(record, WebsiteUrl));
				}

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(String.Format("GetLeadDeals {0} Error ", IdLead), ex));
				return null;
			}
			return deals;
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