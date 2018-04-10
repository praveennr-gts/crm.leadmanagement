using System.Collections.Generic;

namespace Gabriels.CRM.Common.Authorization.Validators
{
	public interface IAuthorizationAttributeValidator
	{
		void Validate(IEnumerable<AuthorizeAttribute> attributes);
	}
}
