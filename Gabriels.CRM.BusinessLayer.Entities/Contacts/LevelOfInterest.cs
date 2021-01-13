using System;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Contacts
{
	public class LevelOfInterest : IKey
	{
		public int IdLevelOfInterest { get; set; }
		public string Name { get; set; }
		public string Key { get; set; }
	}
}
