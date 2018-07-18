namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
    public class UploadedProtectedFile
    {
        public int IdFile { get; set; }
        public string FileName { get; set; }
        public int IdDocumentType { get; set; }
        public long FileSize { get; set;  }
        public string DateCreated { get; set; }
        public bool PasswordProtected { get; set; }
        public string Url { get; set; }
    }
}