using System;
using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Base;
using Gabriels.CRM.BusinessLayer.Entities.Enums;

namespace Gabriels.CRM.BusinessLayer.Entities.Files
{
	public class UploadedFile : IBusinessEntity
	{
		public int IdFile { get; set; }
		public int IdFileType { get; set; }
		public int IdParentFile { get; set; }
		public string IdAgent { get; set; }
		public string FileName { get; set; }
		public string Url { get; set; }
		public DateTime DateCreated { get; set; }
		public string Tag { get; set; }
		public IEnumerable<Permission> Permissions { get; set; }
		public FileType Type { get; set; }
		public bool AllowDelete { get; set; }
		public bool AllowEdit { get; set; }
		public bool AllowCut { get; set; }
		public bool AllowCopy { get; set; }
		public bool AllowPaste { get; set; }
		public bool AllowRename { get; set; }
		public string Uploader { get; set; }
		public bool HasSubfolders { get; set; }
	}
}
