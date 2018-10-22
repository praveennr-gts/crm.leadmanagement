using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Entities.Contacts;

namespace Gabriels.CRM.DataAccessLayer.Contacts
{
	partial class ContactsDAL 
	{
		public Task<IEnumerable<int>> GetAllContactsIds()
		{
			throw new System.NotImplementedException();
		}

		public Task<ContactInfo> GetContactById(int id)
		{
			throw new System.NotImplementedException();
		}
	}
}
