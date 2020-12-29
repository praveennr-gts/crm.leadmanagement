namespace Gabriels.CRM.DataAccessLayer.Entities.Listings
{
    public class ContactInquiryInfo
    {
        public string IdRecord { get; set; }
        public string Title { get; set; }
        public string DisplayTitle { get; set; }
        public int RecordType { get; set; }
        public string ReferrerUrl { get; set; }
        public string Message { get; set; }
		public string SeoURL { get; set; }
		public string PropertyLink { get; set; }
        public string Channel { get; set; }
        public string PropertyThumbnail { get; set; }
        public string DateCreated { get; set; }
        public int IdLogMPSEmail { get; set; }
        public int IdLeadRecordAssociation { get; set; }
        public int IdEntryType { get; set; }
    }
}
