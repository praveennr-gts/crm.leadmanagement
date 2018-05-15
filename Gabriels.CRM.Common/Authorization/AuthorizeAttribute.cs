using System;

namespace Gabriels.CRM.Common.Authorization
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method , AllowMultiple = true)]
	public class AuthorizeAttribute : Attribute
	{
		private readonly string[] _permissions;

		public string[] Permissions
		{
			get { return _permissions; }
		}

		public AuthorizeAttribute() { }

		public AuthorizeAttribute(string[] permissions)
		{
			_permissions = permissions;
		}
	}
}
