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
				//Business Deals
				{
					new Tuple<Type, PageAction>(typeof(DealsHandler), PageAction.AddDeal),
					new List<string> {PermissionKey.AddEditDeal}
				},
				{
					new Tuple<Type, PageAction>(typeof(DealsHandler), PageAction.UpdateDeal),
					new List<string> {PermissionKey.AddEditDeal}
				},
				{
					new Tuple<Type, PageAction>(typeof(DealsHandler), PageAction.DeleteDeal),
					new List<string> {PermissionKey.DeleteDeal}
				},
				{
					new Tuple<Type, PageAction>(typeof(DealsHandler), PageAction.GetDealStatus),
					new List<string> {PermissionKey.ViewDeal}
				},
				{
					new Tuple<Type, PageAction>(typeof(DealsHandler), PageAction.GetLeadDeals),
					new List<string> {PermissionKey.ViewLead}
				},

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

				//Templates
				{
					new Tuple<Type, PageAction>(typeof(TemplatesHandler), PageAction.Detail),
					new List<string> {PermissionKey.ViewTemplate}
				},
				{
					new Tuple<Type, PageAction>(typeof(TemplatesHandler), PageAction.AddTemplate),
					new List<string> {PermissionKey.AddTemplates}
				},
				{
					new Tuple<Type, PageAction>(typeof(TemplatesHandler), PageAction.UpdateTemplate),
					new List<string> {PermissionKey.EditTemplates}
				},
				{
					new Tuple<Type, PageAction>(typeof(TemplatesHandler), PageAction.DeleteTemplate),
					new List<string> {PermissionKey.DeleteTemplate}
				},
			};


		protected static Dictionary<Tuple<Type, PageAction>, string> PageActionsConfigurationFeatureDictionary =
			new Dictionary<Tuple<Type, PageAction>, string>
				{ };
	}
}