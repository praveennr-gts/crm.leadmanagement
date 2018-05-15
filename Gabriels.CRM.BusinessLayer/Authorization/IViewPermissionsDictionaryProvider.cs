using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Authorization;

namespace Gabriels.CRM.BusinessLayer.Authorization
{
	public interface IViewPermissionsDictionaryProvider
	{
		Task<IReadOnlyDictionary<string, View>> GetViewPermissionsDictionaryAsync();
	}
}