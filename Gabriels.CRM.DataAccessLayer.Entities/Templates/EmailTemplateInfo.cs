using System;
using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Templates
{
	public class EmailTemplateInfo : IEntity
	{
		public int IdEmailTemplate { get; set; }
		public string Name { get; set; }
		public string DefaultCC { get; set; }
		public string DefaultBCC { get; set; }
		public string DefaultFromName { get; set; }
		public string Subject { get; set; }
		public string Body { get; set; }
		public string DefaultFrom { get; set; }
		public DateTime? DateModified { get; set; }
		public bool IsShared { get; set; }
		public string AllowUpdate { get; set; }
		public string PreviewImageUrl { get; set; }
		public int IdEmailTemplateType { get; set; }
		public int IdEmailTemplateGroup { get; set; }
		public string ListingSectionList { get; set; }
		public string UseTemplateStudio { get; set; }
		public string AdditionalData { get; set; }
		public bool IsFavorite { get; set; }
		public string SocialMediaShareImageUrl { get; set; }
		public string PublicAccessToken { get; set; }
	}
}
