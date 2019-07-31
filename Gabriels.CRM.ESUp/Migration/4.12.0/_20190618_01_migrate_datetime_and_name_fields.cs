using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.ESUp.Migration.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.ESUp.Migration._4._12._0
{
	public class _20190618_01_migrate_datetime_and_name_fields : BaseMigrationCode
	{
		public override async Task<IEnumerable<dynamic>> GetContactsInfoAsync()
		{
			var results = await sqlDAL.QueryAsync<dynamic>(@"SELECT C.IdContact,  C.FirstName, C.LastName, DateCreated, DateModified, Birthday, Anniversary, PurchaseDate,  DateLastActive, DateAssigned   
															FROM Contact C LEFT JOIN Lead L 
															ON C.IdContact = L.IdContact WHERE C.Active = 1", commandType: System.Data.CommandType.Text);

			return results;
		}

		public override async Task ProcessContact(dynamic contact)
		{
			var contactESInfo = new ContactESInfo()
			{
				FirstName = contact.FirstName,
				LastName = contact.LastName,
				Date = new DateContainerESInfo
				{
					DateCreated = contact.DateCreated,
					DateModified = contact.DateModified,
					Birthday = contact.Birthday,
					Anniversary = contact.Anniversary,
					PurchaseDate = contact.PurchaseDate,
					LastActive = contact.DateLastActive,
					DateAssigned = contact.DateAssigned,
				}
			};

			await esDAL.UpdatePartialAsync<ContactESInfo>(contact.IdContact, contactESInfo);
		}
	}
}
