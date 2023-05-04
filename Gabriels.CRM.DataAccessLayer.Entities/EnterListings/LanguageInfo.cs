using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.EnterListings
{
    public class LanguageInfo : IEntity
    {
        public int IdLanguage { get; set; }
        public string LanguageName { get; set; }
        public string LanguageLocalName { get; set; }
    }
}
