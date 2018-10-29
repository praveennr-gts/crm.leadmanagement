using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Contacts
{
	partial class ContactsDAL 
	{
		public async Task<IEnumerable<int>> GetContactsIdsAsync(int pageNumber, int recordsPerPage)
		{
			return await QueryAsync<int>("usp_Admin_GetContactIds", new { PageNumber = pageNumber , RecordsPerPage = recordsPerPage});
		}
	}
}
