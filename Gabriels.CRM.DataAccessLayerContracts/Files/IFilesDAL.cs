using Autofac.Extras.DynamicProxy;
using Gabriels.CRM.Common.Interceptors.Setup;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Files;
using Gabriels.CRM.DataAccessLayer.Entities.Sharing;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayerContracts.Files
{
	[Intercept(InterceptorService.Security)]
	public interface IFilesDAL
	{
		Task<IEnumerable<UploadedFileInfo>> GetFilesAsync(int idAppUserContext, IEnumerable<IntValueInfo> idFileTypes,
			string tag, int? idParentFile, string idListing, bool checkForSubfolders, string searchTerm);

		Task<IEnumerable<string>> GetFileTagsAsync(int idAppUserContext, IEnumerable<IntValueInfo> idFileTypes);

		Task<UploadedFileInfo> CreateFileAsync(int idAppUserContext, int idFileType, int idParentFile, string fileName,
			string url, string tag, string idListing);

		Task<int> UpdateFileAsync(int idAppUserContext, int idFile, int idParentFile, string idAgent, string fileName,
			string tag, string idListing);

		Task<int> DeleteFileAsync(int idFile);

		Task<IEnumerable<UploadedProtectedFileInfo>> GetProtectedFilesAsync(int idAppUserContext, int idFileType,
			string idSource);

		Task<int> UpdateProtectedFileAsync(int idFile, int idDocumentType);

		Task<int> DeleteProtectedFileAsync(int idFile);

		Task<ShareOptionInfo> GetFileShareOptionAsync(int idAppUserContext, int idFile);

		Task<IEnumerable<SharingRuleInfo>> GetFileSharingRulesAsync(int idAppUserContext, int idFile);

		Task<int> SaveFileShareOptionAsync(int idAppUserContext, int idFile, bool isShared, IEnumerable<IntValueInfo> sharedIdAppUsers, IEnumerable<SharingRuleInfo> sharingRules);
	}
}
