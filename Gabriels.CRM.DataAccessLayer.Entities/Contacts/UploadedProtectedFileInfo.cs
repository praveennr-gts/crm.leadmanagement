using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Contacts
{
    public class UploadedProtectedFileInfo
    {
        public int IdFile { get; set; }
        public string FileName { get; set; }
        public int IdDocumentType { get; set; }
        public long FileSize { get; set;  }
        public DateTime DateCreated { get; set; }
        public string PasswordProtected { get; set; }
        public string Url { get; set; }
    }
}