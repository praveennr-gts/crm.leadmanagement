using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.LeadManagement.ajax;
using System;
using System.Collections.Generic;

namespace LeadManagement.ajax
{
	public abstract partial class AjaxHandler
	{
		protected static Dictionary<Tuple<Type, string>, List<string>> PageActionsPermissionsDictionary =
			new Dictionary<Tuple<Type, string>, List<string>>
			{
				//Business Deals
				{
					new Tuple<Type, string>(typeof(DealsHandler), DealsHandler.AddDeal),
					new List<string> {PermissionKey.AddEditDeal}
				},
				{
					new Tuple<Type, string>(typeof(DealsHandler), DealsHandler.UpdateDeal),
					new List<string> {PermissionKey.AddEditDeal}
				},
				{
					new Tuple<Type, string>(typeof(DealsHandler), DealsHandler.DeleteDeal),
					new List<string> {PermissionKey.DeleteDeal}
				},
				{
					new Tuple<Type, string>(typeof(DealsHandler), DealsHandler.GetDealTypesStatuses),
					new List<string> {PermissionKey.ViewDeal}
				},
				{
					new Tuple<Type, string>(typeof(DealsHandler), DealsHandler.GetDealSides),
					new List<string> {PermissionKey.ViewDeal}
				},
				{
					new Tuple<Type, string>(typeof(DealsHandler), DealsHandler.GetLeadDeals),
					new List<string> {PermissionKey.ViewLead}
				},

				//Business Documents
				{
					new Tuple<Type, string>(typeof(ListingDocumentsHandler),
						ListingDocumentsHandler.DeleteListingDocument),
					new List<string> {PermissionKey.DeletePrintListingTemplate}
				},
				{
					new Tuple<Type, string>(typeof(ListingDocumentsHandler),
						ListingDocumentsHandler.DeleteEmailListingTemplate),
					new List<string> {PermissionKey.DeleteEmailListingTemplate}
				},

				//Business Reports
				{
					new Tuple<Type, string>(typeof(ReportsHandler), ReportsHandler.ViewAll),
					new List<string> {PermissionKey.ViewReports}
				},

				//Business Service Providers
				{
					new Tuple<Type, string>(typeof(ServiceProvidersHandler), ServiceProvidersHandler.ViewAll),
					new List<string> {PermissionKey.ViewServiceProvider}
				},
				{
					new Tuple<Type, string>(typeof(ServiceProvidersHandler), ServiceProvidersHandler.Detail),
					new List<string> {PermissionKey.ViewServiceProvider}
				},
				{
					new Tuple<Type, string>(typeof(ServiceProvidersHandler),
						ServiceProvidersHandler.AddServiceProvider),
					new List<string> {PermissionKey.AddEditServiceProvider}
				},
				{
					new Tuple<Type, string>(typeof(ServiceProvidersHandler),
						ServiceProvidersHandler.UpdateServiceProvider),
					new List<string> {PermissionKey.AddEditServiceProvider}
				},
				{
					new Tuple<Type, string>(typeof(ServiceProvidersHandler),
						ServiceProvidersHandler.DeleteServiceProvider),
					new List<string> {PermissionKey.DeleteServiceProvider}
				},
				{
					new Tuple<Type, string>(typeof(ServiceProvidersHandler),
						ServiceProvidersHandler.ReviewServiceProvider),
					new List<string> {PermissionKey.AddReview}
				},


				//Calendar
				{
					new Tuple<Type, string>(typeof(CalendarHandler), CalendarHandler.ViewAll),
					new List<string> {PermissionKey.ViewCalendar}
				},
				{
					new Tuple<Type, string>(typeof(CalendarHandler), CalendarHandler.ViewAllEvents),
					new List<string> {PermissionKey.ViewCalendar}
				},
				{
					new Tuple<Type, string>(typeof(CalendarHandler), CalendarHandler.ViewScheduled),
					new List<string> {PermissionKey.ViewCalendar}
				},
				{
					new Tuple<Type, string>(typeof(CalendarHandler), CalendarHandler.AddEvent),
					new List<string> {PermissionKey.AddEditEvent}
				},
				{
					new Tuple<Type, string>(typeof(CalendarHandler), CalendarHandler.AddRecurringEvent),
					new List<string> {PermissionKey.AddEditEvent}
				},

				//Campaigns
				{
					new Tuple<Type, string>(typeof(CampaignHandler), CampaignHandler.ViewAll),
					new List<string> {PermissionKey.ViewListingAlert}
				},
				{
					new Tuple<Type, string>(typeof(CampaignHandler), CampaignHandler.CreateDripMarketingWorkflow),
					new List<string> {PermissionKey.AddWorkflow}
				},
				{
					new Tuple<Type, string>(typeof(CampaignHandler), CampaignHandler.UpdateDripMarketingWorkflow),
					new List<string> {PermissionKey.EditWorkflow}
				},
				{
					new Tuple<Type, string>(typeof(CampaignHandler), CampaignHandler.RemoveWorkflow),
					new List<string> {PermissionKey.DeleteWorkflow}
				},

				//Contacts
				{
					new Tuple<Type, string>(typeof(ContactsHandler), ContactsHandler.Detail),
					new List<string> {PermissionKey.ViewContact}
				},
				{
					new Tuple<Type, string>(typeof(ContactsHandler), ContactsHandler.AddContact),
					new List<string> {PermissionKey.AddEditContact}
				},
				{
					new Tuple<Type, string>(typeof(ContactsHandler), ContactsHandler.UpdateContact),
					new List<string> {PermissionKey.AddEditContact}
				},
				{
					new Tuple<Type, string>(typeof(ContactsHandler), ContactsHandler.ConvertContactToLead),
					new List<string> {PermissionKey.ConvertToLead}
				},
				{
					new Tuple<Type, string>(typeof(ContactsHandler), ContactsHandler.RemoveTags),
					new List<string> {PermissionKey.RemoveTags}
				},
				{
					new Tuple<Type, string>(typeof(ContactsHandler), ContactsHandler.DeleteContact),
					new List<string> {PermissionKey.DeleteContact}
				},
				{
					new Tuple<Type, string>(typeof(ContactsHandler), ContactsHandler.DeleteContacts),
					new List<string> {PermissionKey.DeleteContact}
				},

				//Listings
				{
					new Tuple<Type, string>(typeof(ListingsHandler), ListingsHandler.ViewMyListings),
					new List<string> {PermissionKey.ViewMylisting}
				},
				{
					new Tuple<Type, string>(typeof(ListingsHandler), ListingsHandler.GetListingByMlsId),
					new List<string> {PermissionKey.ViewMlsListing}
				},
				{
					new Tuple<Type, string>(typeof(ListingsHandler), ListingsHandler.AddPocketListing),
					new List<string> {PermissionKey.AddEditPocketListing}
				},
				{
					new Tuple<Type, string>(typeof(ListingsHandler), ListingsHandler.UpdatePocketListing),
					new List<string> {PermissionKey.AddEditPocketListing}
				},
				{
					new Tuple<Type, string>(typeof(ListingsHandler), ListingsHandler.EnhanceListing),
					new List<string> {PermissionKey.AddListingEnhancement}
				},
				{
					new Tuple<Type, string>(typeof(ListingsHandler), ListingsHandler.AddShowing),
					new List<string> {PermissionKey.ScheduleShowings}
				},
				{
					new Tuple<Type, string>(typeof(ListingsHandler), ListingsHandler.ViewCompanyListings),
					new List<string> {PermissionKey.ViewCompanyListing}
				},
				{
					new Tuple<Type, string>(typeof(ListingsHandler), ListingsHandler.ViewSoldListings),
					new List<string> {PermissionKey.ViewSoldListings}
				},
				{
					new Tuple<Type, string>(typeof(ListingsHandler), ListingsHandler.GetPropertyWebsite),
					new List<string> {PermissionKey.ViewPropertyWebsite}
				},

				//Leads
				{
					new Tuple<Type, string>(typeof(LeadsHandler), LeadsHandler.GetCustomerInfo),
					new List<string> {PermissionKey.ViewCustomer}
				},
				{
					new Tuple<Type, string>(typeof(LeadsHandler), LeadsHandler.Detail),
					new List<string> {PermissionKey.ViewLead}
				},
				{
					new Tuple<Type, string>(typeof(LeadsHandler), LeadsHandler.RequestLeadUpdate),
					new List<string> {PermissionKey.AddEditLead}
				},
				{
					new Tuple<Type, string>(typeof(LeadsHandler), LeadsHandler.DeleteLead),
					new List<string> {PermissionKey.DeleteLead}
				},
				{
					new Tuple<Type, string>(typeof(LeadsHandler), LeadsHandler.GetLeadRoutingList),
					new List<string> {PermissionKey.RouteLead}
				},
				{
					new Tuple<Type, string>(typeof(LeadsHandler), LeadsHandler.StartLeadRouting),
					new List<string> {PermissionKey.RouteLead}
				},
				{
					new Tuple<Type, string>(typeof(LeadsHandler), LeadsHandler.GetLeadRouting),
					new List<string> {PermissionKey.RouteLead}
				},
				{
					new Tuple<Type, string>(typeof(LeadsHandler), LeadsHandler.UpdateLeadRouting),
					new List<string> {PermissionKey.RouteLead}
				},
				{
					new Tuple<Type, string>(typeof(LeadsHandler), LeadsHandler.RequestFloorDuty),
					new List<string> {PermissionKey.FloorDuty}
				},

				//Settings Users
				{
					new Tuple<Type, string>(typeof(CalendarHandler), CalendarHandler.ViewAllRsvpEvents),
					new List<string> {PermissionKey.ViewRsvpEvents}
				},
				{
					new Tuple<Type, string>(typeof(CalendarHandler), CalendarHandler.CreateRsvpEvent),
					new List<string> {PermissionKey.AddEditRsvpEvent}
				},
				{
					new Tuple<Type, string>(typeof(CalendarHandler), CalendarHandler.UpdateRsvpEvent),
					new List<string> {PermissionKey.AddEditRsvpEvent}
				},

				//Templates
				{
					new Tuple<Type, string>(typeof(TemplatesHandler), TemplatesHandler.Detail),
					new List<string> {PermissionKey.ViewTemplate}
				},
				{
					new Tuple<Type, string>(typeof(TemplatesHandler), TemplatesHandler.AddTemplate),
					new List<string> {PermissionKey.AddTemplates}
				},
				{
					new Tuple<Type, string>(typeof(TemplatesHandler), TemplatesHandler.UpdateTemplate),
					new List<string> {PermissionKey.EditTemplates}
				},
				{
					new Tuple<Type, string>(typeof(TemplatesHandler), TemplatesHandler.DeleteTemplate),
					new List<string> {PermissionKey.DeleteTemplate}
				},

				//Settings Users
				{
					new Tuple<Type, string>(typeof(UserHandler), UserHandler.CreateTeam),
					new List<string> {PermissionKey.AddEditTeams}
				},
				{
					new Tuple<Type, string>(typeof(UserHandler), UserHandler.UpdateTeam),
					new List<string> {PermissionKey.AddEditTeams}
				},
				{
					new Tuple<Type, string>(typeof(UserHandler), UserHandler.DeleteTeam),
					new List<string> {PermissionKey.DeleteTeam}
				},
				{
					new Tuple<Type, string>(typeof(UserHandler), UserHandler.GetTeams),
					new List<string> {PermissionKey.ViewTeams}
				},
				{
					new Tuple<Type, string>(typeof(UserHandler), UserHandler.GetTeamAgentsByTeamId),
					new List<string> {PermissionKey.ViewTeamUsers}
				},

				//Templates
				{
					new Tuple<Type, string>(typeof(PrintOrdersHandler), PrintOrdersHandler.ViewAll),
					new List<string> {PermissionKey.ViewPrintOrder}
				},

				//Utility
				{
					new Tuple<Type, string>(typeof(UtilityHandler), UtilityHandler.PreviewListingAlertResults),
					new List<string> {PermissionKey.ViewListingAlert}
				},

				//Widget
				{
					new Tuple<Type, string>(typeof(WidgetHandler), WidgetHandler.ViewAll),
					new List<string> {PermissionKey.ViewWidgets}
				},
				{
					new Tuple<Type, string>(typeof(WidgetHandler), WidgetHandler.UpdateWidget),
					new List<string> {PermissionKey.EditWidgets}
				},
			};

		protected static Dictionary<Tuple<Type, string>, string> PageActionsConfigurationFeatureDictionary =
			new Dictionary<Tuple<Type, string>, string>
			{
				{
					new Tuple<Type, string>(typeof(UtilityHandler), UtilityHandler.GenerateTemplate),
					ConfigurationFeature.EnableListingTemplateGeneration
				}
			};
	}
}