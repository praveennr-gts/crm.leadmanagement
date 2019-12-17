using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.LeadManagement;
using System;
using System.Collections.Generic;

namespace LeadManagement.ajax
{
	public abstract partial class AjaxHandler
	{
		protected static Dictionary<Tuple<Type, PageAction>, List<string>> PageActionsPermissionsDictionary =
			new Dictionary<Tuple<Type, PageAction>, List<string>>
			{
				//Business Documents
				{
					new Tuple<Type, PageAction>(typeof(ListingDocumentsHandler), PageAction.DeleteListingDocument),
					new List<string> {PermissionKey.DeletePrintListingTemplate}
				},
				{
					new Tuple<Type, PageAction>(typeof(ListingDocumentsHandler), PageAction.DeleteEmailListingTemplate),
					new List<string> {PermissionKey.DeleteEmailListingTemplate}
				},

				//Calendar
				{
					new Tuple<Type, PageAction>(typeof(CalendarHandler), PageAction.ViewAll),
					new List<string> {PermissionKey.ViewCalendar}
				},
				{
					new Tuple<Type, PageAction>(typeof(CalendarHandler), PageAction.ViewAllEvents),
					new List<string> {PermissionKey.ViewCalendar}
				},
				{
					new Tuple<Type, PageAction>(typeof(CalendarHandler), PageAction.ViewScheduled),
					new List<string> {PermissionKey.ViewCalendar}
				},
				{
					new Tuple<Type, PageAction>(typeof(CalendarHandler), PageAction.AddEvent),
					new List<string> {PermissionKey.AddEditEvent}
				},
				{
					new Tuple<Type, PageAction>(typeof(CalendarHandler), PageAction.AddRecurringEvent),
					new List<string> {PermissionKey.AddEditEvent}
				},
				{
					new Tuple<Type, PageAction>(typeof(CalendarHandler), PageAction.AddAssistantAvailability),
					new List<string> {PermissionKey.AddEditAvailability}
				},
				{
					new Tuple<Type, PageAction>(typeof(CalendarHandler), PageAction.UpdateAssistantAvailability),
					new List<string> {PermissionKey.AddEditAvailability}
				},

				//Contacts
				{
					new Tuple<Type, PageAction>(typeof(ContactsHandler), PageAction.Detail),
					new List<string> {PermissionKey.ViewContact}
				},
				{
					new Tuple<Type, PageAction>(typeof(ContactsHandler), PageAction.AddContact),
					new List<string> {PermissionKey.AddEditContact}
				},
				{
					new Tuple<Type, PageAction>(typeof(ContactsHandler), PageAction.UpdateContact),
					new List<string> {PermissionKey.AddEditContact}
				},
				{
					new Tuple<Type, PageAction>(typeof(ContactsHandler), PageAction.ConvertContactToLead),
					new List<string> {PermissionKey.ConvertToLead}
				},
				{
					new Tuple<Type, PageAction>(typeof(ContactsHandler), PageAction.RemoveTags),
					new List<string> {PermissionKey.RemoveTags}
				},
				{
					new Tuple<Type, PageAction>(typeof(ContactsHandler), PageAction.DeleteContact),
					new List<string> {PermissionKey.DeleteContact}
				},
				{
					new Tuple<Type, PageAction>(typeof(ContactsHandler), PageAction.DeleteContacts),
					new List<string> {PermissionKey.DeleteContact}
				},


				//Settings Users
				{
					new Tuple<Type, PageAction>(typeof(CalendarHandler), PageAction.ViewAllRsvpEvents),
					new List<string> {PermissionKey.ViewRsvpEvents}
				},
				{
					new Tuple<Type, PageAction>(typeof(CalendarHandler), PageAction.CreateRsvpEvent),
					new List<string> {PermissionKey.AddEditRsvpEvent}
				},
				{
					new Tuple<Type, PageAction>(typeof(CalendarHandler), PageAction.UpdateRsvpEvent),
					new List<string> {PermissionKey.AddEditRsvpEvent}
				},
			};


		protected static Dictionary<Tuple<Type, PageAction>, string> PageActionsConfigurationFeatureDictionary =
			new Dictionary<Tuple<Type, PageAction>, string>
			{
			};
	}
}