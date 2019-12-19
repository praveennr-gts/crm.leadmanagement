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
			
			{ new Tuple<Type, PageAction>(typeof(Utility), PageAction.PreviewListingAlertResults), new List<string> { PermissionKey.ViewListingAlert } },
			{ new Tuple<Type, PageAction>(typeof(Utility), PageAction.CreatePropertyDomain), new List<string> { PermissionKey.PropertyDomain} },
			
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