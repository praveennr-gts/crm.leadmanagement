using AutoMapper;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Agent;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Sales.Elements;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Gabriels.CRM.BusinessLayer.Entities.Agents;

namespace Gabriels.CRM.BusinessLayer.Listings.Mappers
{
	public class AgentESInfoToAgentESMapperProfile : Profile
	{
		public AgentESInfoToAgentESMapperProfile()
		{
			CreateMap<AgentESInfo, AgentES>()
				.ForMember(dst => dst.AddrCity, map => map.ResolveUsing(src => src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].City.Value != null ? src.Addresses[0].City.Value : string.Empty))
				.ForMember(dst => dst.AddrCountry, map => map.ResolveUsing(src => src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].Country.Value != null ? src.Addresses[0].Country.Value : string.Empty))			
				.ForMember(dst => dst.AddrState, map => map.ResolveUsing(src => src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].State.Value != null ? src.Addresses[0].State.Value : string.Empty))
				.ForMember(dst => dst.AddrZip, map => map.ResolveUsing(src => src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].Zip != null ? src.Addresses[0].Zip : string.Empty))
				.ForMember(dst => dst.Agent1Address1, map => map.ResolveUsing(src => src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].StreetDisplay.Value != null ? src.Addresses[0].StreetDisplay.Value : string.Empty))
				.ForMember(dst => dst.Agent1Name, map => map.ResolveUsing(src => src.Meta != null && string.IsNullOrEmpty(src.Meta.Name) ? src.Meta.Name : string.Empty))
				.ForMember(dst => dst.Agent1NameLast, map => map.ResolveUsing(src => src.Meta != null && string.IsNullOrEmpty(src.Meta.LastName) ? src.Meta.LastName : string.Empty))
				.ForMember(dst => dst.AgentPhonePrimary,
					map => map.ResolveUsing(src =>
					{
						if (src.Meta != null && src.Meta.Contact != null && src.Meta.Contact.Phones != null && src.Meta.Contact.Phones.Any(p => p.Type == PhoneType.Primary))
						{
							return src.Meta.Contact.Phones.First(p => p.Type == PhoneType.Primary).Number;
						}
						return string.Empty;
					}))
				.ForMember(dst => dst.AgentTitle, map => map.ResolveUsing(src => src.Description != null && string.IsNullOrEmpty(src.Description.Title) ? src.Description.Title : string.Empty))
				.ForMember(dst => dst.PrimaryAgentProfile, map => map.ResolveUsing(src => src.Description != null && src.Description.Details != null && string.IsNullOrEmpty(src.Description.Details.Full.Value) ? src.Description.Details.Full.Value : string.Empty))
				.ForMember(dst => dst.PrimaryContactEmail, map => map.ResolveUsing(src => src.Meta != null && src.Meta.Contact != null && !string.IsNullOrEmpty(src.Meta.Contact.Email) ? src.Meta.Contact.Email: string.Empty))
					

				f => f.Description.Details.Full,
													f => f.Description.Title,

													f => f.Media.Photo,

													f => f.Meta.Contact,
													f => f.Meta.LastName,
													f => f.Meta.Name
					map => map.ResolveUsing(src =>
					{
						if (src.Features != null && src.Features.ParkingTypes != null && src.Features.ParkingTypes.Length > 0)
						{
							return string.Join("^", src.Features.ParkingTypes);
						}
						return string.Empty;
					}))
				.ForMember(dst => dst.DecodePropertyType, map => map.ResolveUsing(src => src.Features != null && src.Features.PropertyType != null ? src.Features.PropertyType : string.Empty))

				// ????
				.ForMember(dst => dst.DripMarketingCampaigns, map => map.ResolveUsing(src => new string[] { }))
				// ????
				.ForMember(dst => dst.ExpirationDate, map => map.ResolveUsing(src => string.Empty))

				.ForMember(dst => dst.Expired,
					map => map.ResolveUsing(src =>
					{
						DateTime sevenDaysAgo = DateTime.Now.AddDays(-7);
						if (src.Meta != null && src.Meta.Date != null && src.Meta.Date.LastUpdated != null)
						{
							return src.Meta.Date.LastUpdated <= sevenDaysAgo;
						}
						return false;
					}))
				.ForMember(dst => dst.Floorplans, map =>
					map.ResolveUsing(src =>
					{
						var floorplans = new List<KeyValuePair<int, string>>();
						if (src.Media != null && src.Media.Floorplans != null && src.Media.Floorplans.Length > 0)
						{
							floorplans.AddRange(src.Media.Floorplans.Where(f => !string.IsNullOrEmpty(f.Url)).Select((t, j) => new KeyValuePair<int, string>(j + 1, t.Url)));
						}

						return floorplans;
					}))
				.ForMember(dst => dst.GeoLatLng, map => map.ResolveUsing(src => src.Location != null && src.Location.Length > 0 ? string.Format("{0},{1}", src.Location[1], src.Location[0]) : string.Empty))
				.ForMember(dst => dst.IdActiveListing, map => map.ResolveUsing(src => !string.IsNullOrEmpty(src.Id) ? src.Id : string.Empty))
				.ForMember(dst => dst.IdAgents,
					map => map.ResolveUsing(src =>
					{
						if (src.Agents != null && src.Agents.Length > 0)
						{
							return string.Join("^", src.Agents.Where(agent => !string.IsNullOrEmpty(agent.Id)).Select(ag => ag.Id));
						}
						return string.Empty;
					}))
				.ForMember(dst => dst.IdBroker, map => map.ResolveUsing(src => src.Broker != null && src.Broker.Id != null ? src.Broker.Id : string.Empty))
				.ForMember(dst => dst.IdClient, map => map.ResolveUsing(src => src.IdClient))
				.ForMember(dst => dst.IdListing, map => map.ResolveUsing(src => !string.IsNullOrEmpty(src.Id) ? src.Id : string.Empty))
				.ForMember(dst => dst.IdMLS, map => map.ResolveUsing(src => src.Meta != null && src.Meta.IdMLS != null ? src.Meta.IdMLS : string.Empty))
				.ForMember(dst => dst.IdWeb, map => map.ResolveUsing(src => src.Meta != null && src.Meta.IdWeb != null ? src.Meta.IdWeb : string.Empty))
				.ForMember(dst => dst.Inclusions,
					map => map.ResolveUsing(src =>
						src.Features != null && src.Features.PopularFeatures != null && src.Features.PopularFeatures.Length > 0
							? string.Join(",", src.Features.PopularFeatures)
							: string.Empty))
				.ForMember(dst => dst.IsBrokerListing,
					map => map.ResolveUsing(src => src.Meta != null && src.Meta.DataSourceType != null && src.Meta.DataSourceType == "Broker Listings" ? true: false))
				.ForMember(dst => dst.LotSizeDisplay,
					map => map.ResolveUsing(src =>
						src.Size != null && src.Size.Lot != null && src.Size.Lot.Imperial != null && src.Size.Lot.Imperial.Display != null
							? src.Size.Lot.Imperial.Display
							: string.Empty))
				.ForMember(dst => dst.MonthlyCCMaintenance,
					map => map.ResolveUsing(src =>
						src.Price != null && src.Price.Maintenance != null && src.Price.Maintenance.Monthly != null && src.Price.Maintenance.Monthly.Value != null
							? src.Price.Maintenance.Monthly.Value
							: string.Empty))
				.ForMember(dst => dst.MonthlyCCMaintenanceUnformatted,
					map => map.ResolveUsing(src =>
						src.Price != null && src.Price.Maintenance != null && src.Price.Maintenance.Monthly != null && src.Price.Maintenance.Monthly.Value != null
							? Convert.ToDouble(src.Price.Maintenance.Monthly.Value)
							: 0))
				.ForMember(dst => dst.NameCountryISO3, map => map.ResolveUsing(src => src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].CountryISO3 != null ? src.Addresses[0].CountryISO3 : string.Empty))
				.ForMember(dst => dst.Neighborhood,
					map => map.ResolveUsing(src =>
					{
						if (src.Addresses != null && src.Addresses.Length > 0)
						{
							return string.Join(",", src.Addresses.Where(adr => !string.IsNullOrEmpty(adr.Neighborhood.Value)).Select(n => n.Neighborhood.Value));
						}

						return string.Empty;
					}))
				.ForMember(dst => dst.OpenHouse, map => map.ResolveUsing(src => new string[] { }))
				.ForMember(dst => dst.OpenHouseDate, map => map.ResolveUsing(src => string.Empty))
				.ForMember(dst => dst.OpenHouseDate2, map => map.ResolveUsing(src => string.Empty))
				.ForMember(dst => dst.OpenHouseDate3, map => map.ResolveUsing(src => string.Empty))
				.ForMember(dst => dst.OpenHouseDate4, map => map.ResolveUsing(src => string.Empty))
				.ForMember(dst => dst.OpenHouseTime, map => map.ResolveUsing(src => string.Empty))
				.ForMember(dst => dst.OpenHouseTime2, map => map.ResolveUsing(src => string.Empty))
				.ForMember(dst => dst.OpenHouseTime3, map => map.ResolveUsing(src => string.Empty))
				.ForMember(dst => dst.OpenHouseTime4, map => map.ResolveUsing(src => string.Empty))
				.ForMember(dst => dst.OpenHousesFrom,
					map => map.ResolveUsing(src =>
					{
						if (src.OpenHouses != null && src.OpenHouses.Length > 0)
						{
							return src.OpenHouses.Where(oh => oh.From != null).Select(o => o.From.LocalDateTime);
						}

						return null;
					}))
				.ForMember(dst => dst.OpenHousesTo,
					map => map.ResolveUsing(src =>
					{
						if (src.OpenHouses != null && src.OpenHouses.Length > 0)
						{
							return src.OpenHouses.Where(oh => oh.To != null).Select(o => o.To.LocalDateTime);
						}

						return null;
					}))
				.ForMember(dst => dst.Photos, map =>
					map.ResolveUsing(src =>
					{
						var photos = new List<KeyValuePair<int, string>>();
						if (src.Media != null && src.Media.Photos != null && src.Media.Photos.Length > 0)
						{
							photos.AddRange(src.Media.Photos.Where(p => !string.IsNullOrEmpty(p.Url)).Select((t, j) => new KeyValuePair<int, string>(j + 1, t.Url)));
						}

						return photos;
					}))
				.ForMember(dst => dst.PhotosUrlEncoded, map =>
					map.ResolveUsing(src =>
					{
						var photos = new List<KeyValuePair<int, string>>();
						if (src.Media != null && src.Media.Photos != null && src.Media.Photos.Length > 0)
						{
							photos.AddRange(src.Media.Photos.Where(p => !string.IsNullOrEmpty(p.Url)).Select((t, j) => new KeyValuePair<int, string>(j + 1, HttpUtility.UrlEncode(t.Url))));
						}

						return photos;
					}))
				.ForMember(dst => dst.PostedDaysAgo, map =>
					map.ResolveUsing(src =>
					{
						var daysOnMarket = -1;
						if (src.Meta != null && src.Meta.Date != null && src.Meta.Date.Added != null)
						{
							var today = DateTime.Today;
							if (src.Meta.Date.Added <= today)
							{
								daysOnMarket = ((TimeSpan)(today - src.Meta.Date.Added)).Days + 1;
							}
						}

						switch (daysOnMarket)
						{
							case -1:
								return "";
							case 0:
								return "Today";
							case 1:
								return "Yesterday";
							default:
								return string.Format("{0} days ago", daysOnMarket);
						}
					}))				
				.ForMember(dst => dst.Price, map =>
					map.ResolveUsing(src =>
					{
						if (src.Price != null && !string.IsNullOrEmpty(src.Price.Display))
						{
							return src.Price.Display;
						}

						return string.Empty;
					}))
				.ForMember(dst => dst.PriceLocal, map =>
					map.ResolveUsing(src =>
					{
						double price = 0;
						if (src.Price != null && !string.IsNullOrEmpty(src.Price.Local) && double.TryParse(src.Price.Local, out price))
						{
							return price;
						}

						return 0;
					}))
				.ForMember(dst => dst.PriceLocalCurrency, map =>
					map.ResolveUsing(src =>
					{
						if (src.Price != null && !string.IsNullOrEmpty(src.Price.LocalCurrency))
						{
							return src.Price.LocalCurrency;
						}

						return "USD";
					}))
				.ForMember(dst => dst.PriceUnformatted, map =>
					map.ResolveUsing(src =>
					{
						double price = 0;
						if (src.Price != null && !string.IsNullOrEmpty(src.Price.Value) && double.TryParse(src.Price.Value, out price))
						{
							return price;
						}

						return 0;
					}))
				.ForMember(dst => dst.PrimaryContactEmail, map =>
					map.ResolveUsing(src =>
					{
						if (src.Agents != null && src.Agents.Length > 0)
						{
							foreach (var agent in src.Agents)
							{
								if (agent.Contact != null && !string.IsNullOrEmpty(agent.Contact.Email))
								{
									return agent.Contact.Email;
								}
							}
						}
						return null;
					}))
				.ForMember(dst => dst.PrimaryContactName, map =>
					map.ResolveUsing(src =>
					{
						if (src.Agents != null && src.Agents.Length > 0)
						{
							var agent = src.Agents.Where(a => !string.IsNullOrEmpty(a.Name));
							if (agent.Any())
								return agent.First().Name;
						}
						return null;
					}))
				.ForMember(dst => dst.PrimaryContactPhone, map =>
					map.ResolveUsing(src =>
					{
						if (src.Agents != null && src.Agents.Length > 0)
						{
							foreach (var agent in src.Agents)
							{
								if (agent.Contact != null && agent.Contact.Phones != null && agent.Contact.Phones.Length > 0)
								{
									var agentWithPhone = agent.Contact.Phones.Where(p => p.Type == PhoneType.Primary && !string.IsNullOrEmpty(p.Number));
									if (agentWithPhone.Any())
										return agentWithPhone.First().Number;
								}
							}
						}
						return null;
					}))
				.ForMember(dst => dst.PrimaryContactPhoto, map =>
					map.ResolveUsing(src =>
					{
						if (src.Agents != null && src.Agents.Length > 0)
						{
							var agent = src.Agents.Where(a => !string.IsNullOrEmpty(a.Photo));
							if (agent.Any())
								return agent.First().Photo;
						}
						return null;
					}))
				.ForMember(dst => dst.PropertyThumbnail, map =>
					map.ResolveUsing(src =>
					{
						if (src.Media != null && !string.IsNullOrEmpty(src.Media.Thumbnail))
						{
							return src.Media.Thumbnail;
						}

						return string.Empty;
					}))
				.ForMember(dst => dst.PropertyThumbnailEncoded, map =>
					map.ResolveUsing(src =>
					{
						if (src.Media != null && !string.IsNullOrEmpty(src.Media.Thumbnail))
						{
							return HttpUtility.UrlEncode(src.Media.Thumbnail);
						}

						return string.Empty;
					}))
				.ForMember(dst => dst.PropertyWebsiteURL, map =>
					map.ResolveUsing(src =>
					{
						if (src.Meta != null && !string.IsNullOrEmpty(src.Meta.Website))
						{
							return src.Meta.Website;
						}

						return string.Empty;
					}))
				.ForMember(dst => dst.RealEstateTaxAnnual, map =>
					map.ResolveUsing(src =>
					{
						double annualTax = 0;
						if (src.Price != null && src.Price.Tax != null && src.Price.Tax.Annual != null && !string.IsNullOrEmpty(src.Price.Tax.Annual.Value) && double.TryParse(src.Price.Tax.Annual.Value, out annualTax))
						{
							return string.Format("{0:C}", annualTax);
						}

						return string.Empty;
					}))
				.ForMember(dst => dst.RealEstateTaxAnnualUnformatted, map =>
					map.ResolveUsing(src =>
					{
						double annualTax = 0;
						if (src.Price != null && src.Price.Tax != null && src.Price.Tax.Annual != null && !string.IsNullOrEmpty(src.Price.Tax.Annual.Value) && double.TryParse(src.Price.Tax.Annual.Value, out annualTax))
						{
							return annualTax;
						}

						return 0;
					}))
				.ForMember(dst => dst.RealEstateTaxMonthly, map =>
					map.ResolveUsing(src =>
					{
						double annualTax = 0;
						if (src.Price != null && src.Price.Tax != null && src.Price.Tax.Annual != null && !string.IsNullOrEmpty(src.Price.Tax.Annual.Value) && double.TryParse(src.Price.Tax.Annual.Value, out annualTax))
						{
							return string.Format("{0:C}", annualTax / 12);
						}

						return string.Empty;
					}))
				.ForMember(dst => dst.RealEstateTaxMonthlyUnformatted, map =>
					map.ResolveUsing(src =>
					{
						double annualTax = 0;
						if (src.Price != null && src.Price.Tax != null && src.Price.Tax.Annual != null && !string.IsNullOrEmpty(src.Price.Tax.Annual.Value) && double.TryParse(src.Price.Tax.Annual.Value, out annualTax))
						{
							return annualTax / 12;
						}

						return 0;
					}))
				.ForMember(dst => dst.RecordType, map => map.ResolveUsing(src => src.Meta != null && !string.IsNullOrEmpty(src.Meta.Type) && src.Meta.Type == "Sold" ? "R" :"L"))
				.ForMember(dst => dst.SeoURL, map => map.ResolveUsing(src => src.Meta != null && !string.IsNullOrEmpty(src.Meta.Website) ? src.Meta.Website : string.Empty))
				.ForMember(dst => dst.SqFeetInteriorDisplay,
					map => map.ResolveUsing(src =>
						src.Size != null && src.Size.Interior != null && src.Size.Interior.Imperial != null && src.Size.Interior.Imperial.Display != null
							? src.Size.Interior.Imperial.Display
							: string.Empty))
				.ForMember(dst => dst.Subdivision, map => map.ResolveUsing(src => src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].Subdivision.Value != null ? src.Addresses[0].Subdivision.Value : string.Empty))
				.ForMember(dst => dst.VideoTour, map => map.ResolveUsing(src => src.Media != null && !string.IsNullOrEmpty(src.Media.VideoTour) ? src.Media.VideoTour : string.Empty))
				.ForMember(dst => dst.VirtualTour, map => map.ResolveUsing(src => src.Media != null && !string.IsNullOrEmpty(src.Media.VirtualTour) ? src.Media.VirtualTour : string.Empty));
		}
	}
}
