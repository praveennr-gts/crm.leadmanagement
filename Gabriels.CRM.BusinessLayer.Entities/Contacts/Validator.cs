namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class Validator
	{
		public bool IsRequired { get; set; }

		public string RegExp { get; set; }

		public string RegExpJS { get; set; }

		public string RegExpMessage { get; set; }
	}
}
