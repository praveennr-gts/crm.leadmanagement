using System;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing;
using Nest;

namespace Gabriels.CRM.DataAccessLayer.Listings.Search
{
	class ListingSortDescriptorProvider : IListingSortDescriptorProvider
	{
		public ListingSortDescriptorProvider()
		{ }

		public SortDescriptor<ListingESInfo> GetSortDescriptor(string orderBy, bool orderAscending)
		{
			SortDescriptor<ListingESInfo> sortDescriptor = new SortDescriptor<ListingESInfo>();
			var sortOrder = orderAscending ? SortOrder.Ascending : SortOrder.Descending;

			if (string.Equals(orderBy, "IdAgents", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(sortSelector =>
				{
					var fieldSortDescriptor = new FieldSortDescriptor<ListingESInfo>();
					fieldSortDescriptor = fieldSortDescriptor.Field(field => field.Agents[0].Id);
					fieldSortDescriptor = fieldSortDescriptor.Nested(selector => selector.Path(path => path.Agents[0]));
					fieldSortDescriptor.Order(sortOrder);
					return fieldSortDescriptor;
				});
			}
			else if (string.Equals(orderBy, "DateLastLoaded", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(sortSelector =>
				{
					var fieldSortDescriptor = new FieldSortDescriptor<ListingESInfo>();
					fieldSortDescriptor = fieldSortDescriptor.Field(field => field.Meta.Date.LastUpdated);
					fieldSortDescriptor = fieldSortDescriptor.Nested(selector => selector.Path(path => path.Meta.Date));
					fieldSortDescriptor.Order(sortOrder);
					return fieldSortDescriptor;
				});
			}
			else
			{
				return null;
			}

			return sortDescriptor;
		}
	}
}
