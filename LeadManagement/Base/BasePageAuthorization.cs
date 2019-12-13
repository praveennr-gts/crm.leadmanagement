using Gabriels.CRM.BusinessLayer.Entities.Configuration;
using Gabriels.CRM.Common.Authorization;
using LeadManagement.ajax;
using LeadManagement.Includes.ajax;
using System;
using System.Collections.Generic;

namespace Gabriels.CRM.LeadManagement
{
	public partial class BasePage
	{
		protected static Dictionary<Tuple<Type, PageAction>, List<string>> PageActionsPermissionsDictionary = new Dictionary<Tuple<Type, PageAction>, List<string>>
		{
			//Business Reports
			{ new Tuple<Type, PageAction>(typeof(Reports), PageAction.ViewAll), new List<string> { PermissionKey.ViewReports } },

			//Business Service Providers
			{ new Tuple<Type, PageAction>(typeof(ServiceProviders), PageAction.ViewAll), new List<string> { PermissionKey.ViewServiceProvider } },
			{ new Tuple<Type, PageAction>(typeof(ServiceProviders), PageAction.Detail), new List<string> { PermissionKey.ViewServiceProvider } },
			{ new Tuple<Type, PageAction>(typeof(ServiceProviders), PageAction.AddServiceProvider), new List<string> { PermissionKey.AddEditServiceProvider } },
			{ new Tuple<Type, PageAction>(typeof(ServiceProviders), PageAction.UpdateServiceProvider), new List<string> { PermissionKey.AddEditServiceProvider } },
			{ new Tuple<Type, PageAction>(typeof(ServiceProviders), PageAction.DeleteServiceProvider), new List<string> { PermissionKey.DeleteServiceProvider } },
			{ new Tuple<Type, PageAction>(typeof(ServiceProviders), PageAction.ReviewServiceProvider), new List<string> { PermissionKey.AddReview } },

			//Campaigns
			{ new Tuple<Type, PageAction>(typeof(Campaigns), PageAction.ViewAll), new List<string> { PermissionKey.ViewListingAlert } },
			{ new Tuple<Type, PageAction>(typeof(Campaigns), PageAction.CreateDripMarketingWorkflow), new List<string> { PermissionKey.AddEditWorkflow } },
			{ new Tuple<Type, PageAction>(typeof(Campaigns), PageAction.UpdateDripMarketingWorkflow), new List<string> { PermissionKey.AddEditWorkflow } },
			{ new Tuple<Type, PageAction>(typeof(Campaigns), PageAction.RemoveWorkflow), new List<string> { PermissionKey.DeleteWorkflow } },
			{ new Tuple<Type, PageAction>(typeof(Utility), PageAction.PreviewListingAlertResults), new List<string> { PermissionKey.ViewListingAlert } },

			//Contacts
			{ new Tuple<Type, PageAction>(typeof(Contacts), PageAction.Detail), new List<string> { PermissionKey.ViewContact } },
			{ new Tuple<Type, PageAction>(typeof(Contacts), PageAction.AddContact), new List<string> { PermissionKey.AddEditContact } },
			{ new Tuple<Type, PageAction>(typeof(Contacts), PageAction.UpdateContact), new List<string> { PermissionKey.AddEditContact } },
			{ new Tuple<Type, PageAction>(typeof(Contacts), PageAction.ConvertContactToLead), new List<string> { PermissionKey.ConvertToLead} },
			{ new Tuple<Type, PageAction>(typeof(Contacts), PageAction.RemoveTags), new List<string> { PermissionKey.RemoveTags } },
			{ new Tuple<Type, PageAction>(typeof(CurrentUserLeads), PageAction.GetCustomerInfo), new List<string> { PermissionKey.ViewCustomer } },
			{ new Tuple<Type, PageAction>(typeof(Contacts), PageAction.DeleteContact), new List<string> { PermissionKey.DeleteContact } },
			{ new Tuple<Type, PageAction>(typeof(Contacts), PageAction.DeleteContacts), new List<string> { PermissionKey.DeleteContact } },

			//Leads
			{ new Tuple<Type, PageAction>(typeof(CurrentUserLeads), PageAction.Detail), new List<string> { PermissionKey.ViewLead } },
			{ new Tuple<Type, PageAction>(typeof(CurrentUserLeads), PageAction.Update), new List<string> { PermissionKey.AddEditLead } },
			{ new Tuple<Type, PageAction>(typeof(CurrentUserLeads), PageAction.DeleteLead), new List<string> { PermissionKey.DeleteLead} },
			{ new Tuple<Type, PageAction>(typeof(CurrentUserLeads), PageAction.GetLeadRoutingList), new List<string> { PermissionKey.RouteLead} },
			{ new Tuple<Type, PageAction>(typeof(CurrentUserLeads), PageAction.StartLeadRouting), new List<string> { PermissionKey.RouteLead} },
			{ new Tuple<Type, PageAction>(typeof(CurrentUserLeads), PageAction.GetLeadRouting), new List<string> { PermissionKey.RouteLead} },
			{ new Tuple<Type, PageAction>(typeof(CurrentUserLeads), PageAction.UpdateLeadRouting), new List<string> { PermissionKey.RouteLead} },
			{ new Tuple<Type, PageAction>(typeof(CurrentUserLeads), PageAction.ViewAllPortfolioUsers), new List<string> { PermissionKey.ViewMyPortfolioUsers} },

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
			{ new Tuple<Type, PageAction>(typeof(Listings), PageAction.GetPropertyWebsite), new List<string> { PermissionKey.ViewPropertyWebsite} },
			{ new Tuple<Type, PageAction>(typeof(CurrentUserLeads), PageAction.RequestFloorDuty), new List<string> { PermissionKey.FloorDuty} },

			//Projects
			{ new Tuple<Type, PageAction>(typeof(CalendarHandler), PageAction.AddAssistantAvailability), new List<string> {PermissionKey.AddEditAvailability} },
			{ new Tuple<Type, PageAction>(typeof(CalendarHandler), PageAction.UpdateAssistantAvailability), new List<string> {PermissionKey.AddEditAvailability} },

			//Settings Users
			{ new Tuple<Type, PageAction>(typeof(User), PageAction.CreateTeam), new List<string> { PermissionKey.AddEditTeams} },
			{ new Tuple<Type, PageAction>(typeof(User), PageAction.UpdateTeam), new List<string> { PermissionKey.AddEditTeams} },
			{ new Tuple<Type, PageAction>(typeof(User), PageAction.DeleteTeam), new List<string> { PermissionKey.DeleteTeam} },
			{ new Tuple<Type, PageAction>(typeof(User), PageAction.GetTeams), new List<string> { PermissionKey.ViewTeams} },
			{ new Tuple<Type, PageAction>(typeof(User), PageAction.GetTeamAgentsByTeamId), new List<string> { PermissionKey.ViewTeamUsers } },
			{ new Tuple<Type, PageAction>(typeof(Widget), PageAction.ViewAll), new List<string> { PermissionKey.ViewWidgets} },
			{ new Tuple<Type, PageAction>(typeof(Widget), PageAction.UpdateWidget), new List<string> { PermissionKey.EditWidgets} },

			//Templates
			{ new Tuple<Type, PageAction>(typeof(PrintOrders), PageAction.ViewAll), new List<string> { PermissionKey.ViewPrintOrder } },
		};

		protected static Dictionary<Tuple<Type, PageAction>, string> PageActionsConfigurationFeatureDictionary = new Dictionary<Tuple<Type, PageAction>, string>
		{
			{ new Tuple<Type, PageAction>(typeof(Utility), PageAction.GenerateTemplate), ConfigurationFeature.EnableListingTemplateGeneration }
		};
	}
}