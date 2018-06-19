using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.DataAccessLayer.Base
{
	internal interface IEndecaDataAccessLayer
	{
		Task<IEnumerable<Dictionary<string, string>>> GetEndecaRecords(int idWebsite, IEnumerable<string> ids, IEnumerable<string> attributes, Pipeline pipeline);
	}
}