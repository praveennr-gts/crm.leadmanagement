using System.ComponentModel;

namespace Gabriels.CRM.BusinessLayer.Entities.Enums
{
	public enum ResetTokenStatus
	{
		[Description("The token is active.")] 
		Active = 1,

		[Description("The token is invalid/empty/null.")]
		Invalid = 0,

		[Description("Token was already used to update the password.")]
		Used = -1,

		[Description("The token has expired.")]
		Expired = -2,
	}
}
