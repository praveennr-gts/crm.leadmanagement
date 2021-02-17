using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using Gabriels.CRM.ESUp.Migration.Base;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Gabriels.CRM.Common.Constants;

namespace Gabriels.CRM.ESUp.Migration._6._18._0
{
	public class _20210217_01_migrate_consultantname : BaseMigrationCode
	{
		public override async Task<IEnumerable<dynamic>> GetContactsInfoAsync()
		{
			var results = await sqlDAL.QueryAsync<dynamic>(@"
SELECT 
	C.IdContact,
	(SELECT '|' + CAST(IdAppUser AS NVARCHAR(100))+',' + CAST(ISNULL(IdAgent, '') AS NVARCHAR(100))+',' + CAST(AssignmentType AS NVARCHAR(100)) )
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
				Id = contact.IdContact
			};

			
			if (contact.SecondaryOwners != null)
			{
				List<SecondaryOwnerESInfo> secondaryOwnerESInfos = new List<SecondaryOwnerESInfo>();

				string secondaryOwners = contact.SecondaryOwners;
				var secondaryOwnerList = secondaryOwners.Split(new[] { "|" }, StringSplitOptions.RemoveEmptyEntries);

				foreach (var secondaryOwnerString in secondaryOwnerList)
				{
					var secondaryOwnerParts = secondaryOwnerString.Split(',');

					var secondaryOwner = new SecondaryOwnerESInfo
					{
						IdAppUser = int.Parse(secondaryOwnerParts[0]),
						IdAgent = secondaryOwnerParts[1],
						AssignmentType = secondaryOwnerParts[2]
					};

					secondaryOwnerESInfos.Add(secondaryOwner);
				}

				var idAppUser = secondaryOwnerESInfos[0].IdAppUser;
				if (secondaryOwnerESInfos.Count > 1)
				{
					var selectedSecOwner = secondaryOwnerESInfos.FirstOrDefault(item => item.AssignmentType == SecondaryOwnerAssignmentType.CityRealty && !string.IsNullOrEmpty(item.IdAgent));
					if (selectedSecOwner != null)
					{
						idAppUser = selectedSecOwner.IdAppUser;
					}
					else
					{
						selectedSecOwner = secondaryOwnerESInfos.FirstOrDefault(item => item.AssignmentType == SecondaryOwnerAssignmentType.CityRealty && string.IsNullOrEmpty(item.IdAgent));
						if (selectedSecOwner != null)
						{
							idAppUser = selectedSecOwner.IdAppUser;
						}
						else
						{
							selectedSecOwner = secondaryOwnerESInfos.FirstOrDefault(item => item.AssignmentType == SecondaryOwnerAssignmentType.ClearingCenter && !string.IsNullOrEmpty(item.IdAgent));
							if (selectedSecOwner != null)
							{
								idAppUser = selectedSecOwner.IdAppUser;
							}
						}
					}
				}

				var fullName = await sqlDAL.QueryFirstOrDefaultAsync<dynamic>($"SELECT FirstName + ' ' + LastName AS FullName FROM dbo.vw_AppUser_AppUserContexts WHERE IdAppUser = {idAppUser}", commandType: System.Data.CommandType.Text);

				var consultantName = ((string)fullName).Trim();

				contactESInfo.Consultant = consultantName;
			}

			await esDAL.UpdatePartialAsync<ContactESInfo>(contact.IdContact, contactESInfo);
		}
	}
}
