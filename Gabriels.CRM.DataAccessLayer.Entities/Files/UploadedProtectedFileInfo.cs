using Gabriels.CRM.DataAccessLayer.Entities.Base;
using Slapper;
using System;

namespace Gabriels.CRM.DataAccessLayer.Entities.Files
{
	public class UploadedProtectedFileInfo : IEntity
	{
		[AutoMapper.Id]
        public int IdFile { get; set; }
        public string FileName { get; set; }
        public int? IdDocumentType { get; set; }
        public long FileSize { get; set; }
        public DateTime? DateCreated { get; set; }
        public string PasswordProtected { get; set; }
        public string Url { get; set; }
    }
}
