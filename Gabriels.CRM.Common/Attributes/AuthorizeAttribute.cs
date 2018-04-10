using System;
using System.Collections.Generic;

namespace Gabriels.CRM.Common.Attributes
{
	[AttributeUsageAttribute(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
	public class AuthorizeAttribute : Attribute
	{
		public IEnumerable<string> Permissions { get; set; }

		public AuthorizeAttribute(IEnumerable<string> permissions)
		{
			Permissions = permissions;
		}
	}
}
