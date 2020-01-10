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
							int IdAgentBuy,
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
							string DealSide,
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

			int? idDealSide = null;
			if (DealSide != null)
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
		#region GetDeals

		public static Tuple<List<Deal>, int> GetDeals(int? recordsFrom, int? recordsTo, string searchTerm, string orderBy,
			bool? orderAscending, int? dealStatus, int? channel, DateTime? startDate, DateTime? endDate,
			List<BusinessLayer.Entities.Contacts.ContactType> contactTypes)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			var website = currentUser.Website;

			var timezoneBL = Container.Resolve<ITimeZoneBL>();

			var deals = new List<Deal>();
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdAppUser", currentUser.IdAppUser),
				new SqlParameter("@RecordsFrom", recordsFrom),
				new SqlParameter("@RecordsTo", recordsTo),
				new SqlParameter("@SearchTerm", searchTerm),
				new SqlParameter("@OrderBy", orderBy),
				new SqlParameter("@OrderAscending", orderAscending),
				new SqlParameter("@DealStatus", dealStatus),
				new SqlParameter("@Channel", channel),
				new SqlParameter("@StartDate", timezoneBL.ConvertToServerTimeZone(startDate, currentUser.UTCOffsetMinutes)),
				new SqlParameter("@EndDate", timezoneBL.ConvertToServerTimeZone(endDate, currentUser.UTCOffsetMinutes)),
				new SqlParameter("@ContactType",
					LeadManagementHelper.ConvertToDataTable(
						contactTypes.ConvertAll(item => new {item.IdContactType, item.Name, item.Action})))
				{
					SqlDbType = SqlDbType.Structured
				}
			};
			try
			{
				var dealsSet = DbHelperSQL.RunProcedure("usp_CRM_GetDeals", parameters, "deals");
				var totalResults = 0;
				if (dealsSet != null)
				{
					deals.AddRange(from DataRow record in dealsSet.Tables[0].Rows select new Deal(record, website.WebsiteUrl));
					totalResults = dealsSet.Tables[0].Rows.Count > 0 ? Convert.ToInt32(dealsSet.Tables[0].Rows[0]["TotalResults"]) : 0;
				}

				return new Tuple<List<Deal>, int>(deals, totalResults);
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(
					new CRMException(
						String.Format("CRM Agent Retrieving deals for {0} Error ",
							(string.IsNullOrEmpty(currentUser.IdAgent) ? currentUser.IdAccount.ToString() : currentUser.IdAgent)), ex));

			}
			return null;
		}

		public static Deal GetDeal(int IdDeal)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			string AuthenticationToken = currentUser.Token;
			Website Website = currentUser.Website;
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