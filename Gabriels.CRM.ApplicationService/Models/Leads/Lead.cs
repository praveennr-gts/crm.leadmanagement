using Gabriels.CRM.BusinessLayer.Entities.Enums;

namespace Gabriels.CRM.ApplicationService.Models.Leads
{
	public class Lead
	{
		/// <summary>
		/// IdLead generated for the lead in db
		/// </summary>
		public int IdLead { get; set; }

		/// <summary>
		/// IdLead generated for the lead in db
		/// </summary>
		public int IdUser { get; set; }

		/// <summary>
		/// IdWebsite - comes as part of a listing id
		/// </summary>
		public int IdWebsite { get; set; }

		/// <summary>
		/// IdWebsite - comes as part of a listing id
		/// </summary>
		public int IdAccount { get; set; }

		/// <summary>
		/// The IdAgent that has to be contacted with the lead
		/// </summary>
		public string ContactIdAgent { get; set; }

		/// <summary>
		/// The IdRecord (can be IdListing, IdAgent or IdBroker depending from where the lead was sent)
		/// </summary>
		public string IdRecord { get; set; }

		/// <summary>
		/// The IdRecord (can be IdListing, IdAgent or IdBroker depending from where the lead was sent)
		/// </summary>
		public string PropertyThumbnail { get; set; }


		/// <summary>
		/// The Channel of the contacted listing
		/// </summary>
		public string Channel { get; set; }

		public string PropertyType { get; set; }

		public string Bedroom { get; set; }

		public string Bathroom { get; set; }

		/// <summary>
		/// The Price of the contacted listing 
		/// </summary>
		public decimal? ListingPrice { get; set; }

		/// <summary>
		/// Agent, Listing, Broker
		/// </summary>
		public RecordType RecordType { get; set; }

		/// <summary>
		/// User Email
		/// </summary>
		public string Email { get; set; }

		/// <summary>
		/// User Name
		/// </summary>
		public string Name { get; set; }

		/// <summary>
		/// User Phone
		/// </summary>

		public string Phone { get; set; }

		/// <summary>
		/// Record Title
		/// </summary>
		public string Title { get; set; }

		/// <summary>
		/// Listing Address
		/// </summary>
		public string Address { get; set; }

		/// <summary>
		/// ^ concat dates
		/// </summary>
		public string RequestDateTime { get; set; }

		public string AppointmentType { get; set; }

		/// <summary>
		/// the refferer field in postinfo 
		/// </summary>
		public string SEOUrl { get; set; }
		/// <summary>
		/// User Message
		/// </summary>
		public string Message { get; set; }
		/// <summary>
		/// either ContactAgentId (for listing) or IdRecord for agent or broker
		/// </summary>
		public string EneContactId { get; set; }

		/// <summary>
		/// PropertyLink info
		/// </summary>
		public string PropertyLink { get; set; }

		/// <summary>
		/// IdLeadType info
		/// </summary>
		public int? IdLeadType { get; set; }

		/// <summary>
		/// raw qs lead data.
		/// </summary>
		public string LeadDataRaw { get; set; }

		public bool IsFromMobileApp { get; set; } = false;

		public string SearchCriteria { get; set; }

		public string ContactDateTime { get; set; }
	}
}