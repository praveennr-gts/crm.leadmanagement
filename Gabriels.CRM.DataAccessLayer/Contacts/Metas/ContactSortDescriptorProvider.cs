using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Nest;
using System;
using System.Linq;
using System.Linq.Expressions;
using Gabriels.CRM.DataAccessLayer.Contacts.Search;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Metas
{
	internal class ContactSortDescriptorProvider : IContactSortDescriptorProvider
	{
		private readonly IContactsFieldSuffixProvider _contactsFieldSuffixProvider;

		public ContactSortDescriptorProvider(IContactsFieldSuffixProvider contactsFieldSuffixProvider)
		{
			_contactsFieldSuffixProvider = contactsFieldSuffixProvider;
		}
		public SortDescriptor<ContactESInfo> GetSortDescriptor(string orderBy, bool orderAscending)
		{
			SortDescriptor<ContactESInfo> sortDescriptor = new SortDescriptor<ContactESInfo>();
			var sortOrder = orderAscending ? SortOrder.Ascending : SortOrder.Descending;

			if (string.Equals(orderBy, "FirstName", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(sortSelector =>
				{
					var fieldSortDescriptor = new FieldSortDescriptor<ContactESInfo>();
					fieldSortDescriptor = fieldSortDescriptor.Field(field => field.FirstName.Suffix(_contactsFieldSuffixProvider.Keyword));
					fieldSortDescriptor.Order(sortOrder);
					return fieldSortDescriptor;
				}); 
			}
			else if (string.Equals(orderBy, "LastName", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(sortSelector =>
				{
					var fieldSortDescriptor = new FieldSortDescriptor<ContactESInfo>();
					fieldSortDescriptor = fieldSortDescriptor.Field(field => field.LastName.Suffix(_contactsFieldSuffixProvider.Keyword));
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
			else if (string.Equals(orderBy, "Status", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(sortSelector =>
				{
					var fieldSortDescriptor = new FieldSortDescriptor<ContactESInfo>();
					fieldSortDescriptor = fieldSortDescriptor.Field(field => field.ContactStatus);
					fieldSortDescriptor.Order(sortOrder);
					return fieldSortDescriptor;
				});
			}
			else if (string.Equals(orderBy, "ContactType", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(sortSelector =>
				{
					var fieldSortDescriptor = new FieldSortDescriptor<ContactESInfo>();
					fieldSortDescriptor = fieldSortDescriptor.Field(field => field.Types);
					fieldSortDescriptor.Order(sortOrder);
					return fieldSortDescriptor;
				});
			}
			else if (string.Equals(orderBy, "Consultant", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(sortSelector =>
				{
					var fieldSortDescriptor = new FieldSortDescriptor<ContactESInfo>();
					fieldSortDescriptor = fieldSortDescriptor.Field(field => field.Consultant);
					fieldSortDescriptor.Order(sortOrder);
					return fieldSortDescriptor;
				});
			}
			else if (string.Equals(orderBy, "Source", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(sortSelector =>
				{
					var fieldSortDescriptor = new FieldSortDescriptor<ContactESInfo>();
					fieldSortDescriptor = fieldSortDescriptor.Field(field => field.Lead.Type);
					fieldSortDescriptor = fieldSortDescriptor.Nested(selector => selector.Path(path => path.Lead));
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
