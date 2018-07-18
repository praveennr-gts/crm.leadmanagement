using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Configuration;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using Gabriels.CRM.BusinessLayer.ListingSearchFilters;
using System.Linq;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Common;

namespace Gabriels.CRM.BusinessLayer.Contacts
{
    public class ContactsBL : BaseBL, IContactsBL
    {
        private readonly IContactsDAL _contactsDAL;
        private readonly ITimeZoneBL _timeZoneBL;
        private readonly IApplicationUserProvider _applicationUserProvider;
        private readonly IConfigurationBL _configurationBL;
        private readonly IListingSearchFilters _listingSearchFilters;

        public ContactsBL(IContactsDAL contactsDAL, ITimeZoneBL timeZoneBL, IApplicationUserProvider applicationUserProvider, IConfigurationBL configurationBL, IListingSearchFilters listingSearchFilters)
        {
            _contactsDAL = contactsDAL;
            _timeZoneBL = timeZoneBL;
            _applicationUserProvider = applicationUserProvider;
            _configurationBL = configurationBL;
            _listingSearchFilters = listingSearchFilters;

        }

        public async Task<Contact> GetContactByIdContactAsync(int idContact)
        {
            return await GetContact(async () =>
            {
                var user = _applicationUserProvider.GetApplicationUser();

                var contactInfo = await _contactsDAL.GetContactByIdContactAsync(idContact, user.Token);

                return Mapper.Map<Contact>(contactInfo);
            });
        }

        public async Task<Contact> GetContactByIdLeadAsync(int idLead)
        {
            return await GetContact(async () =>
            {
                var user = _applicationUserProvider.GetApplicationUser();

                var contactInfo = await _contactsDAL.GetContactByIdLeadAsync(idLead, user.Token);

                return Mapper.Map<Contact>(contactInfo);
            });
        }

        public async Task<ContactResult> CreateContactAsync(Contact contact)
        {
            var user = _applicationUserProvider.GetApplicationUser();

            string idAgent = user.RecordType == RecordType.Agent ? user.IdAgent : contact.IdAgent;
            if (idAgent == "0") idAgent = null;

            contact.Birthday = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(contact.Birthday), user.UTCOffsetMinutes).ToString();
            contact.Anniversary = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(contact.Anniversary), user.UTCOffsetMinutes).ToString();
            contact.PurchaseDate = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(contact.PurchaseDate), user.UTCOffsetMinutes).ToString();

            var contactInfo = Mapper.Map<ContactInfo>(contact);

            var result = await _contactsDAL.CreateContactAsync(contactInfo, user.Website.IdWebsite, user.IdAppUser, user.IdAccountGroup, user.IdAccount, idAgent, user.Token);

            return Mapper.Map<ContactResult>(result);
        }

        public async Task UpdateContactAsync(Contact contact)
        {
            var user = _applicationUserProvider.GetApplicationUser();

            contact.Birthday = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(contact.Birthday), user.UTCOffsetMinutes).ToString();
            contact.Anniversary = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(contact.Anniversary), user.UTCOffsetMinutes).ToString();
            contact.PurchaseDate = _timeZoneBL.ConvertToServerTimeZone(_timeZoneBL.ConvertStringToDateTime(contact.PurchaseDate), user.UTCOffsetMinutes).ToString();

            var contactInfo = Mapper.Map<ContactInfo>(contact);

            await _contactsDAL.UpdateContactAsync(contactInfo, user.Website.IdWebsite, user.Token);
        }

        public async Task<IEnumerable<ContactFamilyMember>> GetContactFamilyMembersByIdContactAsync(int idContact)
        {
            var result = await _contactsDAL.GetContactFamilyMembersByIdContactAsync(idContact);

            return Mapper.Map<IEnumerable<ContactFamilyMember>>(result);
        }

        public async Task AddContactNoteAsync(ContactNote contactNote)
        {
            var user = _applicationUserProvider.GetApplicationUser();

            await _contactsDAL.AddContactNoteAsync(user.IdAppUser, Mapper.Map<ContactNoteInfo>(contactNote));
        }

        public async Task UpdateContactNoteAsync(ContactNote contactNote)
        {
            await _contactsDAL.UpdateContactNoteAsync(Mapper.Map<ContactNoteInfo>(contactNote));
        }

        public async Task DeleteContactNoteAsync(int idContactNote)
        {
            await _contactsDAL.DeleteContactNoteAsync(idContactNote);
        }

        public async Task<Tuple<IEnumerable<ContactNote>, int>> GetContactNotesAsync(int idContact, int recordsFrom = 0, int? recordsTo = null)
        {
            var user = _applicationUserProvider.GetApplicationUser();

            var result = await _contactsDAL.GetContactNotesAsync(idContact, user.IdAppUser, recordsFrom, recordsTo);

            return new Tuple<IEnumerable<ContactNote>, int>(Mapper.Map<IEnumerable<ContactNote>>(result.Item1), result.Item2);
        }

        public async Task<IEnumerable<Contact>> GetContactsWithFilterAsync(string idAgent = null, string idContacts = null, int? idContactGroup = null,
                                                                         string tag = null, int recordsFrom = 0, int? recordsTo = null, string searchTerm = null, string orderBy = "name",
                                                                         bool orderAscending = true, bool? includeCompanyDetails = null,
                                                                         IEnumerable<ContactType> contactTypes = null, IEnumerable<ContactType> excludedContactTypes = null,
                                                                         IEnumerable<IntValue> leadStatuses = null, IEnumerable<IntValue> leadTypes = null, string leadFlag = null)
        {
            var user = _applicationUserProvider.GetApplicationUser();

            var enableAgentContactGroup = _configurationBL.IsConfigurationFeatureEnabled(user.Configuration, "enableAgentContactGroup");

            var result = await _contactsDAL.GetContactsWithFilterAsync(enableAgentContactGroup, user.IdAccountGroup, user.IdAccount, !string.IsNullOrEmpty(user.IdAgent) ? user.IdAgent : idAgent, idContacts, idContactGroup, tag, recordsFrom,
                                                                    recordsTo, searchTerm, orderBy, orderAscending, includeCompanyDetails, Mapper.Map<IEnumerable<ContactTypeInfo>>(contactTypes), Mapper.Map<IEnumerable<ContactTypeInfo>>(excludedContactTypes),
                                                                    Mapper.Map<IEnumerable<IntValueInfo>>(leadStatuses), Mapper.Map<IEnumerable<IntValueInfo>>(leadTypes), leadFlag);

            foreach (var contact in result)
            {
                if (!string.IsNullOrEmpty(contact.ContactTypeIds))
                {
                    contact.ContactTypes = contact.ContactTypeIds.Split(new[] { "^" }, StringSplitOptions.RemoveEmptyEntries).ToList()
                        .ConvertAll(item => new ContactTypeInfo
                        {
                            IdContactType = int.Parse(item)
                        });
                }

                if (contact.IdCompany.HasValue || !string.IsNullOrEmpty(contact.CompanyName))
                {
                    contact.Company = new ContactCompanyInfo
                    {
                        IdCompany = contact.IdCompany,
                        Name = contact.CompanyName,
                        EmployeeCount = contact.EmployeeCount
                    };
                }
            }

            return Mapper.Map<IEnumerable<Contact>>(result);
        }

        public async Task<IEnumerable<ContactType>> GetContactTypesAsync()
        {
            var user = _applicationUserProvider.GetApplicationUser();

            var result = await _contactsDAL.GetContactTypesByIdWebsiteAsync(user.Website.IdWebsite);

            return Mapper.Map<IEnumerable<ContactType>>(result);
        }

        public async Task<IEnumerable<ContactType>> GetContactTypesByIdContactAsync(int idContact)
        {
            var result = await _contactsDAL.GetContactTypesByIdContactAsync(idContact);

            return Mapper.Map<IEnumerable<ContactType>>(result);
        }

        public async Task<IEnumerable<Contact>> GetContactsByParentContactIdAsync(int idContact)
        {
            var result = await _contactsDAL.GetContactsByParentContactIdAsync(idContact);

            return Mapper.Map<IEnumerable<Contact>>(result);
        }

        public async Task<IEnumerable<ContactPhoneType>> GetContactPhoneTypesAsync()
        {
            var result = await _contactsDAL.GetContactPhoneTypesAsync();

            return Mapper.Map<IEnumerable<ContactPhoneType>>(result);
        }

        public async Task<IEnumerable<ContactRelationshipType>> GetContactRelationshipTypesAsync()
        {
            var result = await _contactsDAL.GetContactRelationshipTypesAsync();

            return Mapper.Map<IEnumerable<ContactRelationshipType>>(result);
        }

        public async Task<IEnumerable<ContactCompany>> GetContactCompaniesAsync()
        {
            var user = _applicationUserProvider.GetApplicationUser();

            var result = await _contactsDAL.GetContactCompaniesByIdWebsiteAsync(user.Website.IdWebsite);

            return Mapper.Map<IEnumerable<ContactCompany>>(result);
        }

        public async Task<IEnumerable<Contact>> GetShowingAgentsAsync()
        {
            var user = _applicationUserProvider.GetApplicationUser();

            var result = await _contactsDAL.GetShowingAgentsAsync(user.IdAccountGroup, user.IdAccount);

            return Mapper.Map<IEnumerable<Contact>>(result);
        }

        public async Task<ContactFamilyMember> ConvertContactFamilyMemberToContactAsync(int idContactFamilyMember, string name, string email, IEnumerable<ContactType> contactTypes)
        {
            var result = await _contactsDAL.ConvertContactFamilyMemberToContactAsync(idContactFamilyMember, name, email, Mapper.Map<IEnumerable<ContactTypeInfo>>(contactTypes));

            return Mapper.Map<ContactFamilyMember>(result);
        }

        public async Task ConvertContactToLeadAsync(int idContact, IEnumerable<ContactType> contactTypes)
        {
            var user = _applicationUserProvider.GetApplicationUser();

            await _contactsDAL.ConvertContactToLeadAsync(idContact, Mapper.Map<IEnumerable<ContactTypeInfo>>(contactTypes), user.Token);
        }

        public async Task<IEnumerable<ContactTag>> GetContactTagsAsync(string idAgentSelected = null)
        {
            var user = _applicationUserProvider.GetApplicationUser();

            var result = await _contactsDAL.GetContactTagsAsync(user.IdAccount, user.IdAccountGroup, user.IdAgent ?? idAgentSelected);

            return Mapper.Map<IEnumerable<ContactTag>>(result);
        }

        public async Task CreateContactTagAsync(ContactTag contactTag)
        {
            var user = _applicationUserProvider.GetApplicationUser();
            await _contactsDAL.CreateContactTagAsync(Mapper.Map<ContactTagInfo>(contactTag), user.IdAppUser);

        }

        public async Task UpdateContactTagAsync(ContactTag contactTag)
        {
            var user = _applicationUserProvider.GetApplicationUser();
            await _contactsDAL.UpdateContactTagAsync(Mapper.Map<ContactTagInfo>(contactTag), user.IdAppUser);
        }

        public async Task RemoveContactTagAsync(string idTags)
        {
            var user = _applicationUserProvider.GetApplicationUser();
            await _contactsDAL.RemoveContactTagAsync(idTags, user.IdAppUser);
        }

        private async Task<Contact> GetContact(Func<Task<Contact>> contactProvider)
        {
            var user = _applicationUserProvider.GetApplicationUser();

            var contact = await contactProvider();

            if (contact != null)
            {
                contact.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(contact.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
                contact.Birthday = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(contact.Birthday, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
                contact.Anniversary = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(contact.Anniversary, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
                contact.PurchaseDate = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(contact.PurchaseDate, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
                contact.LastActive = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(contact.LastActive, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;

                if (contact.FamilyMembers != null)
                {
                    contact.FamilyMembers.ForEach(familyMember =>
                    {
                        familyMember.Birthday = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(familyMember.Birthday, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
                    });
                }

                if (contact.ContactInquiries != null)
                {
                    contact.ContactInquiries.ForEach(contactInquiry =>
                    {
                        contactInquiry.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(contactInquiry.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
                        if (contactInquiry.RecordType == RecordType.Listing && String.IsNullOrEmpty(contactInquiry.SEOUrl))
                        {
                            string[] parts = contactInquiry.IdRecord.Split('-');
                            contactInquiry.SEOUrl = parts.Length > 3 ?
                                String.Format("http://{0}/id/{1}-{2}", user.Website.WebsiteUrl, parts[2], parts[3]) :
                                String.Format("http://{0}/id/{1}", user.Website.WebsiteUrl, contactInquiry.IdRecord);
                        }

                    });
                }

                if (contact.SavedSearches != null)
                {
                    contact.SavedSearches.ForEach(search =>
                    {
                        search.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(search.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
                        if (!String.IsNullOrEmpty(search.SearchLocation))
                        {
                            string[] locations = Convert.ToString(search.SearchLocation).Split(';');
                            List<string> locationParts = locations.Select(Loc => Loc.Contains(":") ? Loc.Split(':')[0].Replace("^", ", ") : Loc.Replace("^", ", ")).ToList();
                            search.SearchLocation = String.Join(";", locationParts.ToArray());
                        }
                        else
                        {
                            search.SearchLocation = "";
                        }

                        search.DisplayTitle = (String.IsNullOrEmpty(search.SearchLocation)
                                    ? search.DisplayTitle
                                    : String.Format("{0} - {1}", search.DisplayTitle, search.SearchLocation));
                    });
                }

                if (contact.SavedListings != null)
                {

                    List<Entities.Listings.SavedListing> viewedlistings = contact.SavedListings.Where(L => !L.IsSaved).ToList();
                    List<string> savedIds = contact.SavedListings.Where(L => L.IsSaved).Select(L => L.IdListing).ToList();

                    //removing viewed listings from saved
                    IEnumerable<string> ids = (from s in viewedlistings where !savedIds.Contains(s.IdListing) select s.IdListing).ToArray();

                    //Should be reviewed by Robert
                    IEnumerable<Dictionary<string, string>> listings = await _contactsDAL.GetContactsViewedEneListingsByIdsAsync(user.Website.IdWebsite, ids);
                    foreach (Dictionary<string, string> l in listings)
                    {
                        Entities.Listings.SavedListing s = contact.SavedListings.FirstOrDefault(M => M.IdListing == l["IdListing"] && String.IsNullOrEmpty(M.Title));
                        if (s != null)
                        {

                            var titleParts = new List<string>
                                              {
                                                  l.FirstOrDefault(kvp => kvp.Key.Contains("Address")).Value,
                                                  l.FirstOrDefault(kvp => kvp.Key.Contains("AddrCity")).Value,
                                                  l.FirstOrDefault(kvp => kvp.Key.Contains("AddrStateAbbr")).Value,
                                                  l.FirstOrDefault(kvp => kvp.Key.Contains("AddrZip")).Value
                                              };
                            titleParts.RemoveAll(String.IsNullOrEmpty);
                            var r = string.Join(", ", titleParts);
                            r += " " + l.FirstOrDefault(kvp => kvp.Key.Contains("Price")).Value;
                            r += String.Format(" {0} BD / {1} BA", l.FirstOrDefault(kvp => kvp.Key.Contains("Bedroom")).Value, l.FirstOrDefault(kvp => kvp.Key.Contains("BathsFull")).Value);

                            s.Title = r;
                            s.DisplayTitle = r;
                            s.Channel = "rentals";
                            int priceformatted = 0;
                            if (int.TryParse(l.FirstOrDefault(kvp => kvp.Key.Contains("PriceUnformatted")).Value, out priceformatted) && priceformatted > 5000)
                                s.Channel = "sales";

                        }
                    }
                    contact.SavedListings = contact.SavedListings.Where(L => !String.IsNullOrEmpty(L.Title)).ToList();
                    contact.SavedListings.ForEach(savedlisting =>
                    {
                        savedlisting.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(savedlisting.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;

                    });

                }

                if (contact.CalendarEvents != null)
                {
                    contact.CalendarEvents.ForEach(calendarEvent =>
                    {
                        calendarEvent.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(calendarEvent.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
                        calendarEvent.StartDate = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(calendarEvent.StartDate, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
                        calendarEvent.EndDate = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(calendarEvent.EndDate, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;

                    });
                }

                if (contact.DripMarketingCampaigns != null)
                {
                    contact.DripMarketingCampaigns.ForEach(dripCampaign =>
                    {
                        dripCampaign.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(dripCampaign.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;

                    });
                }
                if (contact.ListingSearchCampaigns != null)
                {
                    contact.ListingSearchCampaigns.ForEach(listingSearchCampaign =>
                    {
                        listingSearchCampaign.DateCreated = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(listingSearchCampaign.DateCreated, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
                        listingSearchCampaign.DateUnsubscribed = _timeZoneBL.ConvertDateTimeToString(_timeZoneBL.ConvertToLocalDateTime(listingSearchCampaign.DateUnsubscribed, user.UTCOffsetMinutes), DateFormat) ?? String.Empty;
                        listingSearchCampaign.SerializedFilters =
                            _listingSearchFilters.ToJson(listingSearchCampaign.SerializedFilters);
                    });
                }
            }


            return contact;
        }


    }
}
