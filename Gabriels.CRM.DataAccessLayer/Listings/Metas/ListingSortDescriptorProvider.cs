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
			var sortDescriptor = new SortDescriptor<ListingESInfo>();
			var sortOrder = orderAscending ? SortOrder.Ascending : SortOrder.Descending;

			if (string.Equals(orderBy, "IdAgents", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(sortSelector =>
				{
					var fieldSortDescriptor = new FieldSortDescriptor<ListingESInfo>();
					fieldSortDescriptor = fieldSortDescriptor.Field(field => field.Agents[0].Id);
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
					fieldSortDescriptor.Order(sortOrder);
					return fieldSortDescriptor;
				});
			}
			else if (string.Equals(orderBy, "DateNewSource", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(sortSelector =>
				{
					var fieldSortDescriptor = new FieldSortDescriptor<ListingESInfo>();
					fieldSortDescriptor = fieldSortDescriptor.Field(field => field.Meta.Date.Added);
					fieldSortDescriptor.Order(sortOrder);
					return fieldSortDescriptor;
				});
			}
			else if (string.Equals(orderBy, "SoldOrRentedDate", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(sortSelector =>
				{
					var fieldSortDescriptor = new FieldSortDescriptor<ListingESInfo>();
					fieldSortDescriptor = fieldSortDescriptor.Field(field => field.Meta.Date.SoldOrRented);
					fieldSortDescriptor.Order(sortOrder);
					return fieldSortDescriptor;
				});
			}
			else if (string.Equals(orderBy, "Price", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(sortSelector =>
				{
					var fieldSortDescriptor = new FieldSortDescriptor<ListingESInfo>();
					fieldSortDescriptor = fieldSortDescriptor.Field(field => field.Price.Value);
					fieldSortDescriptor.Order(sortOrder);
					return fieldSortDescriptor;
				});
			}
			else if (string.Equals(orderBy, "DecodePropertyType", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(sortSelector =>
				{
					var fieldSortDescriptor = new FieldSortDescriptor<ListingESInfo>();
					fieldSortDescriptor = fieldSortDescriptor.Field(field => field.Features.PropertyType);
					fieldSortDescriptor.Order(sortOrder);
					return fieldSortDescriptor;
				});
			}
			else if (string.Equals(orderBy, "Bedroom", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(sortSelector =>
				{
					var fieldSortDescriptor = new FieldSortDescriptor<ListingESInfo>();
					fieldSortDescriptor = fieldSortDescriptor.Field(field => field.Features.Bedrooms);
					fieldSortDescriptor.Order(sortOrder);
					return fieldSortDescriptor;
				});
			}
			else if (string.Equals(orderBy, "BathsFull", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(sortSelector =>
				{
					var fieldSortDescriptor = new FieldSortDescriptor<ListingESInfo>();
					fieldSortDescriptor = fieldSortDescriptor.Field(field => field.Features.Baths.Full);
					fieldSortDescriptor.Order(sortOrder);
					return fieldSortDescriptor;
				});
			}
			else if (string.Equals(orderBy, "CodeMarketStatus", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(sortSelector =>
				{
					var fieldSortDescriptor = new FieldSortDescriptor<ListingESInfo>();
					fieldSortDescriptor = fieldSortDescriptor.Field(field => field.Meta.MarketStatus);
					fieldSortDescriptor.Order(sortOrder);
					return fieldSortDescriptor;
				});
			}
            else if (string.Equals(orderBy, "SqFeetInteriorDisplay", StringComparison.CurrentCultureIgnoreCase))
            {
                sortDescriptor = sortDescriptor.Field(sortSelector =>
                {
                    var fieldSortDescriptor = new FieldSortDescriptor<ListingESInfo>();
                    fieldSortDescriptor = fieldSortDescriptor.Field(field => field.Size.Interior.Imperial.Value);
                    fieldSortDescriptor.Order(sortOrder);
					if (sortOrder == SortOrder.Ascending)
					{
						fieldSortDescriptor.MissingFirst();
                    }
					else
					{
						fieldSortDescriptor.MissingLast();
                    }                   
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
