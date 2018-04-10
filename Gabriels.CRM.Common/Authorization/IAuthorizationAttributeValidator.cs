using System.Collections.Generic;

namespace Gabriels.CRM.Common.Authorization
{
	public interface IAuthorizationAttributeValidator
	{
		void Validate(IEnumerable<AuthorizeAttribute> attributes);
	}
}
