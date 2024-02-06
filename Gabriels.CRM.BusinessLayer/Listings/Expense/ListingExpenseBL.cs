using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayerContracts.Listings;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Listings.Expense
{
	public class ListingExpenseBL: BaseBL, IListingExpenseBL
	{
		private readonly IListingExpenseDAL _listingExpenseDAL;
		private readonly ITimeZoneBL _timeZoneBL;
		private readonly IApplicationUserProvider _applicationUserProvider;

		public ListingExpenseBL(IListingExpenseDAL listingExpenseDAL, ITimeZoneBL timeZoneBL, IApplicationUserProvider applicationUserProvider)
		{
			_listingExpenseDAL = listingExpenseDAL;
			_timeZoneBL = timeZoneBL;
			_applicationUserProvider = applicationUserProvider;
		}

		public async Task<ListingExpense> AddListingExpenseAsync(string idListing, string date, string category, double amount,
			string comments, string attachments)
		{
			var currentUser = _applicationUserProvider.GetApplicationUser();
			var dateModified = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(date),
				currentUser.UTCOffsetMinutes);
			var result = await _listingExpenseDAL.AddListingExpenseAsync(idListing, dateModified, category, amount, comments, attachments);

			var listingExpense = Mapper.Map<ListingExpense>(result);
			listingExpense.Date = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(listingExpense.Date,
				currentUser.UTCOffsetMinutes), "M/d/yyyy");
			return listingExpense;
		}

		public async Task<bool> DeleteListingExpenseAsync(int idListingExpense)
		{
			return (await _listingExpenseDAL.DeleteListingExpenseAsync(idListingExpense)) > 0;
		}

		public async Task<IEnumerable<ListingExpense>> GetListingExpensesAsync(string idListing)
		{
			var result = await _listingExpenseDAL.GetListingExpensesAsync(idListing);
			var listingExpenses = Mapper.Map<IEnumerable<ListingExpense>>(result)?.ToList();
			if (listingExpenses == null)
			{
				return new List<ListingExpense>();
			}
			
			var user = _applicationUserProvider.GetApplicationUser();
			foreach (var listingExpense in listingExpenses)
			{
				listingExpense.Date = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(listingExpense.Date, user.UTCOffsetMinutes), "M/d/yyyy");
			}

			return listingExpenses;
		}

		public async Task<IEnumerable<ListingExpenseCategory>> GetListingExpenseCategoriesByIdWebsiteAsync(int idWebsite)
		{
			var result = await _listingExpenseDAL.GetListingExpenseCategoriesByIdWebsiteAsync(idWebsite);

			return Mapper.Map<IEnumerable<ListingExpenseCategory>>(result);
		}
	}
}
