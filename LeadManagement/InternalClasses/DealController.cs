using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.ModuleContainer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Gabriels.CRM.LeadManagement
{
	public static class DealController
	{
		public static bool AddDeal(int idAppUser,
			int idLead,
			string idListing,
			int? idDealStatus,
			string displayAddress,
			double listingPrice,
			string mlsId,
			double contractPrice,
			DateTime? startDate,
			DateTime? closingDate,
			int idDealSide,
			string idAgentBuy,
			string idAgentList,
			int? idDealType,
			double? referralAmount,
			decimal? referralRate)
		{
			var currentUser = AuthenticationManager.CurrentUser;

			var idAccount = currentUser.IdAccount;
			var idAccountGroup = currentUser.IdAccountGroup;
			var idUser = currentUser.IdUser;
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			try
			{
				IDataParameter[] parameters = 
				{
					new SqlParameter("@IdAppUser", idAppUser),
					new SqlParameter("@IdLead", idLead),
					new SqlParameter("@IdAccount", idAccount),
					new SqlParameter("@IdAccountGroup", idAccountGroup),
					new SqlParameter("@AddressDisplay", displayAddress),
					new SqlParameter("@IdListing", idListing),
					new SqlParameter("@IdDealStatus", idDealStatus),
					new SqlParameter("@ListingPrice", listingPrice),
					new SqlParameter("@MLSId", mlsId),
					new SqlParameter("@ContractPrice", contractPrice),
					new SqlParameter("@StartDate",
						timezoneBL.ConvertToServerTimeZone(startDate, currentUser.UTCOffsetMinutes)),
					new SqlParameter("@ClosingDate",
						timezoneBL.ConvertToServerTimeZone(closingDate, currentUser.UTCOffsetMinutes)),
					new SqlParameter("@IdDealSide", idDealSide),
					new SqlParameter("@IdAgentBuy ", idAgentBuy),
					new SqlParameter("@IdAgentList", idAgentList),
					new SqlParameter("@CreatedBy", idUser),
					new SqlParameter("@IdDealType", idDealType),
					new SqlParameter("@ReferralAmount", referralAmount),
					new SqlParameter("@ReferralRate", referralRate)
				};

				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_CRM_CreateDeal", parameters, out rowsAffected);
				return (rowsAffected > 0);

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(
					$"DealController AddDeal  Error for IdLead[{idLead}] IdListing[{idListing}] created by [{idUser}]",
					ex));
			}

			return false;
		}

		public static bool UpdateDeal(int idDeal,
			int? idLead,
			int? idDealStatus,
			double? listingPrice,
			double? contractPrice,
			DateTime? startDate,
			DateTime? closingDate,
			int? idDealSide,
			List<StringValue> idsAgentBuy,
			List<StringValue> idsAgentList,
			double? commissionBuy,
			double? commissionList,
			int? idDealType,
			string paidDate,
			double? referralAmount,
			decimal? referralRate)
		{
			var currentUser = AuthenticationManager.CurrentUser;
			var timezoneBL = Container.Resolve<ITimeZoneBL>();
			IDataParameter[] parameters =
			{
				new SqlParameter("@IdDeal", idDeal),
				//the following fields will not modify - for wrong address recreate the deal
				//new SqlParameter("@AddressDisplay", DisplayAddress),
				//new SqlParameter("@IdListing", IdListing),
				new SqlParameter("@IdDealStatus", idDealStatus),
				new SqlParameter("@IdDealType", idDealType),
				new SqlParameter("@IdLead", idLead),
				new SqlParameter("@ListingPrice", listingPrice),
				//new SqlParameter("@MLSId", MLSId),
				new SqlParameter("@ContractPrice", contractPrice),
				new SqlParameter("@StartDate",
					timezoneBL.ConvertToServerTimeZone(startDate, currentUser.UTCOffsetMinutes)),
				new SqlParameter("@ClosingDate",
					timezoneBL.ConvertToServerTimeZone(closingDate, currentUser.UTCOffsetMinutes)),
				new SqlParameter("@IdDealSide", idDealSide),
				new SqlParameter("@IdAgentBuy ", idsAgentBuy),
				new SqlParameter("@IdAgentList", idsAgentList),
				new SqlParameter("@CommissionBuy", commissionBuy),
				new SqlParameter("@CommissionList", commissionList),
				new SqlParameter("@PaidDate",
					timezoneBL.ConvertToServerTimeZone(timezoneBL.ConvertStringToDateTime(paidDate),
						currentUser.UTCOffsetMinutes)),
				new SqlParameter("@ReferralAmount", referralAmount),
				new SqlParameter("@ReferralRate", referralRate)
			};
			try
			{
				var joinedParameters = string.Join(" ,",
					parameters.Select(param => $" {param.ParameterName}='{Convert.ToString(param.Value)}' ")
						.ToArray());
				ExceptionLogger.LogException(new CRMException($"usp_CRM_UpdateDeal {joinedParameters}"));

				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_CRM_UpdateDeal", parameters, out rowsAffected);
				return rowsAffected > 0;

			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException($"DealController UpdateDeal  Error - IdDeal [{idDeal}]",
					ex));
			}

			return false;
		}

		/// <summary>
		/// Get all deals for the specified id lead.
		/// </summary>
		/// <param name="idLead">The lead for which the deals are returned.</param>
		/// <returns></returns>
		[Obsolete ("Should be replaced with DealsBL.GetDealsByIdLead instead.")]
		public static List<Deal> GetLeadDeals(int idLead)
		{
			var deals = new List<Deal>();
			IDataParameter[] parameters = {new SqlParameter("@IdLead", idLead)};
			try
			{
				var dealsSet = DbHelperSQL.RunProcedure("usp_CRM_GetDealsByIdLead", parameters, "deals");
				if (dealsSet != null)
				{
					deals.AddRange(from DataRow record in dealsSet.Tables[0].Rows select new Deal(record));
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException($"GetLeadDeals {idLead} Error ", ex));
				return null;
			}

			return deals;
		}

		public static bool DeleteDeal(int idDeal)
		{
			IDataParameter[] parameters = {new SqlParameter("@IdDeal", idDeal)};
			try
			{
				int rowsAffected;
				DbHelperSQL.RunProcedure("usp_CRM_DeleteDeal", parameters, out rowsAffected);
				return rowsAffected > 0;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException($"DealController DeleteDeal  Error - IdDeal [{idDeal}]",
					ex));
			}

			return false;
		}
	}
}