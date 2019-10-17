using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Nest;
using System;
using System.Collections.Generic;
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
				sortDescriptor = sortDescriptor.Field(new Field((Expression<Func<ContactESInfo, object>>)(item => item.FirstName.Suffix(_fieldSuffixProvider.Keyword))), sortOrder);
				sortDescriptor = sortDescriptor.Field(new Field((Expression<Func<ContactESInfo, object>>)(item => item.LastName.Suffix(_fieldSuffixProvider.Keyword))), sortOrder);
			}
			else if (string.Equals(orderBy, "Email", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(new Field((Expression<Func<ContactESInfo, object>>)(item => item.Emails.First().Email.Suffix(_fieldSuffixProvider.Keyword))), sortOrder);
			}
			else if (string.Equals(orderBy, "LeadStatusName", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(new Field((Expression<Func<ContactESInfo, object>>)(item => item.Lead.Status)), sortOrder);
			}
			else if (string.Equals(orderBy, "LastActive", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(new Field((Expression<Func<ContactESInfo, object>>)(item => item.Date.LastActive)), sortOrder);
			}
			else if (string.Equals(orderBy, "AgentName", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(new Field((Expression<Func<ContactESInfo, object>>)(item => item.AgentName)), sortOrder);
			}
			else if (string.Equals(orderBy, "DateAssigned", StringComparison.CurrentCultureIgnoreCase))
			{
				sortDescriptor = sortDescriptor.Field(new Field((Expression<Func<ContactESInfo, object>>)(item => item.Date.DateAssigned)), sortOrder);
			}
			else
			{
				sortDescriptor = sortDescriptor.Field(new Field((Expression<Func<ContactESInfo, object>>)(item => item.Date.DateCreated)), sortOrder);
			}

			return sortDescriptor;
		}
	}
}
