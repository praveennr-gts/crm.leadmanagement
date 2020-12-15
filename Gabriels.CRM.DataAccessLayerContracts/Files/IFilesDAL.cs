using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Files;

namespace Gabriels.CRM.DataAccessLayerContracts.Files
{
	[Intercept(InterceptorService.Security)]
	public interface IFilesDAL
	{
		Task<IEnumerable<UploadedFileInfo>> GetFilesAsync(int idAppUserContext, int idFileType, string tag, int? idParentFile, string idListing);

		Task<IEnumerable<string>> GetFileTagsAsync(int idAppUserContext, int idFileType);
	}
}