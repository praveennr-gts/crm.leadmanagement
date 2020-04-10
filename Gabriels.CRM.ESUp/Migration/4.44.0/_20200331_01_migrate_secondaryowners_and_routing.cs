using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.ESUp.Migration.Base;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.ESUp.Migration._4._44._0
{
	public class _20200331_01_migrate_secondaryowners_and_routing : BaseMigrationCode
	{
		public override async Task<IEnumerable<dynamic>> GetContactsInfoAsync()
		{
			var results = await sqlDAL.QueryAsync<dynamic>(@"
SELECT 
	C.IdContact, SubscribedToEmails, IsAssignedThroughRouting, 
	(SELECT '|' + CAST(IdAppUser AS NVARCHAR(100))+',' + CAST(IdAccountGroup AS NVARCHAR(100))+',' + CAST(IdAccount AS NVARCHAR(100))+',' + ISNULL(AccountHierarchy, '') +','+ CAST(ISNULL(IdAgent, '') AS NVARCHAR(100))+',' + CAST(AssignmentType AS NVARCHAR(100)) + ',' + CAST(DateAssigned AS NVARCHAR(100))
                                                                FROM dbo.ContactSecondaryOwners
                                                                WHERE IdContact = C.IdContact
                                                                FOR XML PATH('')) AS SecondaryOwners
	
FROM Contact C
WHERE C.Active = 1 AND EXISTS(SELECT * FROM dbo.ContactSecondaryOwners WHERE IdContact = C.IdContact)
", commandType: System.Data.CommandType.Text);

			return results;
		}

		public override async Task ProcessContact(dynamic contact)
		{
			var contactESInfo = new ContactESInfo
			{
				Id = contact.IdContact,
				IsSubscribedToEmails = contact.SubscribedToEmails ?? true,
				IsAssignedThroughRouting = contact.IsAssignedThroughRouting ?? false
			};

			
			if (contact.SecondaryOwners != null)
			{
				List<SecondaryOwnerESInfo> secondaryOwnerESInfos = new List<SecondaryOwnerESInfo>();

				string stringValue = contact.SecondaryOwners;
				var stringValueList = stringValue.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries);

				foreach (var item in stringValueList)
				{
					var parts = item.Split(',');

					var secondaryOwner = new SecondaryOwnerESInfo
					{
						IdAppUser = int.Parse(parts[0]),
						IdAccountGroup = int.Parse(parts[1]),
						IdAccount = int.Parse(parts[2]),
						AccountHierarchy = parts[3],
						IdAgent = parts[4],
						AssignmentType = parts[5],
						DateAssigned = !string.IsNullOrEmpty(parts[6]) ? DateTime.Parse(parts[6]) : DateTime.Today
					};

					secondaryOwnerESInfos.Add(secondaryOwner);
				}

				contactESInfo.SecondaryOwners = secondaryOwnerESInfos;
			}

			await esDAL.UpdatePartialAsync<ContactESInfo>(contact.IdContact, contactESInfo);
		}
	}
}
