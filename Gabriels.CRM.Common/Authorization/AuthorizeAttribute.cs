using System;

namespace Gabriels.CRM.Common.Authorization
{
	[AttributeUsage(AttributeTargets.Class)]
	public class AuthorizeAttribute : Attribute
	{
		private readonly string[] permissions;

		public string[] Permissions
		{
			get { return permissions; }
		}

		public AuthorizeAttribute(string[] permissions)
		{
			this.permissions = permissions;
		}
	}
}
