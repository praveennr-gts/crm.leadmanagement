using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Elements.Common;

namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales.Elements
{
    public class SalesAgent
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string Subdomain { get; set; }

        public MultiLanguageField Title { get; set; }

        public string Qualifications { get; set; }

        public bool Featured { get; set; }

        public string Photo { get; set; }

        public AgentAddress Address { get; set; }

        public SocialMedia SocialMedia { get; set; }

        public SalesAgentContact Contact { get; set; }
    }
}