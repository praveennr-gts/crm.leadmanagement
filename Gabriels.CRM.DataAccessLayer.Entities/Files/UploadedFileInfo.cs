using System;
using System.Collections.Generic;
using Gabriels.CRM.DataAccessLayer.Entities.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Files
{
	public class UploadedFileInfo : IEntity
	{
		public int IdFile { get; set; }
		public int IdFileType { get; set; }
		public string IdParentFile { get; set; }
		public string IdAgent { get; set; }
		public string FileName { get; set; }
		public string Url { get; set; }
		public DateTime DateCreated { get; set; }
		public string Tag { get; set; }
		public IEnumerable<PermissionInfo> Permissions { get; set; }
	}
}
