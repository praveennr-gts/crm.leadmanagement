using System;
using Gabriels.CRM.DataAccessLayer.Entities.Base;

namespace Gabriels.CRM.DataAccessLayer.Entities.Templates
{
	public class TemplateShareUserInfo : IEntity
	{
		public int IdAppUser { get; set; }
		public String Name { get; set; }
	}
}
