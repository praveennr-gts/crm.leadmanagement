using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Listings;

namespace Gabriels.CRM.DataAccessLayer.Listings
{
	public class ListingExpenseDAL : BaseDataAccessLayer, IListingExpenseDAL
	{
		public ListingExpenseDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<ListingExpenseInfo> AddListingExpenseAsync(string idListing, DateTime? date, string category, double amount,
			string comments, string attachments)
		{
			return await QueryFirstOrDefaultAsync<ListingExpenseInfo>("usp_Listing_CreateExpense", new
			{
				IdListing = idListing,
				DateCreated = date,
				Comments = comments,
				Attachments = attachments,
				Category = category,
				Amount = (SqlDbType)amount
			});
		}

		public async Task<int> DeleteListingExpenseAsync(int idListingExpense)
		{
			return await ExecuteAsync("usp_Listing_DeleteExpense", new
			{
				IdListingExpense = idListingExpense
			});
		}

		public async Task<IEnumerable<ListingExpenseInfo>> GetListingExpensesAsync(string idListing)
		{
			return await QueryAsync<ListingExpenseInfo>("usp_Listing_GetExpense", new
			{
				IdListing = idListing
			});
		}
		public async Task<IEnumerable<ListingExpenseCategoryInfo>> GetListingExpenseCategoriesByIdWebsiteAsync(
			int idWebsite)
		{
			return await QueryAsync<ListingExpenseCategoryInfo>("usp_CRM_GetListingExpenseCategories",
				new { idWebsite = idWebsite });
		}
	}
}
