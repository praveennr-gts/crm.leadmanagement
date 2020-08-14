using System;
using Gabriels.CRM.BusinessLayer.Entities.Enums;

namespace Gabriels.CRM.BusinessLayer.Entities.DataMiddleware
{
	public class ConnectionDetails
	{
		public int IdWebsite { get; set; }
		public string Index { get; set; }
		public string Host { get; set; }
		public ushort DXPort { get; set; }
		public ushort ElasticSearchPort { get; set; }
	}
}
