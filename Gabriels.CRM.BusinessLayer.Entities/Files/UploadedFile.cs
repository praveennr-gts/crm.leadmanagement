using System.Collections.Generic;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Files
{
	public class UploadedFile : IBusinessEntity
	{
		public int IdFile { get; set; }
		public int IdFileType { get; set; }
		public string IdParentFile { get; set; }
		public string IdAgent { get; set; }
		public string FileName { get; set; }
		public string Url { get; set; }
		public string DateCreated { get; set; }
		public string Tag { get; set; }
		public IEnumerable<Permission> Permissions { get; set; }
		public string Type { get; set; }
		public bool AllowDelete { get; set; }
	}
}
