using System;
using System.Xml.Serialization;

namespace Gabriels.CRM.BusinessLayer.ServiceSettings
{
	/// <summary>
	/// Class used for holding endpoint information.
	/// </summary>
	[XmlRoot(ElementName = "endpointSettings")]
	public class EndpointSettings
	{
		/// <summary>
		/// Name.
		/// </summary>
		[XmlElement(ElementName = "name")]
		public String Name { get; set; }

		/// <summary>
		/// Address.
		/// </summary>
		[XmlElement(ElementName = "address")]
		public String Address { get; set; }

		/// <summary>
		/// Binding.
		/// </summary>
		[XmlElement(ElementName = "binding")]
		public String Binding { get; set; }

		/// <summary>
		/// Binding configuration.
		/// </summary>
		[XmlElement(ElementName = "bindingConfiguration")]
		public String BindingConfiguration { get; set; }

		/// <summary>
		/// Contract.
		/// </summary>
		[XmlElement(ElementName = "contract")]
		public String Contract { get; set; }
	}
}
