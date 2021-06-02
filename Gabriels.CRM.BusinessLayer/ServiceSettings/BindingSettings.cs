using System;
using System.ServiceModel;
using System.Xml.Serialization;

namespace Gabriels.CRM.BusinessLayer.ServiceSettings
{
	/// <summary>
	/// Class used for holding binding information.
	/// </summary>
	[XmlRoot(ElementName = "bindingSettings")]
	public class BindingSettings
	{
		/// <summary>
		/// Gets or sets the name of the binding.
		/// </summary>
		[XmlElement(ElementName = "bindingType")]
		public BindingType Type { get; set; }

		/// <summary>
		/// Gets or sets the name of the binding.
		/// </summary>
		[XmlElement(ElementName = "name")]
		public String Name { get; set; }

		/// <summary>
		/// Gets or sets the interval of time provided for a connection to close before the transport raises an exception.
		/// </summary>
		[XmlElement(ElementName = "closeTimeout")]
		public UInt16 CloseTimeout { get; set; }

		/// <summary>
		/// Gets or sets the interval of time provided for a connection to open before the transport raises an exception.
		/// </summary>
		[XmlElement(ElementName = "openTimeout")]
		public UInt16 OpenTimeout { get; set; }

		/// <summary>
		/// Gets or sets the interval of time that a connection can remain inactive, during which no application messages are received, before it is dropped.
		/// </summary>
		[XmlElement(ElementName = "receiveTimeout")]
		public UInt16 ReceiveTimeout { get; set; }

		/// <summary>
		/// Gets or sets the interval of time provided for a write operation to complete before the transport raises an exception.
		/// </summary>
		[XmlElement(ElementName = "sendTimeout")]
		public UInt16 SendTimeout { get; set; }

		/// <summary>
		/// Gets or sets a value that determines whether transaction flow is enabled.
		/// </summary>
		[XmlElement(ElementName = "transactionFlow")]
		public Boolean TransactionFlow { get; set; }

		/// <summary>
		/// Gets or sets a value that indicates whether the service configured with the binding uses streamed or buffered (or both) modes of message transfer.
		/// </summary>
		[XmlElement(ElementName = "transferMode")]
		public TransferMode TransferMode { get; set; }

		/// <summary>
		/// Gets or sets the transactions protocol used by the service to flow transactions.
		/// </summary>
		[XmlElement(ElementName = "transactionProtocol")]
		public String TransactionProtocol { get; set; }

		///// <summary>
		///// Gets or sets a value that indicates whether the hostname is used to reach the service when matching the URI.
		///// </summary>
		//[XmlElement(ElementName = "hostNameComparisonMode")]
		//public HostNameComparisonMode HostNameComparisonMode { get; set; }

		/// <summary>
		/// Gets or sets the maximum number of queued connection requests that can be pending.
		/// </summary>
		[XmlElement(ElementName = "listenBacklog")]
		public UInt16 ListenBacklog { get; set; }

		/// <summary>
		/// Gets or sets the maximum size allowed for a buffer pool that stores TCP messages processed by the binding.
		/// </summary>
		[XmlElement(ElementName = "maxBufferPoolSize")]
		public Int32 MaxBufferPoolSize { get; set; }

		/// <summary>
		/// Gets or sets a value that specifies the maximum size, in bytes, of the buffer used to store messages in memory.
		/// </summary>
		[XmlElement(ElementName = "maxBufferSize")]
		public Int32 MaxBufferSize { get; set; }

		/// <summary>
		/// Gets or sets a value that controls the maximum number of connections to be pooled for subsequent reuse on the client and the maximum number of connections allowed to be pending dispatch on the server.
		/// </summary>
		[XmlElement(ElementName = "maxConnections")]
		public Int32 MaxConnections { get; set; }

		/// <summary>
		/// Gets or sets the maximum size for a received message that is processed by the binding.
		/// </summary>
		[XmlElement(ElementName = "maxReceivedMessageSize")]
		public UInt32 MaxReceivedMessageSize { get; set; }

		/// <summary>
		/// Gets or sets constraints on the complexity of SOAP messages that can be processed by endpoints configured with this binding.
		/// </summary>
		[XmlElement(ElementName = "readerQuotas")]
		public ReaderQuotasSettings ReaderQuotas { get; set; }

		/// <summary>
		/// BindingSettings public constructor
		/// </summary>
		public BindingSettings()
		{
			CloseTimeout = 1;
			OpenTimeout = 1;
			ReceiveTimeout = 1;
			SendTimeout = 1;
			//HostNameComparisonMode = HostNameComparisonMode.StrongWildcard;
			MaxBufferPoolSize = 524288;
			MaxReceivedMessageSize = 65536;

			ReaderQuotas = new ReaderQuotasSettings
			{
				MaxDepth = 32,
				MaxStringContentLength = 8192,
				MaxArrayLength = 16384,
				MaxBytesPerRead = 4096,
				MaxNameTableCharCount = 16384
			};

			MaxBufferSize = 65536;
		}
	}
}
