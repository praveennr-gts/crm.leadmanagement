using Castle.Core.Internal;
using Gabriels.CRM.Common.Constants;
using Gabriels.CRM.DataAccessLayer.Contacts.Search;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Gabriels.CRM.DataAccessLayer.Contacts.Metas
{
	class ContactSearchFilterProvider : IContactSearchFilterProvider
	{
		private readonly ICompanyLeadFlagProvider _companyLeadFlagProvider;
		private readonly IContactsFieldSuffixProvider _fieldSuffixProvider;

		public ContactSearchFilterProvider(ICompanyLeadFlagProvider companyLeadFlagProvider, IContactsFieldSuffixProvider fieldSuffixProvider)
		{
			_companyLeadFlagProvider = companyLeadFlagProvider;
			_fieldSuffixProvider = fieldSuffixProvider;
		}

		public QueryContainer GetAccountFilter(int idAccountGroup, int idAccount)
		{
			var result = new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.IdAccountGroup).Value(idAccountGroup));
			if (idAccount != 0)
			{
				return result && new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.IdAccount).Value(idAccount));
			}

			return result;
		}

		public QueryContainer GetIdAccountGroupFilter(int idAccountGroup)
		{
			return new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.IdAccountGroup).Value(idAccountGroup));
		}

		public QueryContainer GetIdAccountFilter(int idAccount)
		{
			return new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.IdAccount).Value(idAccount));
		}

		public QueryContainer GetRequiredAgentFilter(string idAgent)
		{
			return !string.IsNullOrEmpty(idAgent)
									? new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.IdAgent).Value(idAgent))
									: new QueryContainerDescriptor<ContactESInfo>().Exists(exists => exists.Field(field => field.IdAgent));
		}

		public QueryContainer GetRequiredOtherAgentFilter(string idAgent)
		{

			QueryContainer requiredAgentFilter = new QueryContainerDescriptor<ContactESInfo>().Exists(exists => exists.Field(field => field.IdAgent));

			var otherAgentFilter = string.IsNullOrEmpty(idAgent)
									? null
									: !new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.IdAgent).Value(idAgent));

			return requiredAgentFilter && otherAgentFilter;
		}

		public QueryContainer GetAgentFilter(string idAgent)
		{
			if (string.IsNullOrEmpty(idAgent)) return null;

			return GetAgentFilter(new[] { idAgent });
		}

		public QueryContainer GetAgentFilter(IEnumerable<string> idAgents)
		{
			if (idAgents == null || !idAgents.Any()) return null;

			return new QueryContainerDescriptor<ContactESInfo>().Terms(term => term.Field(field => field.IdAgent).Terms(idAgents));
		}

		public QueryContainer GetAgentFilter(int? idAppUserAgent, string idAgent, bool allowAccessAgentContacts, bool allowAccessBrokerContacts, IEnumerable<ContactTagInfo> sharedContactTagInfoCollection, bool enableAgentContactGroup)
		{
			QueryContainer result = null;

			var agentFilter = !string.IsNullOrEmpty(idAgent)
									? new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.IdAgent).Value(idAgent))
									: !new QueryContainerDescriptor<ContactESInfo>().Exists(exists => exists.Field(field => field.IdAgent));

			if (!allowAccessAgentContacts && idAgent == null && allowAccessAgentContacts)
			{
				return result;
			}

			if (!allowAccessBrokerContacts)
			{
				var sharedFilter = new QueryContainerDescriptor<ContactESInfo>().Terms(term => term.Field(field => field.Tags)
																								   .Terms(sharedContactTagInfoCollection.ToList().ConvertAll(item => item.Key)));
				if (idAgent == null)
				{
					if (!allowAccessAgentContacts)
					{
						result = sharedFilter || new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.Lead.Flag)
																												.Value(_companyLeadFlagProvider.Value));
					}
				}
				else
				{
					result = sharedFilter || agentFilter;
				}

				if (idAppUserAgent.HasValue)
				{
					var consultantFilter = new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.IdAppUserConsultant)
																										  .Value(idAppUserAgent.Value));
					result = result || consultantFilter;
				}
			}

			if (!enableAgentContactGroup && idAgent != null)
			{
				result = result && agentFilter;
			}

			return result;
		}

		public QueryContainer GetSecondaryOwnerFilter(int idAccountGroup, int idAccount, string idAgent)
		{
			var result = new QueryContainerDescriptor<ContactESInfo>().Nested(
							nested => nested.Path(path => path.SecondaryOwners)
											.Query(query => query.Term(term => term.Field(field => field.SecondaryOwners.First().IdAccountGroup)
																				   .Value(idAccountGroup))));
			if (idAccount != 0)
			{
				result = result && new QueryContainerDescriptor<ContactESInfo>().Nested(
								nested => nested.Path(path => path.SecondaryOwners)
												.Query(query => query.Term(term => term.Field(field => field.SecondaryOwners.First().IdAccount)
																					   .Value(idAccount))));
			}

			if (!string.IsNullOrEmpty(idAgent))
			{
				result = result && new QueryContainerDescriptor<ContactESInfo>().Nested(
								nested => nested.Path(path => path.SecondaryOwners)
												.Query(query => query.Term(term => term.Field(field => field.SecondaryOwners.First().IdAgent)
																					   .Value(idAgent))));
			}

			return result;
		}


		public QueryContainer GetIdContactsFilter(IEnumerable<int> idContacts)
		{
			if (!idContacts.IsNullOrEmpty())
			{
				return new QueryContainerDescriptor<ContactESInfo>().Terms(term => term.Field(field => field.Id).Terms(idContacts));
			}

			return null;
		}

		public QueryContainer GetSearchTermFilter(string searchTerm)
		{
			if (!string.IsNullOrEmpty(searchTerm))
			{


				var searchTermQuery = new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.FirstName).Value(searchTerm))
						|| new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.LastName).Value(searchTerm))
						|| (new QueryContainerDescriptor<ContactESInfo>().Nested(
							nested =>
								nested.Path(path => path.Emails)
									  .Query(query => query.Term(term => term.Field(field => field.Emails.First().IsPrimary).Value(true))))
								&& new QueryContainerDescriptor<ContactESInfo>().Nested(
									nested =>
										nested.Path(path => path.Emails)
											  .Query(query => query.Term(term => term.Field(field => field.Emails.First().Email).Value(searchTerm)))))
						|| (new QueryContainerDescriptor<ContactESInfo>().Nested(
							nested =>
								nested.Path(path => path.Phones)
									  .Query(query => query.Term(term => term.Field(field => field.Phones.First().IsPrimary).Value(true))))
								&& new QueryContainerDescriptor<ContactESInfo>().Nested(
									nested =>
										nested.Path(path => path.Phones)
											  .Query(query => query.Term(term => term.Field(field => field.Phones.First().Phone).Value(searchTerm)))))
						|| (new QueryContainerDescriptor<ContactESInfo>().Nested(
							nested =>
								nested.Path(path => path.Addresses))
								&& new QueryContainerDescriptor<ContactESInfo>().Nested(
									nested =>
										nested.Path(path => path.Addresses)
											  .Query(query => query.Term(term => term.Field(field => field.Addresses.First().Address1).Value(searchTerm)))));

				int id;
				if (int.TryParse(searchTerm, out id))
					searchTermQuery = new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.Id).Value(searchTerm)) || searchTermQuery;

				return searchTermQuery;
			}

			return null;
		}

		public QueryContainer GetTagsFilter(IEnumerable<string> tags)
		{
			if (!tags.IsNullOrEmpty())
			{
				if (!string.Equals(tags.First(), "-1"))
				{
					return new QueryContainerDescriptor<ContactESInfo>().Terms(term => term.Field(field => field.Tags).Terms(tags));
				}

				return !new QueryContainerDescriptor<ContactESInfo>().Exists(exists => exists.Field(field => field.Tags));
			}

			return null;
		}

		public QueryContainer GetContactsTypesFilter(IEnumerable<string> contactTypes, bool exclude = false)
		{
			if (!contactTypes.IsNullOrEmpty())
			{
				if (!exclude)
				{
					return new QueryContainerDescriptor<ContactESInfo>().Terms(term => term.Field(field => field.Types).Terms(contactTypes));
				}
				return new QueryContainerDescriptor<ContactESInfo>().Bool(b => b.MustNot(query => query.Terms(term => term.Field(field => field.Types).Terms(contactTypes))));
			}

			return null;
		}

		public QueryContainer GetLeadStatusesFilter(IEnumerable<string> leadStatuses)
		{
			if (!leadStatuses.IsNullOrEmpty())
			{
				return
					new QueryContainerDescriptor<ContactESInfo>().Terms(term => term.Field(field => field.Lead.Status).Terms(leadStatuses));
			}

			return null;
		}

		public QueryContainer GetLeadTypesFilter(IEnumerable<string> leadTypes)
		{
			if (!leadTypes.IsNullOrEmpty())
			{
				return
					new QueryContainerDescriptor<ContactESInfo>().Terms(term => term.Field(field => field.Lead.Type).Terms(leadTypes));
			}

			return null;
		}

		public QueryContainer GetLeadFlagFilter(string leadFlag)
		{
			if (!string.IsNullOrEmpty(leadFlag))
			{
				return
					new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.Lead.Flag).Value(leadFlag));
			}

			return null;
		}

		public QueryContainer GetConsultantFilter(int? idAppUserConsultant, string secondaryOwnerAssignmentType)
		{

			if (idAppUserConsultant.HasValue)
			{
				if (!string.IsNullOrEmpty(secondaryOwnerAssignmentType))
					return new QueryContainerDescriptor<ContactESInfo>().Nested(
							nested => nested.Path(path => path.SecondaryOwners)
											.Query(query => query.Term(term => term.Field(field => field.SecondaryOwners.First().AssignmentType)
																				   .Value(secondaryOwnerAssignmentType))))
						&& new QueryContainerDescriptor<ContactESInfo>().Nested(
							nested => nested.Path(path => path.SecondaryOwners)
											.Query(query => query.Term(term => term.Field(field => field.SecondaryOwners.First().IdAppUser)
																				   .Value(idAppUserConsultant))));
				else
					return
						new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.IdAppUserConsultant).Value(idAppUserConsultant.Value));
			}

			return null;


		}

		public QueryContainer GetDateAssignedFilter(DateTime startAssignedServerDate, DateTime endAssignedServerDate)
		{
			return new QueryContainerDescriptor<ContactESInfo>()
				.Nested(n => n
					.Path(p => p.Date)
						.Query(q => q
							.DateRange(dr => dr
								.Field(field => field.Date.DateAssigned)
								.GreaterThanOrEquals(startAssignedServerDate.ToString(DateTimeFormats.ESDateFormatString))
								.LessThanOrEquals(endAssignedServerDate.ToString(DateTimeFormats.ESDateFormatString))
							)
						)
					);
		}

		public QueryContainer GetLastActiveDateFilter(DateTime? startLastActiveDate, DateTime endLastActiveDate)
		{
			return
				startLastActiveDate != null
					? new QueryContainerDescriptor<ContactESInfo>()
					.Nested(n => n
						.Path(p => p.Date)
							.Query(q => q
								.DateRange(dr => dr
									.Field(field => field.Date.LastActive)
									.GreaterThanOrEquals(((DateTime)startLastActiveDate).ToString(DateTimeFormats.ESDateFormatString))
									.LessThanOrEquals(endLastActiveDate.ToString(DateTimeFormats.ESDateFormatString))
								)
							)
						)
					: new QueryContainerDescriptor<ContactESInfo>()
					.Nested(n => n
						.Path(p => p.Date)
							.Query(q => q
								.DateRange(dr => dr
									.Field(field => field.Date.LastActive)
									.LessThanOrEquals(endLastActiveDate.ToString(DateTimeFormats.ESDateFormatString))
								)
							)
						);
		}

		public QueryContainer GetDateCreatedFilter(DateTime? startDate, DateTime endDate)
		{
			return
				startDate != null
					? new QueryContainerDescriptor<ContactESInfo>()
					.Nested(n => n
						.Path(p => p.Date)
							.Query(q => q
								.DateRange(dr => dr
									.Field(field => field.Date.DateCreated)
									.GreaterThanOrEquals(((DateTime)startDate).ToString(DateTimeFormats.ESDateFormatString))
									.LessThanOrEquals(endDate.ToString(DateTimeFormats.ESDateFormatString))
								)
							)
						)
					: new QueryContainerDescriptor<ContactESInfo>()
					.Nested(n => n
						.Path(p => p.Date)
							.Query(q => q
								.DateRange(dr => dr
									.Field(field => field.Date.DateCreated)
									.LessThanOrEquals(endDate.ToString(DateTimeFormats.ESDateFormatString))
								)
							)
						);
		}

		public QueryContainer GetFieldFilter(string name, object value, bool checkIsPrimary = false, bool exactMatch = true)
		{
			if (!string.IsNullOrEmpty(name) && value != null)
			{
				var searchFieldName = exactMatch ? name + "." + _fieldSuffixProvider.Keyword : name;

				// if is a nested field
				if (name.Contains("."))
				{
					var nestedPath = name.Substring(0, name.IndexOf('.'));

					var queryCD = new QueryContainerDescriptor<ContactESInfo>().Nested(
									nested =>
										nested.Path(new Field(nestedPath))
												.Query(query => query.Term(term => term.Field(searchFieldName).Value(value))));
					if (checkIsPrimary)
					{
						queryCD = queryCD && new QueryContainerDescriptor<ContactESInfo>().Nested(
							nested =>
								nested.Path(new Field(nestedPath))
										.Query(query => query.Term(term => term.Field(nestedPath + ".isPrimary").Value(true))));
					}

					return queryCD;
				}

				return new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(searchFieldName).Value(value));
			};

			return null;
		}

		public QueryContainer GetIsLeadFilter()
		{
			return new QueryContainerDescriptor<ContactESInfo>().Range(range => range.Field(field => field.IdLead).GreaterThan(-1));
		}

		public QueryContainer GetMatchedRenterPreferenceFilter(BasePreferenceESInfo preferenceInfo)
		{
			if (preferenceInfo != null)
			{
				var matchBathrooms =
					new QueryContainerDescriptor<ContactESInfo>()
						.Nested(n => n
							.Path(p => p.Preference.Renter)
							.Query(q => q
								.Range(dr => dr
									.Field(field => field.Preference.Renter.Bathrooms)
									.LessThanOrEquals(preferenceInfo.Bedrooms.HasValue ? preferenceInfo.Bathrooms.Value : 0)
								)
							)
						);

				var matchBedrooms =
					new QueryContainerDescriptor<ContactESInfo>()
							.Nested(n => n
								.Path(p => p.Preference.Renter)
								.Query(q => q
									.Range(dr => dr
										.Field(field => field.Preference.Renter.Bedrooms)
										.LessThanOrEquals(preferenceInfo.Bedrooms.HasValue ? preferenceInfo.Bedrooms.Value : 0)
									)
								)
							);

				var matchMinPrice = preferenceInfo.Price != null && preferenceInfo.Price.Max.HasValue ?
						new QueryContainerDescriptor<ContactESInfo>()
							.Nested(n => n
								.Path(p => p.Preference.Renter)
								.Query(q => q
									.Range(dr => dr
										.Field(field => field.Preference.Renter.Price.Min)
										.LessThanOrEquals(Convert.ToDouble(preferenceInfo.Price.Max))
									)
								)
							)
						: null;

				var matchMaxPrice = preferenceInfo.Price != null && preferenceInfo.Price.Min.HasValue ?
						new QueryContainerDescriptor<ContactESInfo>()
							.Nested(n => n
								.Path(p => p.Preference.Renter)
								.Query(q => q
									.Range(dr => dr
										.Field(field => field.Preference.Renter.Price.Max)
										.GreaterThanOrEquals(Convert.ToDouble(preferenceInfo.Price.Min))
									)
								)
							)
						: null;


				var matchAddress1 = String.IsNullOrEmpty(preferenceInfo.Address1)
					? null
					: new QueryContainerDescriptor<ContactESInfo>()
						.Nested(n => n
							.Path(p => p.Preference.Renter)
							.Query(q => q
								.Term(term => term.Field(field => field.Preference.Renter.Address1).Value(preferenceInfo.Address1))
							)
						);

				var matchCountry = String.IsNullOrEmpty(preferenceInfo.Country)
					? null
					: new QueryContainerDescriptor<ContactESInfo>()
						.Nested(n => n
							.Path(p => p.Preference.Renter)
							.Query(q => q
								.Term(term => term.Field(field => field.Preference.Renter.Country).Value(preferenceInfo.Country))
							)
						);

				var matchState = String.IsNullOrEmpty(preferenceInfo.State)
					? null
					: new QueryContainerDescriptor<ContactESInfo>()
						.Nested(n => n
							.Path(p => p.Preference.Renter)
							.Query(q => q
								.Term(term => term.Field(field => field.Preference.Renter.State).Value(preferenceInfo.State))
							)
						);

				var matchCity = String.IsNullOrEmpty(preferenceInfo.City)
					? null
					: new QueryContainerDescriptor<ContactESInfo>()
						.Nested(n => n
							.Path(p => p.Preference.Renter)
							.Query(q => q
								.Term(term => term.Field(field => field.Preference.Renter.City).Value(preferenceInfo.City))
							)
						);

				var matchZip = String.IsNullOrEmpty(preferenceInfo.Zip)
					? null
					: new QueryContainerDescriptor<ContactESInfo>()
						.Nested(n => n
							.Path(p => p.Preference.Renter)
							.Query(q => q
								.Term(term => term.Field(field => field.Preference.Renter.Zip).Value(preferenceInfo.Zip))
							)
						);

				return matchBathrooms && matchBedrooms && matchMinPrice && matchMaxPrice && matchAddress1 && matchCountry && matchState && matchCity && matchZip;

			}
			return null;
		}


		public QueryContainer GetMatchedResidentialBuyerPreferenceFilter(BasePreferenceESInfo preferenceInfo)
		{
			if (preferenceInfo != null)
			{
				var matchBathrooms =
					new QueryContainerDescriptor<ContactESInfo>()
						.Nested(n => n
							.Path(p => p.Preference.ResidentialBuyer)
							.Query(q => q
								.Range(dr => dr
									.Field(field => field.Preference.ResidentialBuyer.Bathrooms)
									.LessThanOrEquals(preferenceInfo.Bedrooms.HasValue ? preferenceInfo.Bathrooms.Value : 0)
								)
							)
						);

				var matchBedrooms =
					new QueryContainerDescriptor<ContactESInfo>()
							.Nested(n => n
								.Path(p => p.Preference.ResidentialBuyer)
								.Query(q => q
									.Range(dr => dr
										.Field(field => field.Preference.ResidentialBuyer.Bedrooms)
										.LessThanOrEquals(preferenceInfo.Bedrooms.HasValue ? preferenceInfo.Bedrooms.Value : 0)
									)
								)
							);

				var matchMinPrice = preferenceInfo.Price != null && preferenceInfo.Price.Max.HasValue ?
						new QueryContainerDescriptor<ContactESInfo>()
							.Nested(n => n
								.Path(p => p.Preference.ResidentialBuyer)
								.Query(q => q
									.Range(dr => dr
										.Field(field => field.Preference.ResidentialBuyer.Price.Min)
										.LessThanOrEquals(Convert.ToDouble(preferenceInfo.Price.Max))
									)
								)
							)
						: null;

				var matchMaxPrice = preferenceInfo.Price != null && preferenceInfo.Price.Min.HasValue ?
						new QueryContainerDescriptor<ContactESInfo>()
							.Nested(n => n
								.Path(p => p.Preference.ResidentialBuyer)
								.Query(q => q
									.Range(dr => dr
										.Field(field => field.Preference.ResidentialBuyer.Price.Max)
										.GreaterThanOrEquals(Convert.ToDouble(preferenceInfo.Price.Min))
									)
								)
							)
						: null;



				return matchBathrooms && matchBedrooms && matchMinPrice && matchMaxPrice;

			}
			return null;
		}

	}
}
