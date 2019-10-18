using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Nest;
using System;
using System.Linq;
using System.Linq.Expressions;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Metas
{
	class ContactSortDescriptorProvider : IContactSortDescriptorProvider
	{
		private readonly IFieldSuffixProvider _fieldSuffixProvider;

		public ContactSortDescriptorProvider(IFieldSuffixProvider fieldSuffixProvider)
		{
			_fieldSuffixProvider = fieldSuffixProvider;
		}
		public SortDescriptor<ContactESInfo> GetSortDescriptor(string orderBy, bool orderAscending)
		{
			SortDescriptor<ContactESInfo> sortDescriptor = new SortDescriptor<ContactESInfo>();
			var sortOrder = orderAscending ? SortOrder.Ascending : SortOrder.Descending;

			if (string.Equals(orderBy, "Name", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(sortSelector => 
					{
					var fieldSortDescriptor = new FieldSortDescriptor<ContactESInfo>();
					fieldSortDescriptor = fieldSortDescriptor.Field(field => field.FirstName.Suffix(_fieldSuffixProvider.Keyword));
					fieldSortDescriptor = fieldSortDescriptor.Field(field => field.LastName.Suffix(_fieldSuffixProvider.Keyword));
					fieldSortDescriptor.Order(sortOrder);
					return fieldSortDescriptor;
				});
			}
			else if (string.Equals(orderBy, "Email", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(sortSelector =>
				{
					var fieldSortDescriptor = new FieldSortDescriptor<ContactESInfo>();
					fieldSortDescriptor = fieldSortDescriptor.Field(field => field.Emails);
					fieldSortDescriptor = fieldSortDescriptor.Nested(selector => selector.Path(path => path.Emails));
					fieldSortDescriptor.Order(sortOrder);
					return fieldSortDescriptor;
				});
			}
			else if (string.Equals(orderBy, "LeadStatusName", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(sortSelector =>
				{
					var fieldSortDescriptor = new FieldSortDescriptor<ContactESInfo>();
					fieldSortDescriptor = fieldSortDescriptor.Field(field => field.Lead.Status);
					fieldSortDescriptor.Order(sortOrder);
					return fieldSortDescriptor;
				});
			}
			else if (string.Equals(orderBy, "LastActive", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(sortSelector =>
				{
					var fieldSortDescriptor = new FieldSortDescriptor<ContactESInfo>();
					fieldSortDescriptor = fieldSortDescriptor.Field(field => field.Date.LastActive);
					fieldSortDescriptor = fieldSortDescriptor.Nested(selector => selector.Path(path => path.Date));
					fieldSortDescriptor.Order(sortOrder);
					return fieldSortDescriptor;
				});
			}
			else if (string.Equals(orderBy, "AgentName", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(sortSelector =>
				{
					var fieldSortDescriptor = new FieldSortDescriptor<ContactESInfo>();
					fieldSortDescriptor = fieldSortDescriptor.Field(field => field.AgentName);
					fieldSortDescriptor.Order(sortOrder);
					return fieldSortDescriptor;
				});
			}
			else if (string.Equals(orderBy, "DateAssigned", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(sortSelector =>
				{
					var fieldSortDescriptor = new FieldSortDescriptor<ContactESInfo>();
					fieldSortDescriptor = fieldSortDescriptor.Field(field => field.Date.DateAssigned);
					fieldSortDescriptor = fieldSortDescriptor.Nested(selector => selector.Path(path => path.Date));
					fieldSortDescriptor.Order(sortOrder);
					return fieldSortDescriptor;
				});
			}
			else
			{
				sortDescriptor = sortDescriptor.Field(sortSelector =>
				{
					var fieldSortDescriptor = new FieldSortDescriptor<ContactESInfo>();
					fieldSortDescriptor = fieldSortDescriptor.Field(field => field.Date.DateCreated);
					fieldSortDescriptor = fieldSortDescriptor.Nested(selector => selector.Path(path => path.Date));
					fieldSortDescriptor.Order(sortOrder);
					return fieldSortDescriptor;
				});
			}

			return sortDescriptor;
		}
	}
}
