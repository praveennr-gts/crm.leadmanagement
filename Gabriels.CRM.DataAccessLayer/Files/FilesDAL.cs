using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Files;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Files;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Files
{
	class FilesDAL : BaseDataAccessLayer, IFilesDAL
	{
		public FilesDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<IEnumerable<UploadedFileInfo>> GetFilesAsync(int idAppUserContext, int idFileType, string tag, int? idParentFile, string idListing)
		{
			var uploadedFiles = await QueryAsync<dynamic>("usp_File_GetFiles",
				new
				{
					IdAppUserContext = idAppUserContext, 
					IdFileType = idFileType, 
					Tag = tag,
					IdParentFile = idParentFile,
					IdListing = idListing
				});
			return Slapper.AutoMapper.MapDynamic<UploadedFileInfo>(uploadedFiles);
		}

		public async Task<IEnumerable<string>> GetFileTagsAsync(int idAppUserContext, int idFileType)
		{
			return await QueryAsync<string>("usp_Configuration_FileTag", new { IdAppUserContext = idAppUserContext, IdFileType = idFileType });
		}
	}
}