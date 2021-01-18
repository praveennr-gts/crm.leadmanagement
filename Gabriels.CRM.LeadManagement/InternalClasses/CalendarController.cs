using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.LeadCore.Utilities;
using Gabriels.CRM.ModuleContainer;
using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Gabriels.CRM.LeadManagement
{
	public static class CalendarController
	{
		#region Authorization

		public static IAuthorizationManager AuthorizationManager => Container.Resolve<IAuthorizationManager>();

		#endregion		
	}
}