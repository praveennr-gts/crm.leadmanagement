using System;
using System.Collections.Generic;
using Gabriels.CRM.Common.Authorization;
using LeadManagement.ajax;
using LeadManagement.Includes.ajax;

namespace Gabriels.CRM.LeadManagement
{
	public partial class BasePage
	{
		protected static Dictionary<Tuple<Type, PageAction>, List<string>> PageActionsPermissionsDictionary = new Dictionary<Tuple<Type, PageAction>, List<string>>
		{
			//Business Deals
			{ new Tuple<Type, PageAction>(typeof(DealManager), PageAction.AddDeal), new List<string> { PermissionKey.AddEditDeal } },
			{ new Tuple<Type, PageAction>(typeof(DealManager), PageAction.UpdateDeal), new List<string> { PermissionKey.AddEditDeal } },
			{ new Tuple<Type, PageAction>(typeof(DealManager), PageAction.DeleteDeal), new List<string> { PermissionKey.DeleteDeal } },
			{ new Tuple<Type, PageAction>(typeof(DealManager), PageAction.GetDealStatus), new List<string> { PermissionKey.ViewDeal } },
			{ new Tuple<Type, PageAction>(typeof(DealManager), PageAction.GetLeadDeals), new List<string> { PermissionKey.ViewLead } },

			//Business Documents
			{ new Tuple<Type, PageAction>(typeof(ListingDocuments), PageAction.AddListingDocument), new List<string> { PermissionKey.UploadDocuments } },
			{ new Tuple<Type, PageAction>(typeof(ListingDocuments), PageAction.DeleteListingDocument), new List<string> { PermissionKey.DeleteDocuments } },
	
			//Business Reports
			{ new Tuple<Type, PageAction>(typeof(Reports), PageAction.ViewAll), new List<string> { PermissionKey.ViewReports } },

			//Business Service Providers
			{ new Tuple<Type, PageAction>(typeof(ServiceProviders), PageAction.ViewAll), new List<string> { PermissionKey.ViewServiceProvider } },
			{ new Tuple<Type, PageAction>(typeof(ServiceProviders), PageAction.Detail), new List<string> { PermissionKey.ViewServiceProvider } },
			{ new Tuple<Type, PageAction>(typeof(ServiceProviders), PageAction.AddServiceProvider), new List<string> { PermissionKey.AddEditServiceProvider } },
			{ new Tuple<Type, PageAction>(typeof(ServiceProviders), PageAction.UpdateServiceProvider), new List<string> { PermissionKey.AddEditServiceProvider } },
			{ new Tuple<Type, PageAction>(typeof(ServiceProviders), PageAction.DeleteServiceProvider), new List<string> { PermissionKey.DeleteServiceProvider } },
			{ new Tuple<Type, PageAction>(typeof(ServiceProviders), PageAction.ReviewServiceProvider), new List<string> { PermissionKey.AddReview } },

			//Calendar
			{ new Tuple<Type, PageAction>(typeof(Calendar), PageAction.ViewAll), new List<string> { PermissionKey.ViewCalendar } },
			{ new Tuple<Type, PageAction>(typeof(Calendar), PageAction.ViewAllEvents), new List<string> { PermissionKey.ViewCalendar } },
			{ new Tuple<Type, PageAction>(typeof(Calendar), PageAction.ViewScheduled), new List<string> { PermissionKey.ViewCalendar } },
			{ new Tuple<Type, PageAction>(typeof(Calendar), PageAction.AddEvent), new List<string> { PermissionKey.AddEditEvent } },
			{ new Tuple<Type, PageAction>(typeof(Calendar), PageAction.AddRecurringEvent), new List<string> { PermissionKey.AddEditEvent } },
			{ new Tuple<Type, PageAction>(typeof(Calendar), PageAction.AddAssistantAvailability), new List<string> { PermissionKey.AddEditAvailability } },
			{ new Tuple<Type, PageAction>(typeof(Calendar), PageAction.UpdateAssistantAvailability), new List<string> { PermissionKey.AddEditAvailability } },
			
			//Campaigns
			{ new Tuple<Type, PageAction>(typeof(Campaigns), PageAction.ViewAll), new List<string> { PermissionKey.ViewListingAlert } },
			{ new Tuple<Type, PageAction>(typeof(Campaigns), PageAction.GetWorkflows), new List<string> { PermissionKey.ViewWorkflows } },
			{ new Tuple<Type, PageAction>(typeof(Campaigns), PageAction.CreateDripMarketingWorkflow), new List<string> { PermissionKey.AddEditWorkflow } },
			{ new Tuple<Type, PageAction>(typeof(Campaigns), PageAction.UpdateDripMarketingWorkflow), new List<string> { PermissionKey.AddEditWorkflow } },
			{ new Tuple<Type, PageAction>(typeof(Campaigns), PageAction.RemoveWorkflow), new List<string> { PermissionKey.DeleteWorkflow } },
			{ new Tuple<Type, PageAction>(typeof(Utility), PageAction.PreviewListingAlertResults), new List<string> { PermissionKey.ViewListingAlert } },

			//Contacts
			{ new Tuple<Type, PageAction>(typeof(Contacts), PageAction.Detail), new List<string> { PermissionKey.ViewContact } },
			{ new Tuple<Type, PageAction>(typeof(Contacts), PageAction.AddContact), new List<string> { PermissionKey.AddEditContact } },
			{ new Tuple<Type, PageAction>(typeof(Contacts), PageAction.UpdateContact), new List<string> { PermissionKey.AddEditContact } },
			{ new Tuple<Type, PageAction>(typeof(Contacts), PageAction.ConvertContactToLead), new List<string> { PermissionKey.ConvertToLead} },
			{ new Tuple<Type, PageAction>(typeof(Contacts), PageAction.AddContactGroup), new List<string> { PermissionKey.AddEditContactGroup } },
			{ new Tuple<Type, PageAction>(typeof(Contacts), PageAction.RemoveContactsTag), new List<string> { PermissionKey.RemoveTags } },
			{ new Tuple<Type, PageAction>(typeof(CurrentUserLeads), PageAction.GetCustomerInfo), new List<string> { PermissionKey.ViewCustomer } },
			{ new Tuple<Type, PageAction>(typeof(Contacts), PageAction.DeleteContact), new List<string> { PermissionKey.DeleteContact } },
			{ new Tuple<Type, PageAction>(typeof(Contacts), PageAction.DeleteContacts), new List<string> { PermissionKey.DeleteContact } },

			//Leads
			{ new Tuple<Type, PageAction>(typeof(CurrentUserLeads), PageAction.Detail), new List<string> { PermissionKey.ViewLead } },
			{ new Tuple<Type, PageAction>(typeof(CurrentUserLeads), PageAction.Update), new List<string> { PermissionKey.AddEditLead } },
			{ new Tuple<Type, PageAction>(typeof(CurrentUserLeads), PageAction.DeleteLead), new List<string> { PermissionKey.DeleteLead} },
			{ new Tuple<Type, PageAction>(typeof(CurrentUserLeads), PageAction.ReassignLead), new List<string> { PermissionKey.ReassignLead} },
			{ new Tuple<Type, PageAction>(typeof(CurrentUserLeads), PageAction.GetLeadRoutingList), new List<string> { PermissionKey.RouteLead} },
			{ new Tuple<Type, PageAction>(typeof(CurrentUserLeads), PageAction.StartLeadRouting), new List<string> { PermissionKey.RouteLead} },
			{ new Tuple<Type, PageAction>(typeof(CurrentUserLeads), PageAction.GetLeadRouting), new List<string> { PermissionKey.RouteLead} },
			{ new Tuple<Type, PageAction>(typeof(CurrentUserLeads), PageAction.UpdateLeadRouting), new List<string> { PermissionKey.RouteLead} },
			{ new Tuple<Type, PageAction>(typeof(CurrentUserLeads), PageAction.ViewAllPortfolioUsers), new List<string> { PermissionKey.ViewMyPortfolioUsers} },
			{ new Tuple<Type, PageAction>(typeof(CurrentUserLeads), PageAction.ViewAll), new List<string> { PermissionKey.ViewAllLeads} },

			//Listings
			{ new Tuple<Type, PageAction>(typeof(Listings), PageAction.ViewMyListings), new List<string> { PermissionKey.ViewMylisting} },
			{ new Tuple<Type, PageAction>(typeof(Listings), PageAction.GetListingByMLSId), new List<string> { PermissionKey.ViewMlsListing} },
			{ new Tuple<Type, PageAction>(typeof(Listings), PageAction.AddPocketListing), new List<string> { PermissionKey.AddEditPocketListing} },
			{ new Tuple<Type, PageAction>(typeof(Listings), PageAction.UpdatePocketListing), new List<string> { PermissionKey.AddEditPocketListing} },
			{ new Tuple<Type, PageAction>(typeof(Listings), PageAction.EnhanceListing), new List<string> { PermissionKey.AddListingEnhancement} },
			{ new Tuple<Type, PageAction>(typeof(Listings), PageAction.AddShowing), new List<string> { PermissionKey.ScheduleShowings} },
			{ new Tuple<Type, PageAction>(typeof(Utility), PageAction.CreatePropertyDomain), new List<string> { PermissionKey.PropertyDomain} },
			{ new Tuple<Type, PageAction>(typeof(Listings), PageAction.ViewCompanyListings), new List<string> { PermissionKey.ViewCompanyListing} },
			{ new Tuple<Type, PageAction>(typeof(Listings), PageAction.ViewSoldListings), new List<string> { PermissionKey.ViewSoldListings} },
			{ new Tuple<Type, PageAction>(typeof(ListingDocuments), PageAction.DeleteEmailListingTemplate), new List<string> { PermissionKey.DeleteEmailListingTemplate} },
			{ new Tuple<Type, PageAction>(typeof(Utility), PageAction.CreatePropertyWebsite), new List<string> { PermissionKey.PropertyWebsite} },
			{ new Tuple<Type, PageAction>(typeof(Listings), PageAction.GetPropertyWebsite), new List<string> { PermissionKey.ViewPropertyWebsite} },
			{ new Tuple<Type, PageAction>(typeof(Listings), PageAction.ViewAll), new List<string> { PermissionKey.ViewListings} },
			{ new Tuple<Type, PageAction>(typeof(CurrentUserLeads), PageAction.RequestFloorDuty), new List<string> { PermissionKey.FloorDuty} },
	
			//Projects
			{ new Tuple<Type, PageAction>(typeof(Projects), PageAction.ApproveAQTask), new List<string> { PermissionKey.AqApproval} },

			//Settings Users
			{ new Tuple<Type, PageAction>(typeof(User), PageAction.CreateTeam), new List<string> { PermissionKey.AddEditTeams} },
			{ new Tuple<Type, PageAction>(typeof(User), PageAction.UpdateTeam), new List<string> { PermissionKey.AddEditTeams} },
			{ new Tuple<Type, PageAction>(typeof(User), PageAction.DeleteTeam), new List<string> { PermissionKey.DeleteTeam} },
			{ new Tuple<Type, PageAction>(typeof(Widget), PageAction.ViewAll), new List<string> { PermissionKey.ViewWidgets} },
			{ new Tuple<Type, PageAction>(typeof(Widget), PageAction.UpdateWidget), new List<string> { PermissionKey.EditWidgets} },
			{ new Tuple<Type, PageAction>(typeof(Calendar), PageAction.ViewAllRsvpEvents), new List<string> { PermissionKey.ViewRsvpEvents} },
			{ new Tuple<Type, PageAction>(typeof(Calendar), PageAction.CreateRsvpEvent), new List<string> { PermissionKey.AddEditRsvpEvent } },
			{ new Tuple<Type, PageAction>(typeof(Calendar), PageAction.UpdateRsvpEvent), new List<string> { PermissionKey.AddEditRsvpEvent } },

			//Templates
			{ new Tuple<Type, PageAction>(typeof(PrintOrders), PageAction.ViewAll), new List<string> { PermissionKey.ViewPrintOrder } },
			{ new Tuple<Type, PageAction>(typeof(Templates), PageAction.Detail), new List<string> { PermissionKey.ViewTemplate } },
			{ new Tuple<Type, PageAction>(typeof(Templates), PageAction.AddTemplate), new List<string> { PermissionKey.AddEditTemplates } },
			{ new Tuple<Type, PageAction>(typeof(Templates), PageAction.UpdateTemplate), new List<string> { PermissionKey.AddEditTemplates } },
			{ new Tuple<Type, PageAction>(typeof(Templates), PageAction.DeleteTemplate), new List<string> { PermissionKey.DeleteTemplate } },
		};
	}
}