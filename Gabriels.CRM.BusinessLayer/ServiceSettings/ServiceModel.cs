using System;
using System.Xml.Serialization;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Xml;

namespace Gabriels.CRM.BusinessLayer.ServiceSettings
{
	/// <summary>
	/// Class used for holding service settings.
	/// </summary>
	[XmlRoot(ElementName = "serviceModel")]
	public class ServiceModel
	{
		#region Properties
		/// <summary>
		/// The service type
		/// </summary>
		[XmlElement(ElementName = "name")]
		public String Name { get; set; }

		/// <summary>
		/// The binding seetings instance.
		/// </summary>
		[XmlElement(ElementName = "binding")]
		public BindingSettings BindingSettings { get; set; }

		/// <summary>
		/// The endpoint settings instance.
		/// </summary>
		[XmlElement(ElementName = "endpoint")]
		public EndpointSettings EndpointSettings { get; set; }
		#endregion

		public Binding GetBindingFromServiceModel()
		{
			switch (BindingSettings.Type)
			{
				case BindingType.BasicHttpBinding:
					return GetBasicHttpBindingBindingFromServiceModel(this);
				case BindingType.NetTcpBinding:
					return GetNetTcpBindingBindingFromServiceModel(this);
				case BindingType.WSHttpBinding:
					return GetWSHttpBindingBindingFromServiceModel(this);
				default:
					throw new ArgumentOutOfRangeException();
			}
		}

		private static BasicHttpBinding GetBasicHttpBindingBindingFromServiceModel(ServiceModel serviceModel)
		{
			var binding = new BasicHttpBinding
			{
				Name = serviceModel.BindingSettings.Name,
				CloseTimeout = TimeSpan.FromMinutes(serviceModel.BindingSettings.CloseTimeout),
				OpenTimeout = TimeSpan.FromMinutes(serviceModel.BindingSettings.OpenTimeout),
				ReceiveTimeout = TimeSpan.FromMinutes(serviceModel.BindingSettings.ReceiveTimeout),
				SendTimeout = TimeSpan.FromMinutes(serviceModel.BindingSettings.SendTimeout),
				//HostNameComparisonMode = serviceModel.BindingSettings.HostNameComparisonMode,
				MaxBufferPoolSize = serviceModel.BindingSettings.MaxBufferPoolSize,
				MaxReceivedMessageSize = serviceModel.BindingSettings.MaxReceivedMessageSize,
				ReaderQuotas = new XmlDictionaryReaderQuotas
				{
					MaxDepth = serviceModel.BindingSettings.ReaderQuotas.MaxDepth,
					MaxStringContentLength =
						serviceModel.BindingSettings.ReaderQuotas.MaxStringContentLength,
					MaxArrayLength = serviceModel.BindingSettings.ReaderQuotas.MaxArrayLength,
					MaxBytesPerRead = serviceModel.BindingSettings.ReaderQuotas.MaxBytesPerRead,
					MaxNameTableCharCount =
						serviceModel.BindingSettings.ReaderQuotas.MaxNameTableCharCount
				},
				Security = { Mode = BasicHttpSecurityMode.None }
			};

			return binding;
		}

		private static NetTcpBinding GetNetTcpBindingBindingFromServiceModel(ServiceModel serviceModel)
		{
			var binding = new NetTcpBinding
			{
				Name = serviceModel.BindingSettings.Name,
				CloseTimeout = TimeSpan.FromMinutes(serviceModel.BindingSettings.CloseTimeout),
				OpenTimeout = TimeSpan.FromMinutes(serviceModel.BindingSettings.OpenTimeout),
				ReceiveTimeout = TimeSpan.FromMinutes(serviceModel.BindingSettings.ReceiveTimeout),
				SendTimeout = TimeSpan.FromMinutes(serviceModel.BindingSettings.SendTimeout),
				TransactionFlow = serviceModel.BindingSettings.TransactionFlow,
				TransferMode = serviceModel.BindingSettings.TransferMode,
				//HostNameComparisonMode = serviceModel.BindingSettings.HostNameComparisonMode,
				ListenBacklog = serviceModel.BindingSettings.ListenBacklog,
				MaxBufferPoolSize = serviceModel.BindingSettings.MaxBufferPoolSize,
				MaxBufferSize = serviceModel.BindingSettings.MaxBufferSize,
				MaxConnections = serviceModel.BindingSettings.MaxConnections,
				MaxReceivedMessageSize = serviceModel.BindingSettings.MaxReceivedMessageSize,
				ReaderQuotas = new XmlDictionaryReaderQuotas
				{
					MaxDepth = serviceModel.BindingSettings.ReaderQuotas.MaxDepth,
					MaxStringContentLength =
						serviceModel.BindingSettings.ReaderQuotas.MaxStringContentLength,
					MaxArrayLength = serviceModel.BindingSettings.ReaderQuotas.MaxArrayLength,
					MaxBytesPerRead = serviceModel.BindingSettings.ReaderQuotas.MaxBytesPerRead,
					MaxNameTableCharCount =
						serviceModel.BindingSettings.ReaderQuotas.MaxNameTableCharCount
				},
				Security = { Mode = SecurityMode.None }
			};

			return binding;
		}

		private static WSHttpBinding GetWSHttpBindingBindingFromServiceModel(ServiceModel serviceModel)
		{
			var binding = new WSHttpBinding
			{
				Name = serviceModel.BindingSettings.Name,
				CloseTimeout = TimeSpan.FromMinutes(serviceModel.BindingSettings.CloseTimeout),
				OpenTimeout = TimeSpan.FromMinutes(serviceModel.BindingSettings.OpenTimeout),
				ReceiveTimeout = TimeSpan.FromMinutes(serviceModel.BindingSettings.ReceiveTimeout),
				SendTimeout = TimeSpan.FromMinutes(serviceModel.BindingSettings.SendTimeout),
				TransactionFlow = serviceModel.BindingSettings.TransactionFlow,
				//HostNameComparisonMode = serviceModel.BindingSettings.HostNameComparisonMode,
				MaxBufferPoolSize = serviceModel.BindingSettings.MaxBufferPoolSize,
				MaxReceivedMessageSize = serviceModel.BindingSettings.MaxReceivedMessageSize,
				ReaderQuotas = new XmlDictionaryReaderQuotas
				{
					MaxDepth = serviceModel.BindingSettings.ReaderQuotas.MaxDepth,
					MaxStringContentLength =
						serviceModel.BindingSettings.ReaderQuotas.MaxStringContentLength,
					MaxArrayLength = serviceModel.BindingSettings.ReaderQuotas.MaxArrayLength,
					MaxBytesPerRead = serviceModel.BindingSettings.ReaderQuotas.MaxBytesPerRead,
					MaxNameTableCharCount =
						serviceModel.BindingSettings.ReaderQuotas.MaxNameTableCharCount
				},
				Security = { Mode = SecurityMode.None }
			};

			return binding;
		}
	}

	
}
