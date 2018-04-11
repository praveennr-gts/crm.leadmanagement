namespace Gabriels.CRM.Common.Authorization.Validators
{
	public interface IAuthorizationAttributeValidatorFactory
	{
		IAuthorizationAttributeValidator AuthenticationAttributeValidator { get; set; }
		IAuthorizationAttributeValidator AuthorizationAttributeValidator { get; set; }
	}
}
