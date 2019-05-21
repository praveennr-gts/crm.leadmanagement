namespace Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Base.Sales.Elements
{
    public class SalesAgentContact
    {
        public string Email { get; set; }

        public string Fax { get; set; }

        public string Url { get; set; }

        public Phone[] Phones { get; set; }
    }
}