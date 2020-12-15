using System;
using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Base;
using Gabriels.CRM.BusinessLayer.Entities.Enums;

namespace Gabriels.CRM.BusinessLayer.Entities.Files
{
	public class UploadedProtectedFile : IBusinessEntity
	{
        public int IdFile { get; set; }
        public string FileName { get; set; }
        public int IdDocumentType { get; set; }
        public long FileSize { get; set; }
        public string DateCreated { get; set; }
        public bool PasswordProtected { get; set; }
        public string Url { get; set; }
    }
}
