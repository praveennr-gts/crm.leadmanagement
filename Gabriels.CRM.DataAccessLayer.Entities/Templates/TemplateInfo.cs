using System;
using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Templates
{
	public class TemplateInfo : IEntity
	{
		public int IdTemplate { get; set; }
		public string Name { get; set; }
		public string TemplatePath { get; set; }
		public string Content { get; set; }
		public string PreviewImageUrl { get; set; }
		public bool ShouldGeneratePreviewImage { get; set; }
		public bool ForPrint { get; set; }
		public bool ForEmail { get; set; }
		public bool IsPredefined { get; set; }
		public DateTime DateUpdated { get; set; }
		public string DocumentMetaData { get; set; }
	}
}
