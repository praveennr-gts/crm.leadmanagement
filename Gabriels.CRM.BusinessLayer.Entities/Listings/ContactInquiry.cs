using Gabriels.CRM.BusinessLayer.Entities.Enums;

namespace Gabriels.CRM.BusinessLayer.Entities.Listings
{
    public class ContactInquiry
    {
        public string IdRecord { get; set; }
        public string Title { get; set; }
        public string DisplayTitle { get; set; }
        public RecordType RecordType { get; set; }
        public string ReferrerUrl { get; set; }
        public string Message { get; set; }
        public string SEOUrl { get; set; }
        public string Channel { get; set; }
        public string PropertyThumbnail { get; set; }
        public string DateCreated { get; set; }
        public int IdLogMPSEmail { get; set; }
        public int IdLeadRecordAssociation { get; set; }
        public int IdEntryType { get; set; }
    }
}
