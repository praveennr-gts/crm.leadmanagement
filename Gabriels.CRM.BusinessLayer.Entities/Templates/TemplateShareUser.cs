using System;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Templates
{
	public class TemplateShareUser : IBusinessEntity
	{
		public int IdAppUser { get; set; }
		public String Name { get; set; }
	}
}
