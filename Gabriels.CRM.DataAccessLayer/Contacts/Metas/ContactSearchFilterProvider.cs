using Castle.Core.Internal;
using Gabriels.CRM.Common.Constants;
using Gabriels.CRM.DataAccessLayer.Contacts.Search;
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

		public QueryContainer GetAccountHierarchyFilter(string accountHierarchy)
		{
			return new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.Account).Value(accountHierarchy));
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

		public QueryContainer GetOptionalAgentFilter(string idAgent)
		{
			return !string.IsNullOrEmpty(idAgent)
				? new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.IdAgent).Value(idAgent))
				: null;
		}

		public QueryContainer GetUnassignedAgentFilter()
		{
			return (new QueryContainerDescriptor<ContactESInfo>().Bool(b1 => b1.Must(query1 =>
					query1.Term(term => term.Verbatim().Field(field => field.IdAgent).Value(string.Empty)) 
				|| new QueryContainerDescriptor<ContactESInfo>().Bool(b2 => b2.MustNot(query2 =>
						query2.Exists(exists => exists.Field(field => field.IdAgent)))))));
		}

		public QueryContainer GetRequiredOtherAgentFilter(string idAgent)
		{
			QueryContainer requiredAgentFilter =
				new QueryContainerDescriptor<ContactESInfo>().Exists(exists => exists.Field(field => field.IdAgent));

			var otherAgentFilter = string.IsNullOrEmpty(idAgent)
				? null
				: !new QueryContainerDescriptor<ContactESInfo>().Term(term =>
					term.Field(field => field.IdAgent).Value(idAgent));

			return requiredAgentFilter && otherAgentFilter;
		}

		public QueryContainer GetAgentFilter(string idAgent)
		{
			return string.IsNullOrEmpty(idAgent) ? null : GetAgentFilter(new[] {idAgent});
		}

		public QueryContainer GetAgentFilter(IEnumerable<string> idAgents)
		{
			return idAgents == null || !idAgents.Any()
				? null
				: new QueryContainerDescriptor<ContactESInfo>().Terms(term =>
					term.Field(field => field.IdAgent).Terms(idAgents));
		}

		public QueryContainer GetAgentFilter(string idAgent, bool allowBrokerAccessAgentContacts,
			IEnumerable<string> sharedTags)
		{
			var agentFilter = idAgent == string.Empty
				? !new QueryContainerDescriptor<ContactESInfo>().Exists(exists => exists.Field(field => field.IdAgent))
				: new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field =>
					field.IdAgent).Value(idAgent));

			if (allowBrokerAccessAgentContacts)
			{
				return agentFilter;
			}

			var sharedFilter = new QueryContainerDescriptor<ContactESInfo>().Terms(term =>
				term.Field(field => field.Tags).Terms(sharedTags));

			// The third filter is actually GetCompanyLeadFlagFilter(). Should be replaced on the next refactor!
			return agentFilter && (sharedFilter || new QueryContainerDescriptor<ContactESInfo>().Term(term =>
				                       term.Field(field => field.Lead.Flag).Value(_companyLeadFlagProvider.Value)));
		}

		public QueryContainer GetSecondaryOwnerFilter(string accountHierarchy)
		{
			return new QueryContainerDescriptor<ContactESInfo>().Nested(
				nested => nested.Path(path => path.SecondaryOwners)
					.Query(query => query.Term(term => term
						.Field(field => field.SecondaryOwners.First().AccountHierarchy)
						.Value(accountHierarchy))));
		}

		public QueryContainer GetSecondaryOwnerFilter(int idAppUser)
		{
			return new QueryContainerDescriptor<ContactESInfo>().Nested(
							nested => nested.Path(path => path.SecondaryOwners)
											.Query(query => query.Term(term => term.Field(field => field.SecondaryOwners.First().IdAppUser)
																				   .Value(idAppUser))));
		}

		public QueryContainer GetNoConsultantsInSecondaryOwnerFilter(string assignmentType = null)
		{
			// return !new QueryContainerDescriptor<ContactESInfo>().Exists(exists => exists.Field(field => field.SecondaryOwners.First().IdAgent));

			if (assignmentType == null)
			{
				// exclude all consultants

				return new QueryContainerDescriptor<ContactESInfo>()
					.Nested(nested => nested
								.Path(path => path.SecondaryOwners)
										.Query(query => query
											.Bool(b => b.MustNot(query2 => query2
												.Exists(exists => exists.Field(field => field.SecondaryOwners.First().IdAgent))))))
					|| new QueryContainerDescriptor<ContactESInfo>()
						.Nested(nested => nested
								.Path(path => path.SecondaryOwners)
										.Query(query => query
											.Bool(b => b.MustNot(query2 => query2
												.Term(term => term.Field(field => field.SecondaryOwners.First().IdAgent)
													.Value(""))))));
			}

			return new QueryContainerDescriptor<ContactESInfo>()
					.Nested(nested => nested
								.Path(path => path.SecondaryOwners)
										.Query(query => query
											.Bool(b => b.MustNot(query2 => query2
												.Exists(exists => exists.Field(field => field.SecondaryOwners.First().IdAgent))))))
					|| (
						new QueryContainerDescriptor<ContactESInfo>()
							.Nested(nested => nested
								.Path(path => path.SecondaryOwners)
										.Query(query => query
											.Bool(b => b.Must(query2 => query2
												.Exists(exists => exists.Field(field => field.SecondaryOwners.First().IdAgent))))))
						&& 
						new QueryContainerDescriptor<ContactESInfo>()
							.Nested(nested => nested
								.Path(path => path.SecondaryOwners)
										.Query(query => query
											.Bool(b => b.MustNot(query2 => query2
												.Term(term => term.Field(field => field.SecondaryOwners.First().AssignmentType)
													.Value(assignmentType))))))
						);

		}

		public QueryContainer GetExcludeAssignmentTypeFromSecondaryOwnerFilter(string assignmentType)
		{

			return new QueryContainerDescriptor<ContactESInfo>()
				.Nested(nested => nested
							.Path(path => path.SecondaryOwners)
									.Query(query => query
										.Bool(b => b.MustNot(query2 => query2
											.Exists(exists => exists.Field(field => field.SecondaryOwners.First().AssignmentType))))))
				|| new QueryContainerDescriptor<ContactESInfo>()
					.Nested(nested => nested
							.Path(path => path.SecondaryOwners)
									.Query(query => query
										.Bool(b => b.MustNot(query2 => query2
											.Term(term => term.Field(field => field.SecondaryOwners.First().AssignmentType)
												.Value(assignmentType))))));
		}

		public QueryContainer GetIdContactsFilter(IEnumerable<int> idContacts)
		{
			return !idContacts.IsNullOrEmpty()
				? new QueryContainerDescriptor<ContactESInfo>().Terms(term =>
					term.Field(field => field.Id).Terms(idContacts))
				: null;
		}

		public QueryContainer GetFullNameFilter(string fullName)
		{
			if (string.IsNullOrEmpty(fullName)) return null;

			var nameParts = fullName.Split(new[] { " " }, StringSplitOptions.RemoveEmptyEntries).ToList();

			var queries = nameParts.ConvertAll(item =>
							new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.FullName).Value(item))
						);
			if (queries.Count > 0)
			{
				queries[queries.Count - 1] = new QueryContainerDescriptor<ContactESInfo>().Wildcard(wildcard => wildcard.Field(field => field.FullName).Value(nameParts[nameParts.Count - 1] + "*"));
			}

			QueryContainer result = null;

			queries.ForEach(query =>
			{
				result = result && query;
			});

			return result;
		}

		public QueryContainer GetSearchTermFilter(string searchTerm)
		{
			if (string.IsNullOrEmpty(searchTerm))
			{
				return null;
			}

			var searchTermQuery = GetFullNameFilter(searchTerm) ||
			                      (new QueryContainerDescriptor<ContactESInfo>()
				                       .Nested(nested => nested.Path(path => path.Emails)
					                       .Query(query => query.Term(term => term
						                       .Field(field => field.Emails.First().IsPrimary).Value(true)))) &&
			                       new QueryContainerDescriptor<ContactESInfo>()
				                       .Nested(nested => nested.Path(path => path.Emails)
					                       .Query(query => query.Wildcard(wildcard => wildcard
						                       .Field(field => field.Emails.First().Email)
						                       .Value("*" + searchTerm + "*")))))
			                      ||
			                      (new QueryContainerDescriptor<ContactESInfo>()
				                       .Nested(nested => nested.Path(path => path.Phones)
					                       .Query(query => query.Term(term => term
						                       .Field(field => field.Phones.First().IsPrimary).Value(true)))) &&
			                       new QueryContainerDescriptor<ContactESInfo>()
				                       .Nested(nested => nested.Path(path => path.Phones)
					                       .Query(query => query.Term(term => term
						                       .Field(field => field.Phones.First().Phone).Value(searchTerm)))))
			                      ||
			                      new QueryContainerDescriptor<ContactESInfo>()
				                      .Nested(nested => nested.Path(path => path.Addresses)
					                      .Query(query => query.Terms(term => term
						                      .Field(field => field.Addresses.First().Address1)
						                      .Terms(searchTerm.Split(' ')))))
			                      ||
			                      new QueryContainerDescriptor<ContactESInfo>()
				                      .Nested(nested => nested.Path(path => path.Addresses)
					                      .Query(query => query.Terms(term => term
						                      .Field(field => field.Addresses.First().Address2)
						                      .Terms(searchTerm.Split(' ')))))
			                      ||
			                      new QueryContainerDescriptor<ContactESInfo>()
				                      .Nested(nested => nested.Path(path => path.Addresses)
					                      .Query(query => query.Term(term => term
						                      .Field(field => field.Addresses.First().Country).Value(searchTerm))))
			                      ||
			                      new QueryContainerDescriptor<ContactESInfo>()
				                      .Nested(nested => nested.Path(path => path.Addresses)
					                      .Query(query => query.Term(term => term
						                      .Field(field => field.Addresses.First().City).Value(searchTerm))))
			                      ||
			                      new QueryContainerDescriptor<ContactESInfo>()
				                      .Nested(nested => nested.Path(path => path.Addresses)
					                      .Query(query => query.Term(term => term
						                      .Field(field => field.Addresses.First().State).Value(searchTerm))))
			                      ||
			                      new QueryContainerDescriptor<ContactESInfo>()
				                      .Nested(nested => nested.Path(path => path.Addresses)
					                      .Query(query => query.Term(term => term
						                      .Field(field => field.Addresses.First().Zip).Value(searchTerm))))
			                      ||
			                      (int.TryParse(searchTerm, out _)
				                      ? new QueryContainerDescriptor<ContactESInfo>()
					                      .Term(term => term.Field(field => field.Id).Value(searchTerm))
				                      : null);
			return searchTermQuery;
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

		public QueryContainer GetContactStatusesFilter(IEnumerable<string> contactStatuses)
		{
			if (!contactStatuses.IsNullOrEmpty())
			{
				return
					new QueryContainerDescriptor<ContactESInfo>().Terms(term => term.Field(field => field.ContactStatus).Terms(contactStatuses));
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

		public QueryContainer GetCompanyLeadFlagFilter()
		{
			return new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.Lead.Flag).Value(_companyLeadFlagProvider.Value));
		}

		public QueryContainer GetConsultantsFilter(IEnumerable<int> idAppUserConsultants, bool secondaryOwnerAssignment)
		{
			var consultants = idAppUserConsultants?.ToList();
			if (consultants == null || !consultants.Any())
			{
				return null;
			}

			var firstConsultant = consultants.First();
			if (secondaryOwnerAssignment)
			{
				return firstConsultant == -1
					? !new QueryContainerDescriptor<ContactESInfo>().Nested(nested =>
						nested.Path(path => path.SecondaryOwners).Query(query => query.Exists(exists =>
							exists.Field(field => field.SecondaryOwners.First().IdAppUser))))
					: new QueryContainerDescriptor<ContactESInfo>().Nested(nested =>
						nested.Path(path => path.SecondaryOwners).Query(query => query.Terms(term =>
							term.Field(field => field.SecondaryOwners.First().IdAppUser).Terms(consultants))));
			}
			else
			{
				return firstConsultant == -1
					? !new QueryContainerDescriptor<ContactESInfo>().Exists(exists =>
						exists.Field(field => field.IdAppUserConsultant))
					: new QueryContainerDescriptor<ContactESInfo>().Term(term =>
						term.Field(field => field.IdAppUserConsultant).Value(firstConsultant));
			}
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

		public QueryContainer GetSecondaryOwnerDateAssignedFilter(DateTime startAssignedServerDate, DateTime endAssignedServerDate)
		{
			return new QueryContainerDescriptor<ContactESInfo>()
				.Nested(n => n
					.Path(p => p.SecondaryOwners)
					.Query(q => q
						.DateRange(dr => dr
							.Field(field => field.SecondaryOwners.First().DateAssigned)
							.GreaterThanOrEquals(startAssignedServerDate.ToString(DateTimeFormats.ESDateFormatString))
							.LessThanOrEquals(endAssignedServerDate.ToString(DateTimeFormats.ESDateFormatString))
						)
					)
				);
		}

		public QueryContainer GetUnassignedConsultantSecondaryOwnerFilter()
		{
			return
				!(new QueryContainerDescriptor<ContactESInfo>()
					.Nested(n => n.Path(p => p.SecondaryOwners)
						.Query(q => q.Bool(b => b.Must(qs =>
							qs.Term(term =>
								term.Field(field => field.SecondaryOwners.First().AssignmentType)
									.Value(SecondaryOwnerAssignmentType.CityRealty))))))
				|| new QueryContainerDescriptor<ContactESInfo>()
					.Nested(n => n.Path(p => p.SecondaryOwners)
						.Query(q => q.Bool(b => b.Must(qs =>
							qs.Term(term =>
								term.Field(field => field.SecondaryOwners.First().AssignmentType)
									.Value(SecondaryOwnerAssignmentType.ClearingCenter)))))))
					&&
				(new QueryContainerDescriptor<ContactESInfo>()
					.Nested(n => n.Path(p => p.SecondaryOwners)
						.Query(q => q.Bool(b => b.MustNot(qs =>
							qs.Term(term =>
								term.Verbatim().Field(field => field.SecondaryOwners.First().IdAgent)
									.Value(string.Empty))))))

				&& new QueryContainerDescriptor<ContactESInfo>()
					.Nested(n => n.Path(p => p.SecondaryOwners)
						.Query(q => q.Bool(b => b.Must(qs =>
							qs.Exists(e => e.Field(field => field.SecondaryOwners.First().IdAgent)))))));
		}

		public QueryContainer GetIsAssignedThroughRoutingFilter()
		{
			return new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.IsAssignedThroughRouting).Value(true));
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

		public QueryContainer GetDateModifiedFilter(DateTime? startDateModified, DateTime endDateModified)
		{
			return
				startDateModified != null
					? new QueryContainerDescriptor<ContactESInfo>()
					.Nested(n => n
						.Path(p => p.Date)
							.Query(q => q
								.DateRange(dr => dr
									.Field(field => field.Date.DateModified)
									.GreaterThanOrEquals(((DateTime)startDateModified).ToString(DateTimeFormats.ESDateFormatString))
									.LessThanOrEquals(endDateModified.ToString(DateTimeFormats.ESDateFormatString))
								)
							)
						)
					: new QueryContainerDescriptor<ContactESInfo>()
					.Nested(n => n
						.Path(p => p.Date)
							.Query(q => q
								.DateRange(dr => dr
									.Field(field => field.Date.DateModified)
									.LessThanOrEquals(endDateModified.ToString(DateTimeFormats.ESDateFormatString))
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

					var queryContainer = new QueryContainerDescriptor<ContactESInfo>()
						.Nested(nested => nested.Verbatim().Path(new Field(nestedPath))
							.Query(query => query.Term(term => term.Verbatim()
								.Field(searchFieldName).Value(value))));
					if (checkIsPrimary)
					{
						queryContainer = queryContainer && new QueryContainerDescriptor<ContactESInfo>()
							                 .Nested(nested => nested.Path(new Field(nestedPath))
								                 .Query(query => query.Term(term => term
									                 .Field(nestedPath + ".isPrimary").Value(true))));
					}

					return queryContainer;
				}

				return new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Verbatim()
					.Field(searchFieldName).Value(value));
			}

			return null;
		}

		public QueryContainer GetIsLeadFilter()
		{
			return new QueryContainerDescriptor<ContactESInfo>().Range(range => range.Field(field => field.IdLead).GreaterThan(-1));
		}

		public QueryContainer GetMatchedRenterPreferenceFilter(LandlordESInfo landlordESInfo)
		{
			if (landlordESInfo == null)
			{
				return null;
			}

			var matchBathrooms = new QueryContainerDescriptor<ContactESInfo>()
				.Nested(n => n.Path(p => p.Preference.Renter.ListingPreferences)
					.Query(q => q.Range(dr => dr
						.Field(field => field.Preference.Renter.ListingPreferences.FirstOrDefault().Bathrooms)
						.LessThanOrEquals(landlordESInfo.ListingPreferences.FirstOrDefault()?.Bathrooms ?? 0))));

			var matchBedrooms = new QueryContainerDescriptor<ContactESInfo>()
				.Nested(n => n.Path(p => p.Preference.Renter.ListingPreferences)
					.Query(q => q.Range(dr => dr
						.Field(field => field.Preference.Renter.ListingPreferences.FirstOrDefault().Bedrooms)
						.LessThanOrEquals(landlordESInfo.ListingPreferences.FirstOrDefault()?.Bedrooms ?? 0))));

			var minPriceExists = new QueryContainerDescriptor<ContactESInfo>()
				.Exists(exists => exists
					.Field(field => field.Preference.Renter.ListingPreferences.FirstOrDefault().Price.Min));

			var matchMinPrice = landlordESInfo.ListingPreferences.FirstOrDefault()?.Price?.Max != null
				? !minPriceExists || new QueryContainerDescriptor<ContactESInfo>()
					  .Nested(n => n.Path(p => p.Preference.Renter.ListingPreferences.FirstOrDefault())
						  .Query(q => q.Range(dr => dr
							  .Field(field => field.Preference.Renter.ListingPreferences.FirstOrDefault().Price.Min)
							  .LessThanOrEquals(Convert.ToDouble(
								  landlordESInfo.ListingPreferences.FirstOrDefault()?.Price.Max ?? decimal.MaxValue)))))
				: null;

			var maxPriceExists = new QueryContainerDescriptor<ContactESInfo>()
				.Exists(exists => exists
					.Field(field => field.Preference.Renter.ListingPreferences.FirstOrDefault().Price.Max));

			var matchMaxPrice = landlordESInfo.ListingPreferences.FirstOrDefault()?.Price?.Min != null
				? !maxPriceExists || new QueryContainerDescriptor<ContactESInfo>()
					  .Nested(n => n.Path(p => p.Preference.Renter.ListingPreferences.FirstOrDefault())
						  .Query(q => q.Range(dr => dr
							  .Field(field => field.Preference.Renter.ListingPreferences.FirstOrDefault().Price.Max)
							  .GreaterThanOrEquals(Convert.ToDouble(
								  landlordESInfo.ListingPreferences.FirstOrDefault()?.Price.Min ?? 0)))))
				: null;


			var matchAddress1 = string.IsNullOrEmpty(landlordESInfo.ListingPreferences.FirstOrDefault()?.Address1)
				? null
				: new QueryContainerDescriptor<ContactESInfo>()
					.Nested(n => n.Path(p => p.Preference.Renter.ListingPreferences.FirstOrDefault())
						.Query(q => q.Term(term => term
							.Field(field => field.Preference.Renter.ListingPreferences.FirstOrDefault().Address1)
							.Value(landlordESInfo.ListingPreferences.FirstOrDefault()?.Address1))));

			var matchCountry = string.IsNullOrEmpty(landlordESInfo.ListingPreferences.FirstOrDefault()?.Country)
				? null
				: new QueryContainerDescriptor<ContactESInfo>()
					.Nested(n => n.Path(p => p.Preference.Renter.ListingPreferences.FirstOrDefault())
						.Query(q => q.Term(term => term
							.Field(field => field.Preference.Renter.ListingPreferences.FirstOrDefault().Country)
							.Value(landlordESInfo.ListingPreferences.FirstOrDefault()?.Country))));

			var matchState = string.IsNullOrEmpty(landlordESInfo.ListingPreferences.FirstOrDefault()?.State)
				? null
				: new QueryContainerDescriptor<ContactESInfo>()
					.Nested(n => n.Path(p => p.Preference.Renter.ListingPreferences.FirstOrDefault())
						.Query(q => q.Term(term => term
							.Field(field => field.Preference.Renter.ListingPreferences.FirstOrDefault().State)
							.Value(landlordESInfo.ListingPreferences.FirstOrDefault()?.State))));

			var matchCity = string.IsNullOrEmpty(landlordESInfo.ListingPreferences.FirstOrDefault()?.City)
				? null
				: new QueryContainerDescriptor<ContactESInfo>()
					.Nested(n => n.Path(p => p.Preference.Renter.ListingPreferences.FirstOrDefault())
						.Query(q => q.Term(term => term
							.Field(field => field.Preference.Renter.ListingPreferences.FirstOrDefault().City)
							.Value(landlordESInfo.ListingPreferences.FirstOrDefault()?.City))));

			var matchZip = string.IsNullOrEmpty(landlordESInfo.ListingPreferences.FirstOrDefault()?.Zip)
				? null
				: new QueryContainerDescriptor<ContactESInfo>()
					.Nested(n => n.Path(p => p.Preference.Renter.ListingPreferences.FirstOrDefault())
						.Query(q => q.Term(term => term
							.Field(field => field.Preference.Renter.ListingPreferences.FirstOrDefault().Zip)
							.Value(landlordESInfo.ListingPreferences.FirstOrDefault()?.Zip))));

			return matchBathrooms && matchBedrooms && matchMinPrice && matchMaxPrice && matchAddress1 &&
			       matchCountry && matchState && matchCity && matchZip;
		}

		public QueryContainer GetMatchedResidentialBuyerPreferenceFilter(SellerESInfo sellerESInfo)
		{
			if (sellerESInfo?.ListingPreferences == null || !sellerESInfo.ListingPreferences.Any())
			{
				return null;
			}

			var matchBathrooms = new QueryContainerDescriptor<ContactESInfo>()
				.Nested(n => n.Path(p => p.Preference.ResidentialBuyer)
					.Query(q => q.Range(dr => dr
						.Field(field => field.Preference.ResidentialBuyer.Bathrooms)
						.LessThanOrEquals(sellerESInfo.ListingPreferences.FirstOrDefault()?.Bedrooms ?? 0))));

			var matchBedrooms = new QueryContainerDescriptor<ContactESInfo>()
				.Nested(n => n.Path(p => p.Preference.ResidentialBuyer)
					.Query(q => q.Range(dr => dr
						.Field(field => field.Preference.ResidentialBuyer.Bedrooms)
						.LessThanOrEquals(sellerESInfo.ListingPreferences.FirstOrDefault()?.Bedrooms ?? 0))));

			var matchMinPrice = sellerESInfo.ListingPreferences.FirstOrDefault()?.Price?.Max != null
				? new QueryContainerDescriptor<ContactESInfo>()
					.Bool(boolDescriptor => boolDescriptor.Should(new[]
					{
						new QueryContainerDescriptor<ContactESInfo>()
							.Nested(nested => nested.Path(p => p.Preference.ResidentialBuyer)
								.Query(query => query.Bool(bool1 => bool1
									.MustNot(mustNot => mustNot.Exists(exists => exists
										.Field(field => field.Preference.ResidentialBuyer.Price.Min)))))),
						new QueryContainerDescriptor<ContactESInfo>()
							.Nested(nested => nested.Path(nestedPath => nestedPath.Preference.ResidentialBuyer)
								.Query(query => query.Bool(bool2 => bool2
									.Must(must => must.Range(dr => dr
										.Field(field => field.Preference.ResidentialBuyer.Price.Min)
										.LessThanOrEquals(Convert.ToDouble(
											sellerESInfo.ListingPreferences.FirstOrDefault()?.Price.Max ??
											decimal.MaxValue)))))))
					}))
				: null;

			var matchMaxPrice = sellerESInfo.ListingPreferences.FirstOrDefault()?.Price?.Min != null
				? new QueryContainerDescriptor<ContactESInfo>()
					.Bool(boolDescriptor => boolDescriptor.Should(new[]
					{
						new QueryContainerDescriptor<ContactESInfo>()
							.Nested(nested => nested.Path(p => p.Preference.ResidentialBuyer)
								.Query(query => query.Bool(bool1 => bool1
									.MustNot(mustNot => mustNot.Exists(exists => exists
										.Field(field => field.Preference.ResidentialBuyer.Price.Max)))))),
						new QueryContainerDescriptor<ContactESInfo>()
							.Nested(nested => nested.Path(nestedPath => nestedPath.Preference.ResidentialBuyer)
								.Query(query => query.Bool(bool2 => bool2
									.Must(must => must.Range(dr => dr
										.Field(field => field.Preference.ResidentialBuyer.Price.Max)
										.GreaterThanOrEquals(Convert.ToDouble(
											sellerESInfo.ListingPreferences.FirstOrDefault()?.Price.Min ?? 0)))))))
					}))
				: null;

			return matchBathrooms && matchBedrooms && matchMinPrice && matchMaxPrice;
		}

		public QueryContainer GetSyncWithResourceFilter(bool? syncWithResource)
		{
			// no sync filtering
			if (!syncWithResource.HasValue)
			{
				return null;
			}

			// select only synced contacts
			if (syncWithResource.Value)
			{
				return new QueryContainerDescriptor<ContactESInfo>().Bool(boolDescriptor => boolDescriptor
					.Must(m => m
						.Nested(nested => nested
							.Path(nestedPath => nestedPath.ExternalSyncInfo)
							.Query(query => query.Bool(bool1 => bool1
								                .Must(must => must
									                .Exists(exists => exists
										                .Field(field => field.ExternalSyncInfo.ReSource)))) &&
							                query.Bool(bool2 => bool2
								                .MustNot(mustNot => mustNot
									                .Term(term => term.Verbatim()
										                .Field(field => field.ExternalSyncInfo.ReSource)
										                .Value(string.Empty))))))));
			}

			//select only un-synced contacts
			return new QueryContainerDescriptor<ContactESInfo>().Bool(boolDescriptor => boolDescriptor
				.Should(new[]
				{
					new QueryContainerDescriptor<ContactESInfo>()
						.Nested(nested => nested
							.Path(nestedPath => nestedPath.ExternalSyncInfo)
							.Query(query => query.Bool(bool1 => bool1
								.MustNot(mustNot => mustNot
									.Exists(exists => exists
										.Field(field => field.ExternalSyncInfo.ReSource)))))),
					new QueryContainerDescriptor<ContactESInfo>()
						.Nested(nested => nested
							.Path(nestedPath => nestedPath.ExternalSyncInfo)
							.Query(query => query.Bool(bool2 => bool2
								.Must(must => must
									.Term(term => term.Verbatim()
										.Field(field => field.ExternalSyncInfo.ReSource)
										.Value(string.Empty))))))
				}));
		}

		public QueryContainer GetSharedIdAppUserContactFilter(int idAppUser)
		{
			return idAppUser > 0
				? new QueryContainerDescriptor<ContactESInfo>().Terms(term =>
					term.Field(field => field.SharedIdAppUsers).Terms(idAppUser))
				: null;
		}

		public QueryContainer GetUnengagedContactsFilter()
		{
			return new QueryContainerDescriptor<ContactESInfo>().Term(term => term.Field(field => field.Unengaged).Value(true));
		}
	}
}
