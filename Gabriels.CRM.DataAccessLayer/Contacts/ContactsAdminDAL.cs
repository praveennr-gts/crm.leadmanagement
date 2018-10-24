using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;

namespace Gabriels.CRM.DataAccessLayer.Contacts
{
	partial class ContactsDAL 
	{
		public async Task<IEnumerable<int>> GetAllContactsIdsAsync()
		{
			return await QueryAsync<int>("usp_Admin_GetAllContactIds");
		}
	}
}
