using System;
using System.Collections.Generic;
using Gabriels.CRM.DataAccessLayer.Entities.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Base;
using Slapper;

namespace Gabriels.CRM.DataAccessLayer.Entities.Files
{
	public class UploadedFileInfo : IEntity
	{
		[AutoMapper.Id]
		public int IdFile { get; set; }
		public int IdFileType { get; set; }
		public int IdParentFile { get; set; }
		public string IdAgent { get; set; }
		public string FileName { get; set; }
		public string Url { get; set; }
		public DateTime DateCreated { get; set; }
		public string Tag { get; set; }
		public IEnumerable<PermissionInfo> Permissions { get; set; }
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
