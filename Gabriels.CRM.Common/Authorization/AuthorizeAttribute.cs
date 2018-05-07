using System;

namespace Gabriels.CRM.Common.Authorization
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method , AllowMultiple = true)]
	public class AuthorizeAttribute : Attribute
	{
		private readonly string[] permissions;

		public string[] Permissions
		{
			get { return permissions; }
		}

		public AuthorizeAttribute() { }

		public AuthorizeAttribute(string[] permissions)
		{
			this.permissions = permissions;
		}
	}
}
