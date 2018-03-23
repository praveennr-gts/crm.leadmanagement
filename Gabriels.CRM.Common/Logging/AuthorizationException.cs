namespace Gabriels.CRM.Common.Logging
{
	public class AuthorizationException : CRMException
	{
		public AuthorizationException() : base("Not authorized!")
		{
			
		}
	}
}
