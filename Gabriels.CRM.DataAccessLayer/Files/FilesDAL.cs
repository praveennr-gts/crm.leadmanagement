using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayer.Entities.Files;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Files;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Files
{
	class FilesDAL : BaseDataAccessLayer, IFilesDAL
	{
		public FilesDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<IEnumerable<UploadedFileInfo>> GetFilesAsync(int idAppUserContext,
			IEnumerable<IntValueInfo> idFileTypes, string tag, int? idParentFile, string idListing,
			bool checkForSubfolders, string searchTerm)
		{
			var uploadedFiles = await QueryAsync<dynamic>("usp_File_GetFiles", new
			{
				IdAppUserContext = idAppUserContext,
				IdFileType = (idFileTypes ?? new List<IntValueInfo>()).AsTableValuedParameter(
					TVPType.Int, TVPColumnDefinition.IntType),
				Tag = tag,
				IdParentFile = idParentFile,
				IdListing = idListing,
				CheckForSubfolders = checkForSubfolders,
				SearchTerm = searchTerm
			});
			return Slapper.AutoMapper.MapDynamic<UploadedFileInfo>(uploadedFiles);
		}

		public async Task<IEnumerable<string>> GetFileTagsAsync(int idAppUserContext,
			IEnumerable<IntValueInfo> idFileTypes)
		{
			return await QueryAsync<string>("usp_Configuration_FileTag", new
			{
				IdAppUserContext = idAppUserContext,
				IdFileType = (idFileTypes ?? new List<IntValueInfo>()).AsTableValuedParameter(
					TVPType.Int, TVPColumnDefinition.IntType),
			});
		}

		public async Task<UploadedFileInfo> CreateFileAsync(int idAppUserContext, int idFileType, int idParentFile,
			string fileName, string url, string tag, string idListing)
		{
			return await QueryFirstOrDefaultAsync<UploadedFileInfo>("usp_File_CreateFile", new
			{
				IdAppUserContext = idAppUserContext,
				IdFileType = idFileType,
				IdParentFile = idParentFile,
				FileName = fileName,
				Url = url,
				Tag = tag,
				IdListing = idListing
			});
		}

		public async Task<int> UpdateFileAsync(int idAppUserContext, int idFile, int idParentFile, string idAgent,
			string fileName, string tag, string idListing)
		{
			return await ExecuteAsync("usp_File_UpdateFile", new
			{
				IdAppUserContext = idAppUserContext,
				IdFile = idFile,
				IdParentFile = idParentFile,
				IdAgent = idAgent,
				FileName = fileName,
				Tag = tag,
				IdListing = idListing
			});
		}

		public async Task<int> DeleteFileAsync(int idFile)
		{
			return await ExecuteAsync("usp_File_DeleteFile", new
			{
				IdFile = idFile
			});
		}

		public async Task<IEnumerable<UploadedProtectedFileInfo>> GetProtectedFilesAsync(int idAppUserContext,
			int idFileType, string idSource)
		{
			var result = await QueryAsync<dynamic>("usp_File_GetProtectedFiles", new
			{
				IdAppUserContext = idAppUserContext,
				IdFileType = idFileType,
				IdSource = idSource,
			});
			return Slapper.AutoMapper.MapDynamic<UploadedProtectedFileInfo>(result);
		}

		public async Task<int> UpdateProtectedFileAsync(int idFile, int idDocumentType)
		{
			return await ExecuteAsync("usp_GTS_UpdateCustomerDocument", new
			{
				IdFile = idFile,
				IdDocumentType = idDocumentType
			});
		}

		public async Task<int> DeleteProtectedFileAsync(int idFile)
		{
			return await ExecuteAsync("usp_File_DeleteProtectedFile", new
			{
				IdFile = idFile
			});
		}
	}
}

