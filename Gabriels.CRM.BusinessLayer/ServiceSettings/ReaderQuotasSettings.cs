using System;
using System.Xml.Serialization;

namespace Gabriels.CRM.BusinessLayer.ServiceSettings
{
	/// <summary>
	/// Class used for holding reader quotas info.
	/// </summary>
	[XmlRoot(ElementName = "readerQuotasSettings")]
	public class ReaderQuotasSettings
	{
		/// <summary>
		/// Max depth.
		/// </summary>
		[XmlElement(ElementName = "maxDepth")]
		public Int32 MaxDepth { get; set; }

		/// <summary>
		/// Max string content length.
		/// </summary>
		[XmlElement(ElementName = "maxStringContentLength")]
		public Int32 MaxStringContentLength { get; set; }

		/// <summary>
		/// Max array length.
		/// </summary>
		[XmlElement(ElementName = "maxArrayLength")]
		public Int32 MaxArrayLength { get; set; }

		/// <summary>
		/// Max bytes per read.
		/// </summary>
		[XmlElement(ElementName = "maxBytesPerRead")]
		public Int32 MaxBytesPerRead { get; set; }

		/// <summary>
		/// Max name table char count.
		/// </summary>
		[XmlElement(ElementName = "maxNameTableCharCount")]
		public Int32 MaxNameTableCharCount { get; set; }
	}
}
