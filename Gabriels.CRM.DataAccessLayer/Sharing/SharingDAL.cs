using Gabriels.CRM.Common.Logging;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Sharing;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Sharing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gabriels.CRM.Common.Entities.Enums;

namespace Gabriels.CRM.DataAccessLayer.Sharing
{
	class SharingDAL : BaseDataAccessLayer, ISharingDAL
	{
		public SharingDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
				: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}
		public async Task<ShareOptionInfo> GetShareOptionResultAsync(string storedProcedure, object parameters)
		{
			var result = new ShareOptionInfo();
			try
			{
				var resultSets = await QueryMultipleAsync<int, dynamic>(storedProcedure, parameters);

				var shareType = resultSets.Item1.FirstOrDefault();
				if (Enum.IsDefined(typeof(ShareType), shareType))
				{
					result.Type = (ShareType)shareType;
				}
				else
				{
					throw new CRMException("Invalid ShareType value.");
				}

				result.Users = Slapper.AutoMapper.MapDynamic<ShareUserInfo>(resultSets.Item2).ToList();
			}
			catch (Exception ex)
			{
				throw new CRMException(QueryStatsMessageProvider.GetStatsMessage(storedProcedure, parameters), ex);
			}

			ExceptionLogger.LogInfo(new CRMException(QueryStatsMessageProvider.GetStatsMessage(storedProcedure, parameters)));

			return result;
		}

		public async Task<ShareOptionInfo> GetTemplateShareOptionResultAsync(string storedProcedure, object parameters)
		{
			var result = new ShareOptionInfo();
			try
			{
				var resultSets = await QueryMultipleAsync<int, dynamic, int>(storedProcedure, parameters);

				var shareType = resultSets.Item1.FirstOrDefault();
				if (Enum.IsDefined(typeof(ShareType), shareType))
				{
					result.Type = (ShareType)shareType;
				}
				else
				{
					throw new CRMException("Invalid ShareType value.");
				}

				result.Users = Slapper.AutoMapper.MapDynamic<ShareUserInfo>(resultSets.Item2).ToList();
				result.IsUserAll = resultSets.Item3.FirstOrDefault();
			}
			catch (Exception ex)
			{
				throw new CRMException(QueryStatsMessageProvider.GetStatsMessage(storedProcedure, parameters), ex);
			}

			ExceptionLogger.LogInfo(new CRMException(QueryStatsMessageProvider.GetStatsMessage(storedProcedure, parameters)));

			return result;
		}
	}
}
