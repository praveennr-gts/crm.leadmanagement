namespace Gabriels.CRM.DataAccessLayer.Contacts.Metas
{
	class CompanyLeadFlagProvider : ICompanyLeadFlagProvider
	{
		private const string companyLeadFlag = "Company Lead";

		public string Value { get { return companyLeadFlag; } }
	}
}
