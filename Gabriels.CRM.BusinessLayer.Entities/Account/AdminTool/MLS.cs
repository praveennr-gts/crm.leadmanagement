using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Gabriels.CRM.BusinessLayer.Entities.Account.AdminTool
{
	public class MLSInfo
	{
		[JsonProperty(PropertyName = "userName")]
		public string UserName { get; set; }

		[JsonProperty(PropertyName = "userPhone")]
		public string UserPhone { get; set; }

		[JsonProperty(PropertyName = "userEmail")]
		public string UserEmail { get; set; }

		[JsonProperty(PropertyName = "mls")]
		public Mls Mls { get; set; }

		[JsonProperty(PropertyName = "additionalInformation")]
		public string AdditionalInformation { get; set; }

		[JsonProperty(PropertyName = "active")]
		public bool Active { get; set; }
	}

	public class Mls
	{
		[JsonProperty(PropertyName = "idMls")]
		public int IdMls { get; set; }

		[JsonProperty(PropertyName = "name")]
		public string Name { get; set; }

		[JsonProperty(PropertyName = "generalServiceArea")]
		public string GeneralServiceArea { get; set; }

		[JsonProperty(PropertyName = "isUserCurrentMember")]
		public bool IsUserCurrentMember { get; set; }
	}

	public class MlsList
	{
		public int totalCount { get; set; }
		[JsonProperty(PropertyName = "mlsResult")]

		public List<MLSResult> mlsResult { get; set; }
	}

	public class MLSResult
	{
		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public int IdAccountGroup { get; set; }

		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public int IdWebsite { get; set; }

		public int IdMls { get; set; }

		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public string Name { get; set; }

		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public string DisplayName { get; set; }

		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public string Active { get; set; }

		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public int IdStatus { get; set; }

		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public string MLSApproval { get; set; }

		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public string DataStatus { get; set; }

		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public string AggrementDocumentUrl { get; set; }

		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public DateTime UpdatedDate { get; set; }

		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public string UpdatedName { get; set; }

		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public string UpdatedEmail { get; set; }

		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public string IdOfficeList { get; set; }

		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public string IdAgentsList { get; set; }

		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public string IdListingsList { get; set; }

		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public string WebsiteName { get; set; }
	}

	public class MLSId
	{
		[JsonProperty(PropertyName = "mlsIds")]
		public int[] MLSIds { get; set; }
	}

	public class MLSStatus
	{
		[JsonProperty(PropertyName = "idStatus")]
		public int IdStatus { get; set; }

		[JsonProperty(PropertyName = "statusName")]
		public string StatusName { get; set; }
	}
}