using System.Collections.Generic;
using System.Security.Claims;
using System.Web;
using Gabriels.CRM.LeadCore;
using Gabriels.CRM.LeadManagement;

namespace LeadManagement.Utilities
{
	public class ApplicationUser
	{
		public static LoginUserBase Current
		{
			get
			{
				// ReSharper disable once ConvertPropertyToExpressionBody
				return FromContext(HttpContext.Current);
			}
		}

		public static LoginUserBase FromContext(HttpContext context)
		{
			// ReSharper disable MergeSequentialChecks
			return context == null || context.User == null || context.User.Identity == null
				? null
				: context.User.Identity.IsAuthenticated && context.User.Identity is ClaimsIdentity
					? AuthenticationManager.GetLoginUser(((ClaimsIdentity)context.User.Identity).FindFirst(ClaimTypes.Sid).Value)
					: null;
			// ReSharper enable MergeSequentialChecks
		}

		public int IdAppUser { get; protected set; }
		public string Token { get; protected set; }

		public int IdAccount { get; protected set; }
		public int IdAccountGroup { get; protected set; }
		public RecordType RecordType { get; protected set; }

		public List<string> RestrictedViews { get; protected set; }
		public Configuration Configuration { get; protected set; } = new Configuration();

		public string AppUserName { get; protected set; }
		public string FirstName { get; protected set; }
		public string LastName { get; protected set; }
		public string Email { get; set; }

		public string ContactEmail { get; set; }
		public string ContactMobile { get; set; }
		public string ContactWebsite { get; set; }
		
		public string RealtorProfileUrl { get; set; }
		public string LeadRoutingEnabled { get; set; }
		public string HeaderLogo { get; set; }

		public bool GoogleSyncEnabled { get; set; }

		public string IdNotificationPreference { get; set; }

		public string FacebookUrl { get; set; }
		public string TwitterUrl { get; set; }
		public string LinkedInUrl { get; set; }
		public string InstagramUrl { get; set; }
	}
}