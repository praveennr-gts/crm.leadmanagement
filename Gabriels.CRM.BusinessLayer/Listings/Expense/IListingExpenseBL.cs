using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Listings;

namespace Gabriels.CRM.BusinessLayer.Listings.Expense
{
	public interface IListingExpenseBL
	{
		Task<ListingExpense> AddListingExpenseAsync(string idListing, string date, string category, double amount,
			string comments, string attachments);
		Task<bool> DeleteListingExpenseAsync(int idListingExpense);
		Task<IEnumerable<ListingExpense>> GetListingExpensesAsync(string idListing);
		Task<IEnumerable<ListingExpenseCategory>> GetListingExpenseCategoriesByIdWebsiteAsync(int idWebsite);
	}
}
