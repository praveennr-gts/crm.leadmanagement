using System;
using System.Collections.Generic;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.Common.Logging;

namespace Gabriels.CRM.LeadService
{
	public class Lead
	{
		#region Fields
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
		#endregion


		/// <summary>
		/// Checks the validity of the lead 
		/// </summary>
		/// <param name="LeadInfo"></param>
		/// <returns></returns>
		public bool Valid(System.Collections.Specialized.NameValueCollection LeadInfo)
		{

			if (!LeadInfo.HasKeys())
				return false;

			try
			{
				if (!LeadInfo.AllKeys.Contains(RequestKeys.IdRecord) ||
					!LeadInfo.AllKeys.Contains(RequestKeys.Name) ||
					!LeadInfo.AllKeys.Contains(RequestKeys.Email) ||
					!LeadInfo.AllKeys.Contains(RequestKeys.ContactAgentId) ||
					!LeadInfo.AllKeys.Contains(RequestKeys.IdWebsite))
				{
					return false;
				}

				IdWebsite = Convert.ToInt32(LeadInfo[RequestKeys.IdWebsite]);
				if (!BaseConfiguration.Sites.Contains(String.Format("|" + IdWebsite + "|")))
				{
					return false;
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException(String.Format("{0} - Lead:Valid() function error", LeadDataRaw), ex), true);
			}
			return true;
		}

		/// <summary>
		/// Sets the lead data from web request
		/// </summary>
		/// <param name="data"></param>
		public void SetLead(System.Collections.Specialized.NameValueCollection data)
		{
			RecordType = GetRecordType(data[RequestKeys.IdRecord]);
			//we should get idwebsite from the listing record and use passed IdWebsite from service
			//only if this is SharedListing(idclient 10)
			IdWebsite = Convert.ToInt32(data[RequestKeys.IdWebsite]);
			IdRecord = data[RequestKeys.IdRecord];

			var listingsBL = ModuleContainer.Container.Resolve<IListingsBL>();

			var listings = listingsBL.GetRecordsByIdsAsync(null, new [] { IdRecord }).GetAwaiter().GetResult();

			ListingES listing = null;
			if (listings.Item2 > 0)
			{
				listing = listings.Item1.First();
			}

			decimal price;
			if (RecordType == RecordType.Listing)
			{
				Title = listing != null ? SetTitle(listing) : "";
				Address = listing != null && !string.IsNullOrEmpty(listing.AddressDisplay) ? listing.AddressDisplay.Replace(", apt.", "") : "";
				PropertyThumbnail = listing != null && !string.IsNullOrEmpty(listing.PropertyThumbnail) ? listing.PropertyThumbnail : "";
				Channel = listing != null && !string.IsNullOrEmpty(listing.Channel) ? listing.Channel : "";
				ListingPrice = listing != null && listing.PriceUnformatted > 0  ? (decimal?)listing.PriceUnformatted : null;
				EneContactId = ContactIdAgent = (data[RequestKeys.ContactAgentId].Contains("^")) ? data[RequestKeys.ContactAgentId].Split('^')[0] : data[RequestKeys.ContactAgentId];
				ContactIdAgent = RemoveSiteAndRecordTypePrefix(ContactIdAgent);
			}
			else if (RecordType == RecordType.Agent)
			{
				EneContactId = data[RequestKeys.IdRecord];
				Title = listing != null && !string.IsNullOrEmpty(listing.AgentDirectoryName) ? listing.AgentDirectoryName : "";
				Address = "";
				ContactIdAgent = RemoveSiteAndRecordTypePrefix(data[RequestKeys.IdRecord]);
				Channel = "Associates";
			}
			else //RecordType == RecordType.Broker
			{
				Title = listing != null && !string.IsNullOrEmpty(listing.AdvertiserName) ? listing.AdvertiserName : "";
				Address = "";
				EneContactId = data[RequestKeys.IdRecord];
				ContactIdAgent = "";
				Channel = "Associates";
			}

			IdAccount = GetIdAccount(data[RequestKeys.IdRecord]);
			Email = data[RequestKeys.Email];
			Name = data[RequestKeys.Name];
			Phone = (data.AllKeys.Contains(RequestKeys.Phone)) ? data[RequestKeys.Phone] : "";
			IdUser = (data.AllKeys.Contains(RequestKeys.IdUser)) ? Convert.ToInt32(data[RequestKeys.IdUser]) : 0;
			Message = data[RequestKeys.Message];
			SEOUrl = data[RequestKeys.SEOUrl];
			PropertyLink = data[RequestKeys.PropertyLink] ?? String.Empty;
			IdLeadType = !string.IsNullOrEmpty(data[RequestKeys.IdLeadType]) ? Convert.ToInt32(data[RequestKeys.IdLeadType]) : (int?)null;

			//lets put all dates into dictionary

			this.RequestDateTime = SetContactDateTime(data, "|", "^");
		}

		#region Helper Methods
		private RecordType GetRecordType(string ID)
		{
			RecordType recordType = RecordType.Listing;
			string[] idListingParts = ID.Split('-');
			string rType = "";
			if (idListingParts.Length > 1)
			{
				switch (idListingParts[1].ToLower())
				{
					case "l":
						{
							recordType = RecordType.Listing;
							break;
						}
					case "a":
						{
							recordType = RecordType.Agent;
							break;
						}
					case "b":
						{
							recordType = RecordType.Broker;
							break;
						}
					default:
						{
							recordType = RecordType.Listing;
							break;
						}

				}

			}
			return recordType;
		}

		private string SetTitle(ListingES listing)
		{
			var title = !string.IsNullOrEmpty(listing.AddressDisplay) ? listing.AddressDisplay.Replace(", apt.", "") : "";
			decimal price;
			title += !string.IsNullOrEmpty(listing.Price)
						? decimal.TryParse(listing.Price, out price)
							? string.Format(" {0:C} ", price)
							: listing.Price
						: "";
			title += string.Format("{0}/{1}", !string.IsNullOrEmpty(listing.Bedroom) ? " " + listing.Bedroom + " BD " : "", !string.IsNullOrEmpty(listing.BathsFull) ? " " + listing.BathsFull + " BA" : "").Trim('/');
			return title.Trim();
		}

		private string SetContactDateTime(System.Collections.Specialized.NameValueCollection Data, string TimeDilimeter, string DateTimeDilimeter)
		{
			List<string> keys = new List<string> { RequestKeys.DateTime1, RequestKeys.DateTime2, RequestKeys.DateTime3 };
			List<string> listDateAndTime = (from k in keys where !String.IsNullOrEmpty(Data[k]) select Data[k].Replace(" ", TimeDilimeter)).ToList();
			return String.Join(DateTimeDilimeter, listDateAndTime);
		}

		private int GetIdAccount(string ID)
		{
			int idAccount = 0;
			string[] idListingParts = ID.Split('-');
			if (idListingParts.Length > 3)  //valid id 
			{
				idAccount = Convert.ToInt32(idListingParts[2]);
			}
			return idAccount;
		}

		private string RemoveSiteAndRecordTypePrefix(string ID)
		{
			//CLM-5504 remove the validation for 3 valid parts, just remove first two
			string[] idListingParts = ID.Split('-');
			if (idListingParts.Length > 2)
			{
				return String.Join("-", idListingParts.Skip(2).ToArray());
			}
			else
			{
				return ID;
			}
		}
		#endregion
	}
}
