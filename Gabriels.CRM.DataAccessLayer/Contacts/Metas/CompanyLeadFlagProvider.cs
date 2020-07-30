namespace Gabriels.CRM.DataAccessLayer.Contacts.Metas
{
	public class CompanyLeadFlagProvider : ICompanyLeadFlagProvider
	{
		private const string CompanyLeadFlag = "Company Lead";

		public string Value => CompanyLeadFlag;
	}
}
