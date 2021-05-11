using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Contacts.Getters;
using Gabriels.CRM.BusinessLayer.Contacts.Mappers.Metadata.Abstract;
using Gabriels.CRM.BusinessLayer.Contacts.Processsors;
using Gabriels.CRM.BusinessLayer.TimeZone;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayerContracts.Account;
using Gabriels.CRM.DataAccessLayerContracts.Contacts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Contacts;
using Gabriels.CRM.DataAccessLayer.Contacts.Getters;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;

namespace Gabriels.CRM.BusinessLayer.Contacts.Searchers
{
	public class AssignedContactsSearcher : BaseBL, IAssignedContactsSearcher
	{
		private readonly IAuthorizationManager _authorizationManager;
		private readonly IApplicationUserProvider _applicationUserProvider;
		private readonly IAccountDAL _accountDAL;
		private readonly IContactsDAL _contactsDAL;
		private readonly IAssignedContactsGetter _assignedContactsGetter;
		private readonly IContactInfoByContactESInfoGetter _contactInfoByContactESInfoGetter;
		private readonly IMetadataMapperFactory _metadataMapperFactory;
		private readonly IContactCollectionCityRealtyClearingCenterConsultantProcessor _contactCollectionCityRealtyClearingCenterConsultantProcessor;
		private readonly ITimeZoneBL _timeZoneBL;

		public AssignedContactsSearcher(IContactsDAL contactsDAL, IAssignedContactsGetter assignedContactsGetter, IAuthorizationManager authorizationManager, IApplicationUserProvider applicationUserProvider, 
			IAccountDAL accountDAL, IContactInfoByContactESInfoGetter contactInfoByContactESInfoGetter, IMetadataMapperFactory metadataMapperFactory,
			IContactCollectionCityRealtyClearingCenterConsultantProcessor contactCollectionCityRealtyClearingCenterConsultantProcessor, ITimeZoneBL timeZoneBL)
		{
			_contactsDAL = contactsDAL;
			_assignedContactsGetter = assignedContactsGetter;
			_authorizationManager = authorizationManager;
			_applicationUserProvider = applicationUserProvider;
			_accountDAL = accountDAL;
			_contactInfoByContactESInfoGetter = contactInfoByContactESInfoGetter;
			_metadataMapperFactory = metadataMapperFactory;
			_contactCollectionCityRealtyClearingCenterConsultantProcessor = contactCollectionCityRealtyClearingCenterConsultantProcessor;
			_timeZoneBL = timeZoneBL;
		}
		
		public async Task<Tuple<IEnumerable<ContactAssignment>, int>> GetAsync(
			string idAgent,
			int? idAppUserConsultant,
			DateTime startAssignedDate,
			DateTime endAssignedDate,
			int recordsFrom = 0,
			int? recordsTo = null,
			string orderBy = "dateassigned",
			bool orderAscending = false,
			string searchTerm = null)
		{
			var user = _applicationUserProvider.GetApplicationUser();

			var timeConvertedToServerTimeZone = _timeZoneBL.ConvertToServerTimeZone(startAssignedDate,
				user.UTCOffsetMinutes);
			var startAssignedServerDate = timeConvertedToServerTimeZone ?? new DateTime();

			timeConvertedToServerTimeZone = _timeZoneBL.ConvertToServerTimeZone(endAssignedDate, user.UTCOffsetMinutes);
			var endAssignedServerDate = timeConvertedToServerTimeZone ?? new DateTime();
			
			IEnumerable<int> consultants = null;
			var filterConsultants = idAppUserConsultant != null ? new List<int> { idAppUserConsultant.Value } : new List<int>();
			if (_authorizationManager.UserHasConsultantBehaviour && user.IsAgent)
			{
				if (string.Equals(idAgent, user.CurrentContext.IdAgent, StringComparison.CurrentCultureIgnoreCase))
				{
					idAgent = null;
				}
				consultants = new List<int> { user.IdAppUser };
			}
			else if (_authorizationManager.UserHasCityRealtyManagerBehaviour)
			{
				consultants = (await _accountDAL.GetDECityRealtyConsultantsAndManagers(user.CurrentContext.IdAppUserContext)).Select(item => item.IdAppUser).ToList();
			}

			Tuple<IEnumerable<ContactESInfo>, int> contactESInfoTuple = null;

			if (_authorizationManager.UserHasConsultantBehaviour)
			{
				contactESInfoTuple = await _assignedContactsGetter.GetForConsultantAsync(user.CurrentContext.AccountHierarchy,
					idAgent?.ToLower(), consultants, startAssignedServerDate, endAssignedServerDate, recordsFrom,
					recordsTo - recordsFrom, orderBy, orderAscending, searchTerm?.ToLower());
			}
			else if(_authorizationManager.UserHasClearingCenterManagerBehaviour)
			{
				contactESInfoTuple = await _assignedContactsGetter.GetForClearingCenterManagerAsync(user.CurrentContext.AccountHierarchy,
					idAgent?.ToLower(), new List<int> { user.IdAppUser }, filterConsultants, startAssignedServerDate, endAssignedServerDate, recordsFrom,
					recordsTo - recordsFrom, orderBy, orderAscending, searchTerm?.ToLower());
			}
			else if (_authorizationManager.UserHasCityRealtyManagerBehaviour)
			{
				contactESInfoTuple = await _assignedContactsGetter.GetForCityRealtyManagerAsync(user.CurrentContext.AccountHierarchy,
					idAgent?.ToLower(), consultants, filterConsultants, startAssignedServerDate, endAssignedServerDate, recordsFrom,
					recordsTo - recordsFrom, orderBy, orderAscending, searchTerm?.ToLower());
			}
			else
			{
				contactESInfoTuple = await _assignedContactsGetter.GetAsync(user.CurrentContext.AccountHierarchy,
					idAgent?.ToLower(), filterConsultants, startAssignedServerDate, endAssignedServerDate, recordsFrom,
					recordsTo - recordsFrom, orderBy, orderAscending, searchTerm?.ToLower());
			}

			var contactAssignmentInfoCollection = Mapper.Map<IEnumerable<ContactAssignmentInfo>>(contactESInfoTuple.Item1).ToList();

			var contactInfoCollection = await Task.WhenAll(contactESInfoTuple.Item1.ToList()
				.ConvertAll(async item => await _contactInfoByContactESInfoGetter.GetRecordAsync(item)));

			var contactCollection = Mapper.Map<IEnumerable<Contact>>(contactInfoCollection).ToList();

			if (contactAssignmentInfoCollection.Any())
			{
				var inquiryData = (await _contactsDAL.GetInquiryDataByIdContactsAsync(
						contactAssignmentInfoCollection.Select(item => new IntValueInfo {Value = item.IdContact})))
					.ToDictionary(item => item.IdContact, item => item);

				if (inquiryData.Any())
				{
					foreach (var contact in contactAssignmentInfoCollection.Where(c => inquiryData.ContainsKey(c.IdContact)))
					{
						contact.InquiryInfo = inquiryData[contact.IdContact].InquiryInfo;
						var record = await _metadataMapperFactory.LeadTypeMetadataMapper.GetRecordByMetadataKeyAsync(contact.Source);

						if (record != null)
						{
							contact.Source = record.Name;
						}
					}
				}
			}

			var contactAssignments = Mapper.Map<IEnumerable<ContactAssignment>>(contactAssignmentInfoCollection);

			await _contactCollectionCityRealtyClearingCenterConsultantProcessor.ProcessAsync(contactCollection, contactAssignments);

			foreach (var contactAssignment in contactAssignments)
			{
				contactAssignment.DateAssigned = _timeZoneBL.ConvertToLocalDateTime(contactAssignment.DateAssigned, user.UTCOffsetMinutes) ?? DateTime.Today;
				contactAssignment.ConsultantDateAssigned = _timeZoneBL.ConvertToLocalDateTime(contactAssignment.ConsultantDateAssigned, user.UTCOffsetMinutes) ?? DateTime.Today;
			}

			return new Tuple<IEnumerable<ContactAssignment>, int>(contactAssignments, contactESInfoTuple.Item2);
		}
	}
}
