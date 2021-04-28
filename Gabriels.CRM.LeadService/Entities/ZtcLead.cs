using System.Runtime.Serialization;

namespace Gabriels.CRM.LeadService.Entities
{
	public class ZtcLead
	{

		[DataMember]
		public string ContactIdAgent { get; set; }

		[DataMember]
		public int IdWebsite { get; set; }

		[DataMember]
		public int IdAccount { get; set; }

		[DataMember]
		public string Name { get; set; }

		[DataMember]
		public string Email { get; set; }

		[DataMember]
		public string Phone { get; set; }

		[DataMember]
		public string Message { get; set; }

		[DataMember]
		public string IdRecord { get; set; }

		[DataMember]
		public string Title { get; set; }

		[DataMember]
		public string SEOUrl { get; set; }

		[DataMember]
		public string Address { get; set; }

		[DataMember]
		public string PropertyThumbnail { get; set; }

		[DataMember]
		public string Channel { get; set; }

		[DataMember]
		public string PropertyType { get; set; }

		[DataMember]
		public string Bedroom { get; set; }

		[DataMember]
		public string Bathroom { get; set; }

		[DataMember]
		public decimal? ListingPrice { get; set; }

		[DataMember]
		public string SearchCriteria { get; set; }

		[DataMember]
		public string ContactDateTime { get; set; }

	}
}