using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Files;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Files;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;

namespace Gabriels.CRM.DataAccessLayer.Files
{
	class FilesDAL : BaseDataAccessLayer, IFilesDAL
	{
		public FilesDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<IEnumerable<UploadedFileInfo>> GetFilesAsync(int idAppUserContext, int idFileType, string tag)
		{
			return await QueryAsync<UploadedFileInfo>("usp_File_GetFiles_test", new { IdAppUserContext = idAppUserContext, IdFileType = idFileType, Tag = tag });
		}

		public async Task<IEnumerable<string>> GetFileTagsAsync(int idAppUserContext, int idFileType)
		{
			return await QueryAsync<string>("usp_Configuration_FileTag_Test", new { IdAppUserContext = idAppUserContext, IdFileType = idFileType });
		}
	}
}