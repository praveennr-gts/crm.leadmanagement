using System;
using Gabriels.CRM.BusinessLayer.Entities.Base;

namespace Gabriels.CRM.BusinessLayer.Entities.Configuration
{
	public class ClientCustomerType : IKey
	{
		public int IdClientCustomerType { get; set; }
		public String Name { get; set; }
		public string Key { get; set; }
		public string Action { get; set; }
	}
}
