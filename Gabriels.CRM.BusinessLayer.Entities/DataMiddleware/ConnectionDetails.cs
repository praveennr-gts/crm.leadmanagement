using System;
using Gabriels.CRM.BusinessLayer.Entities.Enums;

namespace Gabriels.CRM.BusinessLayer.Entities.DataMiddleware
{
	public class ConnectionDetails
	{
		public Int32 IdWebsite { get; set; }
		public PipelineType PipelineType { get; set; }
		public String Host { get; set; }
		public UInt16 Port { get; set; }
	}
}
