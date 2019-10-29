using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.ESUp.Migration.Base;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.ESUp.Migration._4._21._1
{
	public class _20191024_01_migrate_accounthierarchy : BaseMigrationCode
	{
		public override async Task<IEnumerable<dynamic>> GetContactsInfoAsync()
		{
			var results = await sqlDAL.QueryAsync<dynamic>(@"
SELECT C.IdContact, SubscribedToEmails, DateCreated, DateModified, Birthday, Anniversary, PurchaseDate,  
(SELECT TOP 1 DateLastActive FROM dbo.Lead WHERE IdContact = C.IdContact ORDER BY DateAssigned DESC) AS DateLastActive,
(SELECT TOP 1 DateAssigned FROM dbo.Lead WHERE IdContact = C.IdContact ORDER BY DateAssigned DESC) AS DateAssigned,
(SELECT TOP 1 [Key] FROM dbo.Configuration_ContactStatus WHERE IdContactStatus = C.IdContactStatus) AS ContactStatus
FROM Contact C
WHERE C.Active = 1", commandType: System.Data.CommandType.Text);

			return results;
		}

		public override async Task ProcessContact(dynamic contact)
		{
			var contactESInfo = new ContactESInfo()
			{
				Id = contact.IdContact,
				IsSubscribedToEmails = contact.SubscribedToEmails ?? true,
				Date = new DateContainerESInfo()
				{
					DateCreated = contact.DateCreated ?? DateTime.Today,
					DateModified = contact.DateModified ?? DateTime.Today,
					Birthday = contact.Birthday ?? DateTime.Today,
					Anniversary = contact.Anniversary ?? DateTime.Today,
					PurchaseDate = contact.PurchaseDate ?? DateTime.Today,
					LastActive = contact.DateLastActive ?? DateTime.Today,
					DateAssigned = contact.DateAssigned ?? DateTime.Today
				},
				ContactStatus = contact.ContactStatus
			};

			await esDAL.UpdatePartialAsync<ContactESInfo>(contact.IdContact, contactESInfo);
		}
	}
}
