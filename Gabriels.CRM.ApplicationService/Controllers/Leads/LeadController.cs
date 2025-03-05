using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using Gabriels.CRM.ApplicationService.Models.Leads;
using Gabriels.CRM.ApplicationService.Responses;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Contacts;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.Entities.Listings;
using Gabriels.CRM.BusinessLayer.Lead;
using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.Common.Utilities;
using Newtonsoft.Json;
using Gabriels.CRM.BusinessLayer.Listings;
using Gabriels.CRM.ApplicationService.Filters;
using System.Web.Http.Cors;

namespace Gabriels.CRM.ApplicationService.Controllers
{
	[FlagThrottle(Name = "LeadAPI-Lead", Seconds = 0.1)]
	[EnableCors(origins: "*", headers: "*", methods: "*")]
	public class LeadController : ApiController
	{
		private readonly IContactsBL _contactsBL;
		private readonly ILeadBL _leadBL;
		private readonly IConfigurationBL _configurationBL;
		private readonly IListingsBL _listingsBL;

		public LeadController(IContactsBL contactsBL, ILeadBL leadBL, IConfigurationBL configurationBL, IListingsBL listingsBL)
		{
			_contactsBL = contactsBL;
			_leadBL = leadBL;
			_configurationBL = configurationBL;
			_listingsBL = listingsBL;
		}

		[Route("LeadService.svc/rest/crmsubmitlead")]
		[AcceptVerbs(new[] { "GET", "POST" })]
		public async Task CRMSubmitLead()
		{
			var response = new ProcessResultLead() { Success = false, IdLead = -1, Message = "Error" };
			var requestQueryString = HttpContext.Current.Request.QueryString;

			try
			{
				ExceptionLogger.LogInfo(new CRMException($"LeadData {requestQueryString}"));
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("Logging LeadData exception", ex));
			}

			try
			{
				var isValid = await ValidateAsync(requestQueryString);
				if (!isValid)
				{
					throw new HttpRequestValidationException("InvalidLeadData");
				}

				var requestUserAgentHeader = HttpContext.Current.Request.UserAgent;
				var lead = await SetLead(requestQueryString, HttpContext.Current.Request.UserAgent);
				var UserIpAddress = ClientIP.Get();

				var idLead = await _leadBL.SaveLeadAsync(lead.IdWebsite, lead.IdAccount, lead.Name, lead.Email, lead.Phone, lead.Message,
					lead.ContactIdAgent, lead.IdRecord, lead.IdUser, lead.SEOUrl, lead.Title, lead.Address, lead.PropertyThumbnail,
					lead.Channel, lead.PropertyType, lead.Bathroom, lead.Bedroom, lead.ListingPrice, (int)lead.RecordType, lead.RequestDateTime,
					lead.PropertyLink, appointmentType: lead.AppointmentType, isFromMobileApp: lead.IsFromMobileApp, userIpAddress: UserIpAddress);

				if (idLead > 0)
				{
					await _contactsBL.UpdatePartialByIdLeadAsync(idLead);

					response.IdLead = idLead;
					response.Success = true;
					response.Message = "Success";
				}
			}
			catch (Exception ex)
			{
				const string message = "Could not process the request!";
				ExceptionLogger.LogException(new CRMException($"{message} - LeadData [{requestQueryString}]", ex));
				response.Message = $"{message} {Environment.NewLine} {ex.Message}";
			}

			//return response;

			#region "Response with JsonP support"

			var callback = requestQueryString["callback"];
			var httpRresponse = HttpContext.Current.Response;			

			if (!string.IsNullOrEmpty(callback))
			{
				httpRresponse.ContentType = "application/javascript";
				var jsonpData = string.Format("{0}({1})", callback, JsonConvert.SerializeObject(response));
				httpRresponse.Write(jsonpData);
			}
			else
			{
				httpRresponse.ContentType = "application/json";
				var jsonData = JsonConvert.SerializeObject(response);
				httpRresponse.Write(jsonData);
			}

			httpRresponse.Flush(); // Ensure the response is sent to the client
			httpRresponse.End();   // End the response to avoid further modifications

			#endregion
		}

		[Route("LeadService.svc/rest/crmpostztclead")]
		public async Task<ProcessResultLead> CRMPostZtcLead(Lead ztcLead)
		{
			var ztcPosted = string.Empty;
			try
			{
				ztcPosted = JsonConvert.SerializeObject(ztcLead);
				ExceptionLogger.LogInfo(new CRMException(string.Format("ZTCLeadData {0}", ztcPosted)));
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("CRMPostZtcLead", ex));
			}

			try
			{
				if (ztcLead.IdWebsite > 0
					&& !string.IsNullOrEmpty(ztcLead.Name)
					&& !string.IsNullOrEmpty(ztcLead.Email)
					&& !string.IsNullOrEmpty(ztcLead.IdRecord))
				{
					var UserIpAddress = ClientIP.Get();

					var idLead = await _leadBL.SaveLeadAsync(ztcLead.IdWebsite, ztcLead.IdAccount, ztcLead.Name, ztcLead.Email, ztcLead.Phone, ztcLead.Message,
						ztcLead.ContactIdAgent, ztcLead.IdRecord, 0, ztcLead.SEOUrl, ztcLead.Title, ztcLead.Address, ztcLead.PropertyThumbnail,
						ztcLead.Channel, ztcLead.PropertyType, ztcLead.Bathroom, ztcLead.Bedroom, ztcLead.ListingPrice, 1, null, ztcLead.SEOUrl, 36, ztcLead.ContactDateTime, userIpAddress: UserIpAddress);

					if (idLead > 0)
					{
						return new ProcessResultLead
						{
							IdLead = idLead,
							Success = true,
							Message = "Success"
						};
					}
				}

				ExceptionLogger.LogInfo(new CRMException(string.Format("Invalid ZTCLeadData {0}", ztcPosted)));
				return new ProcessResultLead { Success = false, Message = "Invalid ZTCLeadData" };
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException($"ZTCLeadData {ztcPosted}", ex));
				return new ProcessResultLead { Success = false, Message = ex.Message };
			}
		}

		[Route("LeadService.svc/rest/crmsubmiterrorcode")]
		public async Task<ProcessResultLead> CRMSubmitErrorCode()
		{
			var errorCode = string.Empty;
			try
			{
				if (!string.IsNullOrEmpty(HttpContext.Current.Request.QueryString.ToString())
					&& HttpContext.Current.Request.QueryString.HasKeys())
				{
					errorCode = HttpContext.Current.Request.QueryString["ResponseCode"];
					int.TryParse(HttpContext.Current.Request.QueryString["IdWebsite"], out int idWebsite);
					var idWebsites = await _configurationBL.GetActiveIdWebsitesAsync();
					if (idWebsites.ToList().Contains(idWebsite))
					{
						if (!string.IsNullOrEmpty(errorCode))
						{
							try
							{
								int rowsAffected = await _leadBL.LogFailedRequestAsync(idWebsite, errorCode);
								return new ProcessResultLead() { Success = true, IdLead = -1, Message = string.Format("{0}-inserted records {1}", errorCode, rowsAffected) };
							}
							catch (Exception ex)
							{
								ExceptionLogger.LogException(new CRMException(String.Format("CRM CRMSubmitErrorCode {0}", errorCode), ex));
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException("LeadService CRMSubmitLead parsing lead data ", ex));
				return new ProcessResultLead() { Success = false, IdLead = -1, Message = "ParsingError" };
			}
			return new ProcessResultLead() { Success = true, IdLead = -1, Message = errorCode };
		}

		private async Task<bool> ValidateAsync(NameValueCollection postData)
		{
			try
			{
				if (!postData.HasKeys() ||
					!postData.AllKeys.Contains(RequestKeys.IdRecord) ||
					!postData.AllKeys.Contains(RequestKeys.Name) ||
					!postData.AllKeys.Contains(RequestKeys.Email) ||
					!postData.AllKeys.Contains(RequestKeys.ContactAgentId) ||
					!postData.AllKeys.Contains(RequestKeys.IdWebsite))
				{
					return false;
				}

				int.TryParse(postData[RequestKeys.IdWebsite], out int idWebsite);
				var idWebsites = await _configurationBL.GetActiveIdWebsitesAsync();
				if (!idWebsites.ToList().Contains(idWebsite))
				{
					return false;
				}
				return true;
			}
			catch (Exception ex)
			{
				ExceptionLogger.LogException(new CRMException($"{postData} - Validate() function error", ex));
				return false;
			}
		}

		private async Task<Lead> SetLead(NameValueCollection requestQueryString, string requestUserAgent)
		{
			var lead = new Lead
			{
				LeadDataRaw = JsonConvert.SerializeObject(requestQueryString.AllKeys.ToDictionary(k => k, k => requestQueryString[k])),
				IsFromMobileApp = requestUserAgent?.Contains(RequestKeys.GtsMobileAppUserAgent) ?? false
			};

			lead.IdLeadType = !string.IsNullOrEmpty(requestQueryString[RequestKeys.IdLeadType]) ? Convert.ToInt32(requestQueryString[RequestKeys.IdLeadType]) : (int?)null;
			lead.IdRecord = requestQueryString[RequestKeys.IdRecord];
			lead.IdAccount = !string.IsNullOrEmpty(requestQueryString[RequestKeys.IdAccount]) ? Convert.ToInt32(requestQueryString[RequestKeys.IdAccount]) : 0;
			lead.IdUser = (requestQueryString.AllKeys.Contains(RequestKeys.IdUser)) ? Convert.ToInt32(requestQueryString[RequestKeys.IdUser]) : 0;
			lead.IdWebsite = Convert.ToInt32(requestQueryString[RequestKeys.IdWebsite]);

			lead.AppointmentType = requestQueryString[RequestKeys.AppointmentType];
			lead.Email = requestQueryString[RequestKeys.Email];
			lead.Message = requestQueryString[RequestKeys.Message];
			lead.Name = requestQueryString[RequestKeys.Name];
			lead.Phone = requestQueryString[RequestKeys.Phone] ?? string.Empty;
			lead.PropertyLink = requestQueryString[RequestKeys.PropertyLink] ?? string.Empty;
			lead.SEOUrl = requestQueryString[RequestKeys.SEOUrl];

			var record = await GetRecordById(lead.IdRecord);
			lead.RecordType = GetRecordType(lead.IdRecord);
			if (lead.RecordType == RecordType.Listing)
			{
				lead.Address = record?.Address?.Replace(", apt.", "") ?? string.Empty;
				lead.Channel = record?.Channel ?? string.Empty;
				lead.EneContactId = lead.ContactIdAgent = requestQueryString[RequestKeys.ContactAgentId].Split('^')[0];
				lead.ContactIdAgent = RemoveSiteAndRecordTypePrefix(lead.ContactIdAgent);
				lead.Title = record == null ? string.Empty : SetTitle(record);

				lead.PropertyThumbnail = record?.PropertyThumbnail ?? string.Empty;
				lead.ListingPrice = (record?.Price ?? 0) <= 0 ? null : (decimal?)record.Price;

				lead.PropertyType = record?.PropertyType ?? string.Empty;
				lead.Bathroom = record?.Baths ?? string.Empty;
				lead.Bedroom = record?.Bedrooms ?? string.Empty;
			}
			else if (lead.RecordType == RecordType.Agent)
			{
				lead.Address = string.Empty;
				lead.Channel = "Associates";
				lead.ContactIdAgent = RemoveSiteAndRecordTypePrefix(lead.IdRecord);
				lead.EneContactId = lead.IdRecord;
				lead.Title = record?.AgentName ?? string.Empty;
				lead.Title = record?.AgentName ?? string.Empty;
			}
			else // RecordType == RecordType.Broker
			{
				lead.Address = string.Empty;
				lead.Channel = "Associates";
				lead.ContactIdAgent = string.Empty;
				lead.EneContactId = lead.IdRecord;
				lead.Title = record?.AdvertiserName ?? string.Empty;
			}

			if(lead.IdAccount == 0) lead.IdAccount = GetIdAccount(lead.IdRecord);

			// put all dates into dictionary
			lead.RequestDateTime = SetContactDateTime(requestQueryString, "|", "^");

			return lead;
		}

		private RecordType GetRecordType(string idRecord)
		{
			var recordType = RecordType.Listing;
			var idRecordParts = idRecord.Split('-');

			if (idRecordParts.Length > 1)
			{
				switch (idRecordParts[1].ToLower())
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

		private async Task<RecordData> GetRecordById(string idRecord)
		{
			var listing = await _listingsBL.GetRecordsByIdsAsync(idRecord);

			return listing;
		}

		private string SetTitle(RecordData record)
		{
			var title = record?.Address?.Replace(", apt.", "") ?? string.Empty;

			var recordPrice = record.Price.ToString(CultureInfo.InvariantCulture);
			title += recordPrice.Equals(0) ? recordPrice : string.Format(" {0:C} ", recordPrice);

			title += string.Format("{0}/{1}",
				string.IsNullOrEmpty(record.Bedrooms) ? string.Empty : $" {record.Bedrooms} BD ",
				string.IsNullOrEmpty(record?.Baths) ? string.Empty : $" {record.Baths} BA"
				).Trim('/');

			return title.Trim();
		}

		private string SetContactDateTime(NameValueCollection data, string timeDelimiter, string dateTimeDelimiter)
		{
			var keys = new string[] { RequestKeys.DateTime1, RequestKeys.DateTime2, RequestKeys.DateTime3 };

			var dts = data.AllKeys
				.Where(k => keys.Contains(k) && !string.IsNullOrWhiteSpace(data[k]))
				.Select(k => data[k].Replace(" ", timeDelimiter));

			return string.Join(dateTimeDelimiter, dts);
		}

		private int GetIdAccount(string idListing)
		{
			int idAccount = 0;
			string[] idListingParts = idListing.Split('-');
			if (idListingParts.Length > 3)
			{
				idAccount = Convert.ToInt32(idListingParts[2]);
			}
			return idAccount;
		}

		private string RemoveSiteAndRecordTypePrefix(string idListing)
		{
			var idListingParts = idListing.Split('-');
			if (idListingParts.Length > 2)
			{
				return string.Join("-", idListingParts.Skip(2).ToArray());
			}
			else
			{
				return idListing;
			}
		}
	}
}