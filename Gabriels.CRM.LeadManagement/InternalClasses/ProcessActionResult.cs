using System;

namespace Gabriels.CRM.LeadManagement
{
	public class ProcessActionResult
	{
		/// <summary>
		/// The status represents the ajax call's status.
		/// </summary>
		public bool Status { get; set; }

		/// <summary>
		/// The message represents an errors message that can be shown to FE, when the ajax call has crashed/the response is not the desired one/can't be processed.
		/// </summary>
		public string Message { get; set; }

		/// <summary>
		/// The data represents the ajax's call result/response.
		/// </summary>
		public object Data { get; set; }

		/// <summary>
		/// This is never used and maybe should be removed?!
		/// </summary>
		public string[] SerializedProperties { get; set; }

		public ProcessActionResult()
		{
			Status = false;
			Message = string.Empty;
			Data = Array.Empty<object>();
			SerializedProperties = Array.Empty<string>();
		}
	}
}
