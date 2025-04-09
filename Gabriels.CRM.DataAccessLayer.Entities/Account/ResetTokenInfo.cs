namespace Gabriels.CRM.DataAccessLayer.Entities.Account
{
	/// <summary>
	/// This is a class used for resetting password page.
	///  Email will be the UserEmail, IdTokenStatus will always be NULL for Active Token
	/// </summary>
	public class ResetTokenInfo
	{
		/// <summary>
		/// Email will be the UserEmail value, if token is active
		/// or NULL, otherwise
		/// </summary>
		public string Email { get; set; }

		/// <summary>
		/// IdTokeStatus will be used for detailed information about the token
		/// 1 - the token is active
		/// 0 - the token is invalid/empty/null
		/// -1 - the token was used to update the password
		/// -2 - the token has expired
		/// </summary>
		public int IdTokenStatus { get; set; }
	}
}
