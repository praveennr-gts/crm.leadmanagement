using Gabriels.CRM.Common.Authorization;
using LeadManagement.ajax;
using LeadManagement.Includes.ajax;
using System;
using System.Collections.Generic;

namespace Gabriels.CRM.LeadManagement
{
	public partial class BasePage
	{
		protected static Dictionary<Tuple<Type, PageAction>, List<string>> PageActionsPermissionsDictionary =
			new Dictionary<Tuple<Type, PageAction>, List<string>>
			{
				//Projects
				{
					new Tuple<Type, PageAction>(typeof(CalendarHandler), PageAction.AddAssistantAvailability),
					new List<string> {PermissionKey.AddEditAvailability}
				},
				{
					new Tuple<Type, PageAction>(typeof(CalendarHandler), PageAction.UpdateAssistantAvailability),
					new List<string> {PermissionKey.AddEditAvailability}
				},

				{
					new Tuple<Type, PageAction>(typeof(Widget), PageAction.ViewAll),
					new List<string> {PermissionKey.ViewWidgets}
				},
				{
					new Tuple<Type, PageAction>(typeof(Widget), PageAction.UpdateWidget),
					new List<string> {PermissionKey.EditWidgets}
				},

				//Templates
				{
					new Tuple<Type, PageAction>(typeof(PrintOrders), PageAction.ViewAll),
					new List<string> {PermissionKey.ViewPrintOrder}
				},
			};

		protected static Dictionary<Tuple<Type, PageAction>, string> PageActionsConfigurationFeatureDictionary =
			new Dictionary<Tuple<Type, PageAction>, string>();
	}
}