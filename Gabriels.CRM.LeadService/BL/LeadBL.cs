using System;
using System.Collections.Specialized;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.LeadService.DAL;
using Gabriels.CRM.LeadService.Entities;

namespace Gabriels.CRM.LeadService.BL
{
	public partial class LeadBL
	{
		public Lead Lead { get; set; } = new Lead();

		// --- Methods --------------------------

		/// <summary>
		/// Sets the lead data from web request
		/// </summary>
		/// <param name="data"></param>
		public LeadBL GetDataFromQueryString(NameValueCollection data)
		{
			Lead.IdLeadType = string.IsNullOrEmpty(data[RequestKeys.IdLeadType]) ? (int?)null : Convert.ToInt32(data[RequestKeys.IdLeadType]);
			Lead.IdRecord = data[RequestKeys.IdRecord];
			Lead.IdUser = (data.AllKeys.Contains(RequestKeys.IdUser)) ? Convert.ToInt32(data[RequestKeys.IdUser]) : 0;
			// we should get idwebsite from the listing record and use passed IdWebsite from service only if this is SharedListing(idclient 10)
			Lead.IdWebsite = Convert.ToInt32(data[RequestKeys.IdWebsite]);

			Lead.AppointmentType = data[RequestKeys.AppointmentType];
			Lead.Email = data[RequestKeys.Email];
			Lead.Message = data[RequestKeys.Message];
			Lead.Name = data[RequestKeys.Name];
			Lead.Phone = data[RequestKeys.Phone] ?? string.Empty;
			Lead.PropertyLink = data[RequestKeys.PropertyLink] ?? string.Empty;
			Lead.SEOUrl = data[RequestKeys.SEOUrl];

			var listing = GetListing(Lead.IdRecord);
			Lead.RecordType = GetRecordType(Lead.IdRecord);
			if (Lead.RecordType == RecordType.Listing)
			{
				Lead.Address = listing?.AddressDisplay?.Replace(", apt.", "") ?? string.Empty;
				Lead.Channel = listing?.Channel ?? string.Empty;
				Lead.EneContactId = Lead.ContactIdAgent = data[RequestKeys.ContactAgentId].Split('^')[0];
				Lead.ContactIdAgent = RemoveSiteAndRecordTypePrefix(Lead.ContactIdAgent);
				Lead.Title = listing == null ? string.Empty : SetTitle(listing);

				Lead.PropertyThumbnail = listing?.PropertyThumbnail ?? string.Empty;
				Lead.ListingPrice = (listing?.PriceUnformatted ?? 0) <= 0 ? null : (decimal?)listing.PriceUnformatted;

				Lead.PropertyType = listing?.DecodePropertyType ?? string.Empty;
				Lead.Bathroom = listing?.BathsCombined ?? string.Empty;
				Lead.Bedroom = listing?.Bedroom ?? string.Empty;
			}
			else if (Lead.RecordType == RecordType.Agent)
			{
				Lead.Address = string.Empty;
				Lead.Channel = "Associates";
				Lead.ContactIdAgent = RemoveSiteAndRecordTypePrefix(Lead.IdRecord);
				Lead.EneContactId = Lead.IdRecord;
				Lead.Title = listing?.AgentDirectoryName ?? string.Empty;
				Lead.Title = listing?.AgentDirectoryName ?? string.Empty;
			}
			else // RecordType == RecordType.Broker
			{
				Lead.Address = string.Empty;
				Lead.Channel = "Associates";
				Lead.ContactIdAgent = string.Empty;
				Lead.EneContactId = Lead.IdRecord;
				Lead.Title = listing?.AdvertiserName ?? string.Empty;
			}

			Lead.IdAccount = GetIdAccount(Lead.IdRecord);

			// put all dates into dictionary
			Lead.RequestDateTime = SetContactDateTime(data, "|", "^");

			return this;
		}

		public LeadBL GetDataFromUserAgent(string RequestUA)
		{
			Lead.IsFromMobileApp = RequestUA?.Contains(RequestKeys.GtsMobileAppUserAgent) ?? false;

			return this;
		}

		public ResponseMessage ProcessLead()
		{
			return LeadDAL.ProcessLead(Lead);
		}

		private RecordType GetRecordType(string ID)
		{
			RecordType recordType = RecordType.Listing;
			string[] idListingParts = ID.Split('-');

			if (idListingParts.Length > 1)
			{
				switch (idListingParts[1].ToLower())
				{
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

		private ListingES GetListing(string IdRecord)
		{
			var listingsBL = ModuleContainer.Container.Resolve<IListingsBL>();
			var listings = listingsBL.GetESRecordsByIdsAsync(null, new[] { IdRecord }).GetAwaiter().GetResult();

			ListingES listing = null;
			if (listings.Item2 > 0)
			{
				listing = listings.Item1.First();
			}

			return listing;
		}

		private string SetTitle(ListingES listing)
		{
			var title = listing?.AddressDisplay?.Replace(", apt.", "") ?? string.Empty;

			decimal price;
			title += string.IsNullOrEmpty(listing?.Price) ? string.Empty :
				decimal.TryParse(listing.Price, out price) ? string.Format(" {0:C} ", price) : listing.Price;

			title += string.Format("{0}/{1}",
				string.IsNullOrEmpty(listing?.Bedroom) ? string.Empty : $" {listing.Bedroom} BD ",
				string.IsNullOrEmpty(listing?.BathsFull) ? string.Empty : $" {listing.BathsFull} BA"
				).Trim('/');

			return title.Trim();
		}

		private string SetContactDateTime(NameValueCollection Data, string TimeDelimiter, string DateTimeDelimiter)
		{
			var keys = new string[] { RequestKeys.DateTime1, RequestKeys.DateTime2, RequestKeys.DateTime3 };

			var dts = Data.AllKeys
				.Where(k => keys.Contains(k) && !string.IsNullOrWhiteSpace(Data[k]))
				.Select(k => Data[k].Replace(" ", TimeDelimiter));

			return string.Join(DateTimeDelimiter, dts);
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
				return string.Join("-", idListingParts.Skip(2).ToArray());
			}
			else
			{
				return ID;
			}
		}

	}
}
