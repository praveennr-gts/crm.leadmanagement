using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.BusinessLayer.Entities.Files;
using Gabriels.CRM.BusinessLayer.Entities.Sharing;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.Files
{
	public interface IFilesBL
	{
		Task<IEnumerable<UploadedFile>> GetFilesAsync(IEnumerable<int> idFileTypes, string tag, int? idParentFile,
			string idListing = "", bool checkForSubfolders = false, string searchTerm = null);

		Task<IEnumerable<string>> GetFileTagsAsync(IEnumerable<int> idFileTypes);

		Task<UploadedFile> CreateFileAsync(int idFileType, int idParentFile, string fileName, string url, string tag,
			string idListing = "");

		Task<bool> UpdateFileAsync(int idFile, int idParentFile, string idAgent, string fileName, string tag,
			string idListing = "");

		Task<bool> DeleteFileAsync(int idFile);

		Task<IEnumerable<UploadedProtectedFile>> GetProtectedFilesAsync(int idFileType, string idSource);

		Task<bool> UpdateProtectedFileAsync(int idFile, int idDocumentType);

		Task<bool> DeleteProtectedFileAsync(int idFile);

		Task<ShareOption> GetFileShareOptionAsync(int idAppUser, int idFile);

		Task<IEnumerable<SharingRule>> GetFileSharingRulesAsync(int idFile);

		Task<int> SaveFileShareOptionAsync(int idFile, bool isShared, IEnumerable<IntValue> sharedIdAppUsers, IEnumerable<SharingRule> sharingRules);
	}
}
