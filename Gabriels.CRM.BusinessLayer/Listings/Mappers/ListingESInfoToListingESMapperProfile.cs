using AutoMapper;
using Gabriels.CRM.BussinesLayer.Entities.Listings.ListingsES.Listing;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Listing;
using Gabriels.CRM.DataAccessLayer.Entities.RecordES.Base.Sales.Elements;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Gabriels.CRM.BusinessLayer.Listings.Mappers
{
	public class ListingESInfoToListingESMapperProfile : Profile
	{
		public ListingESInfoToListingESMapperProfile()
		{
			CreateMap<ListingESInfo, ListingES>()
				.ForMember(dst => dst.AddrCity, map => map.ResolveUsing(src => src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].City.Value != null ? src.Addresses[0].City.Value : string.Empty))
				.ForMember(dst => dst.AddrCountry, map => map.ResolveUsing(src => src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].Country.Value != null ? src.Addresses[0].Country.Value : string.Empty))
				.ForMember(dst => dst.AddrDisplay, map => map.ResolveUsing(src => src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].StreetDisplay.Value != null ? src.Addresses[0].StreetDisplay.Value : string.Empty))
				.ForMember(dst => dst.AddrState, map => map.ResolveUsing(src => src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].State.Value != null ? src.Addresses[0].State.Value : string.Empty))
				.ForMember(dst => dst.AddrStateAbbr, map => map.ResolveUsing(src => src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].StateAbbreviation != null ? src.Addresses[0].StateAbbreviation : string.Empty))
				.ForMember(dst => dst.AddrZip, map => map.ResolveUsing(src => src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].Zip != null ? src.Addresses[0].Zip : string.Empty))
				.ForMember(dst => dst.Address, map => map.ResolveUsing(src => src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].Street != null ? src.Addresses[0].Street : string.Empty))
				.ForMember(dst => dst.AddressDisplay,
					map => map.ResolveUsing(src =>
					{
						var addr = src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].Street != null
									? src.Addresses[0].Street
									: src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].StreetDisplay.Value != null
										? src.Addresses[0].StreetDisplay.Value
										: string.Empty;
						addr = string.Format("{0} {1}", addr, src.BuildingOrCommunity != null && src.BuildingOrCommunity.UnitId != null ? ", apt." + src.BuildingOrCommunity.UnitId : "");
						var parts = new List<string> { addr };
						if (src.Addresses != null && src.Addresses.Length > 0)
						{
							parts.AddRange(new List<string> { src.Addresses[0].City.Value, src.Addresses[0].StateAbbreviation, src.Addresses[0].Zip });
						}
						return string.Join(", ", parts.Where(Part => !string.IsNullOrWhiteSpace(Part)).Distinct().ToArray());
					}))
				.ForMember(dst => dst.AddressFormatted,
					map => map.ResolveUsing(src =>
					{
						return src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].Street != null
									? src.Addresses[0].Street.Replace("#", "")
									: src.Addresses != null && src.Addresses.Length > 0 && src.Addresses[0].StreetDisplay.Value != null
										? src.Addresses[0].StreetDisplay.Value.Replace("#", "")
										: string.Empty;
					}))
				.ForMember(dst => dst.AdvertiserName, map => map.ResolveUsing(src => src.Advertiser != null && !string.IsNullOrEmpty(src.Advertiser.Name) ? src.Advertiser.Name : string.Empty))
				.ForMember(dst => dst.AgentDirectoryEmail, map => map.ResolveUsing(src => src.Agents != null && src.Agents.Length > 0 && src.Agents[0].Contact != null ? src.Agents[0].Contact.Email : string.Empty))
				.ForMember(dst => dst.AgentDirectoryEmails,
					map => map.ResolveUsing(src =>
					{
						if (src.Agents != null && src.Agents.Length > 0)
						{
							return string.Join("^", src.Agents.Where(agent => agent.Contact != null && !string.IsNullOrEmpty(agent.Contact.Email)).Select(ag => ag.Contact.Email));
						}
						return null;
					}))
				.ForMember(dst => dst.AgentDirectoryName, map => map.ResolveUsing(src => src.Agents != null && src.Agents.Length > 0 && src.Agents[0].Name != null ? src.Agents[0].Name : string.Empty))
				.ForMember(dst => dst.AgentDirectoryNames,
					map => map.ResolveUsing(src =>
					{
						if (src.Agents != null && src.Agents.Length > 0)
						{
							return string.Join("^", src.Agents.Where(agent => !string.IsNullOrEmpty(agent.Name)).Select(ag => ag.Name));
						}
						return string.Empty;
					}))
				.ForMember(dst => dst.BathsFull, map => map.ResolveUsing(src => src.Features != null && src.Features.Baths != null ? src.Features.Baths.Full.ToString() : string.Empty))
				.ForMember(dst => dst.BathsPartial, map => map.ResolveUsing(src => src.Features != null && src.Features.Baths != null ? src.Features.Baths.Partial.ToString() : string.Empty))
				.ForMember(dst => dst.BathsCombined,
					map => map.ResolveUsing(src =>
					{
						string bf = "0";
						string bp = ".0";
						if (src.Features != null && src.Features.Baths != null)
						{
							bf = src.Features.Baths.Full.ToString();
							if (src.Features.Baths.Partial > 0)
							{
								bp = ".5";
							}
						}
						return bf + bp;
					}))
				.ForMember(dst => dst.Bedroom, map => map.ResolveUsing(src => src.Features != null ? src.Features.Bedrooms.ToString() : string.Empty))
				.ForMember(dst => dst.BuiltYear, map => map.ResolveUsing(src => src.Features != null ? src.Features.BuiltYear.ToString() : string.Empty))

				// ????
				.ForMember(dst => dst.Category, map => map.ResolveUsing(src => string.Empty))

				.ForMember(dst => dst.Channel, map => map.ResolveUsing(src => src.Meta != null && !string.IsNullOrEmpty(src.Meta.Type) && src.Meta.Type != "Sold" 
																				? src.Meta.Type == "Rented" 
																					? "Rentals" 
																					: src.Meta.Type 
																				: string.Empty))
				.ForMember(dst => dst.CodeMarketStatus,
					map => map.ResolveUsing(src =>
					{
						if (src.Meta != null)
							switch (src.Meta.MarketStatus)
							{
								case "Available": return 1;
								case "Contract Pending": return 2;
								case "Sold": return 4;
								case "Back on Market": return 8;
								case "Under Contract": return 16;
								case "Rented": return 32;
							}

						return 0;
					}))
				.ForMember(dst => dst.CommentsAlternative, map => map.ResolveUsing(src => src.Description != null && src.Description.Details != null && src.Description.Details.Alternative.Value != null ? src.Description.Details.Alternative.Value : string.Empty))

				// ????
				.ForMember(dst => dst.CommentsAlternativeShort, map => map.ResolveUsing(src => string.Empty))

				.ForMember(dst => dst.CommentsLong, map => map.ResolveUsing(src => src.Description != null && src.Description.Details != null && src.Description.Details.Full.Value != null ? src.Description.Details.Full.Value : string.Empty))
				.ForMember(dst => dst.CommentsShort, map => map.ResolveUsing(src => src.Description != null && src.Description.Details != null && src.Description.Details.Excerpt.Value != null ? src.Description.Details.Excerpt.Value : string.Empty))

				.ForMember(dst => dst.ContactEmails,
					map => map.ResolveUsing(src =>
					{
						if (src.Agents != null && src.Agents.Length > 0)
						{
							return string.Join("^", src.Agents.Where(agent => agent.Contact != null && !string.IsNullOrEmpty(agent.Contact.Email)).Select(ag => ag.Contact.Email));
						}
						return null;
					}))
				.ForMember(dst => dst.ContactNames,
					map => map.ResolveUsing(src =>
					{
						if (src.Agents != null && src.Agents.Length > 0)
						{
							return string.Join("^", src.Agents.Where(agent => !string.IsNullOrEmpty(agent.Name)).Select(ag => ag.Name));
						}
						return null;
					}))
				.ForMember(dst => dst.ContactPhonePrimaries, map =>
					map.ResolveUsing(src =>
					{
						if (src.Agents != null && src.Agents.Length > 0)
						{
							foreach (var agent in src.Agents)
							{
								if (agent.Contact != null && agent.Contact.Phones != null && agent.Contact.Phones.Length > 0)
								{
									var agentWithPhones = agent.Contact.Phones.Where(p => !string.IsNullOrEmpty(p.Number));
									if (agentWithPhones.Any())
										return string.Join("^", agentWithPhones.Select(p => p.Number));
								}
							}
						}
						return null;
					}))
				.ForMember(dst => dst.ContactPhotos,
					map => map.ResolveUsing(src =>
					{
						if (src.Agents != null && src.Agents.Length > 0)
						{
							return string.Join("^", src.Agents.Where(agent => !string.IsNullOrEmpty(agent.Photo)).Select(ag => ag.Photo));
						}
						return null;
					}))
				.ForMember(dst => dst.DateAdded, map => map.ResolveUsing(src => src.Meta != null && src.Meta.Date != null && src.Meta.Date.Added != null ? src.Meta.Date.Added : DateTime.MinValue))
				.ForMember(dst => dst.DateLastUpdated, map => map.ResolveUsing(src => src.Meta != null && src.Meta.Date != null && src.Meta.Date.LastUpdated != null ? src.Meta.Date.LastUpdated : DateTime.MinValue))
				.ForMember(dst => dst.DaysOnMarket,
					map => map.ResolveUsing(src =>
					{
						if (src.Meta != null && src.Meta.Date != null && src.Meta.Date.Added != null)
						{
							var today = DateTime.Today;
							if (src.Meta.Date.Added <= today)
							{
								return ((TimeSpan)(today - src.Meta.Date.Added)).Days + 1;
							}
						}

						return 0;
					}))
				.ForMember(dst => dst.DecodeListingDescriptionType, map => map.ResolveUsing(src => src.Features != null && src.Features.DescriptionTypes != null && src.Features.DescriptionTypes.Length > 0 ? src.Features.DescriptionTypes[0] : string.Empty))
				.ForMember(dst => dst.DecodeMarketStatus, map => map.ResolveUsing(src => src.Meta != null && src.Meta.MarketStatus != null ? src.Meta.MarketStatus : string.Empty))
				.ForMember(dst => dst.DecodeParking,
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
				.ForMember(dst => dst.IdAccount,
					map => map.ResolveUsing(src =>
					{
						var accountItems = !string.IsNullOrEmpty(src.Account) ? src.Account.Split('/') : new string[] { };
						int idAccount = 0;
						if (accountItems.Length > 2 && int.TryParse(accountItems[2], out idAccount))
						{
							return idAccount;
						}
						return 0;
					}))
				.ForMember(dst => dst.IdAccountGroup,
					map => map.ResolveUsing(src =>
					{
						var accountItems = !string.IsNullOrEmpty(src.Account) ? src.Account.Split('/') : new string[] { };
						int idAccountGroup = 0;
						if (accountItems.Length > 0 && int.TryParse(accountItems[0], out idAccountGroup))
						{
							return idAccountGroup;
						}
						return 0;
					}))

				.ForMember(dst => dst.IdActiveListing,
					map => map.ResolveUsing(src =>
					{
						var accountItems = !string.IsNullOrEmpty(src.Account) ? src.Account.Split('/') : new string[] { };
						if (src.Meta != null && src.Meta.IdWeb != null && accountItems.Length > 2)
						{
							return string.Format("{0}-l-{1}-{2}", accountItems[1], accountItems[2], src.Meta.IdWeb);
						}
						return string.Empty;
					}))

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
				.ForMember(dst => dst.IdListing, map => map.ResolveUsing(src => !string.IsNullOrEmpty(src._Id) ? src._Id : string.Empty))
				//map => map.ResolveUsing(src =>
				//{
				//	var accountItems = !string.IsNullOrEmpty(src.Account) ? src.Account.Split('/') : new string[] { };
				//	if (src.Meta != null && src.Meta.IdWeb != null && accountItems.Length > 2)
				//	{
				//		return string.Format("{0}-l-{1}-{2}", accountItems[1], accountItems[2], src.Meta.IdWeb);
				//	}
				//	return string.Empty;
				//}))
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
