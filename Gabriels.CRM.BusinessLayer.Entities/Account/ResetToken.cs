using Gabriels.CRM.BusinessLayer.Entities.Enums;

namespace Gabriels.CRM.BusinessLayer.Entities.Account
{

	/// <summary>
	/// This is a class used for resetting password page.
	///  Email will be the UserEmail, IdTokenStatus will always be NULL for Active Token
	/// </summary>
	public class ResetToken
	{
		private string _email;

		/// <summary>
		/// Email will be the UserEmail value, if token is active
		/// or NULL, otherwise
		/// </summary>
		public string Email
		{
			get => !string.IsNullOrWhiteSpace(_email) ? _email : string.Empty;

			set => _email = !string.IsNullOrWhiteSpace(value) ? value : string.Empty;
		}

		/// <summary>
		/// IdTokeStatus will be used for detailed information about the token
		/// 1 - the token is active
		/// 0 - the token is invalid/empty/null
		/// -1 - the token was used to update the password
		/// -2 - the token has expired
		/// </summary>
		public int IdTokenStatus { get; set; }

		public ResetTokenStatus TokenStatus
		{
			get
			{
				if (IdTokenStatus < -2 || IdTokenStatus > 1)
				{
					IdTokenStatus = 0;
				}

				return (ResetTokenStatus)IdTokenStatus;
			}

			set => IdTokenStatus = (int)value;
		}
	}
}
