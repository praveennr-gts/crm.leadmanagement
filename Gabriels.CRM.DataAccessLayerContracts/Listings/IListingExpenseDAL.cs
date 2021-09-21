using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;

namespace Gabriels.CRM.DataAccessLayerContracts.Listings
{
	public interface IListingExpenseDAL
	{
		Task<ListingExpenseInfo> AddListingExpenseAsync(string idListing, DateTime? date, string category,
			double amount, string comments, string attachments);
		Task<int> DeleteListingExpenseAsync(int idListingExpense);
		Task<IEnumerable<ListingExpenseInfo>> GetListingExpensesAsync(string idListing);
		Task<IEnumerable<ListingExpenseCategoryInfo>> GetListingExpenseCategoriesByIdWebsiteAsync(int idWebsite);
	}
}
