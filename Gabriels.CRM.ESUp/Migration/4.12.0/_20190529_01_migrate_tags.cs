using System;
using Gabriels.CRM.DataAccessLayer.Entities.ContactsES;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.ESUp.Migration.Base;

namespace Gabriels.CRM.ESUp.Migration._4._12._0
{
    public class _20190529_01_migrate_tags : BaseMigrationCode
    {
        public override async Task<IEnumerable<dynamic>> GetContactsInfoAsync()
        {
            var results = await sqlDAL.QueryAsync<dynamic>(@"SELECT * FROM 															
															(SELECT C.IdContact,
                                                                (SELECT ',' + convert(VARCHAR(MAX), CF.[Key])
                                                                FROM CONTACTTAG CT INNER JOIN Configuration_Tags CF ON
                                                                CT.IdTag = CF.IdTag
                                                                WHERE CT.IdContact = C.IdContact
                                                                FOR XML PATH('')) AS Tags
                                                            FROM Contact C ) TMP
                                                            where TMP.Tags IS NOT NULL", commandType: System.Data.CommandType.Text);

            return results;
        }

        public override async Task ProcessContact(dynamic contact)
        {
            var contactESInfo = new ContactESInfo();
            contactESInfo.Tags = !String.IsNullOrEmpty(contact.Tags) ? new List<string>(contact.Tags.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries)).ToList() : null;
            await esDAL.UpdatePartialAsync<ContactESInfo>(contact.IdContact, contactESInfo);
        }
    }
}

