using System;
using System.Linq;
using System.Linq.Expressions;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Nest;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Search
{
	class ContactSortFieldProvider : IContactSortFieldProvider
	{
		private readonly IFieldSuffixProvider _fieldSuffixProvider;

		public ContactSortFieldProvider(IFieldSuffixProvider fieldSuffixProvider)
		{
			_fieldSuffixProvider = fieldSuffixProvider;
		}
		public SortField GetSortField(string orderBy, bool orderAscending)
		{
			SortField sortField;

			if (string.Equals(orderBy, "Name", StringComparison.CurrentCultureIgnoreCase))
			{
				sortField = new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Name.Suffix(_fieldSuffixProvider.Keyword)))
				};
			}
			else if (string.Equals(orderBy, "IdContactGroup", StringComparison.CurrentCultureIgnoreCase))
			{
				sortField = new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.ContactGroup))
				};
			}
			else if (string.Equals(orderBy, "Email", StringComparison.CurrentCultureIgnoreCase))
			{
				sortField = new SortField
				{
					Field =  new Field((Expression<Func<ContactESInfo, object>>)(item => item.Emails.First().EmailAddress.Suffix(_fieldSuffixProvider.Keyword))),
					Nested = new NestedSort
					{
						Path = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Emails)),
						Filter = new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.Emails.First().IsPrimary).Value(true))
					}
				};
			}
			else if (string.Equals(orderBy, "LeadStatusName", StringComparison.CurrentCultureIgnoreCase))
			{
				sortField = new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Lead.Status)),
				};
			}
			else if (string.Equals(orderBy, "LastActive", StringComparison.CurrentCultureIgnoreCase))
			{
				sortField = new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Date.LastActive)),
				};
			}
			else if (string.Equals(orderBy, "AgentName", StringComparison.CurrentCultureIgnoreCase))
			{
				sortField = new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.AgentName))
				};
			}
			else
			{
				sortField = new SortField
				{
					Field = new Field((Expression<Func<ContactESInfo, object>>)(item => item.Date.DateCreated)),
				};
			}

			if (!orderAscending)
			{
				sortField.Order = SortOrder.Descending;
			}

			return sortField;
		}
	}
}
