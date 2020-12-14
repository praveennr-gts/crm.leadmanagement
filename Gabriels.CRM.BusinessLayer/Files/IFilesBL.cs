using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Files;

namespace Gabriels.CRM.BusinessLayer.Files
{
	public interface IFilesBL
	{
		Task<IEnumerable<UploadedFile>> GetFilesAsync(int idFileType, string tag, int? idParentFile, string idListing = "");

		Task<IEnumerable<string>> GetFileTagsAsync(int idFileType);
	}
}