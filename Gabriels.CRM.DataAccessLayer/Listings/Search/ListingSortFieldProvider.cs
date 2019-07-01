using System;
using System.Linq.Expressions;
using Gabriels.CRM.DataAccessLayer.Entities.ListingsES.Listing;
using Nest;

namespace Gabriels.CRM.DataAccessLayer.Listings.Search
{
	class ListingSortFieldProvider : IListingSortFieldProvider
	{
		public ListingSortFieldProvider()
		{ }

		public SortField GetSortField(string orderBy, bool orderAscending, QueryContainer queryContainer)
		{
			SortField sortField;

			if (string.Equals(orderBy, "IdAgents", StringComparison.CurrentCultureIgnoreCase))
			{
				sortField = new SortField
				{
					Field = new Field((Expression<Func<ListingESInfo, object>>)(item => item.Agents[0].Id))
				};
			}
			else if (string.Equals(orderBy, "DateLastLoaded", StringComparison.CurrentCultureIgnoreCase))
			{
				sortField = new SortField
				{
					Field = new Field((Expression<Func<ListingESInfo, object>>)(item => item.Meta.Date.LastUpdated))
				};
			}
			else
			{
				return null;
			}

			if (!orderAscending)
			{
				sortField.Order = SortOrder.Descending;
			}

			return sortField;
		}
	}
}
