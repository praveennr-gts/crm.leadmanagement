using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.EnterListings
{
    public class Language : IBusinessEntity
    {
        public int IdLanguage { get; set; }
        public string LanguageName { get; set; }
        public string LanguageLocalName { get; set; }
    }
}
