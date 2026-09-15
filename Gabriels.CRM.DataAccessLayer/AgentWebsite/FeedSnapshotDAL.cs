using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.AgentWebsite
{
	public class FeedSnapshotDAL : BaseDataAccessLayer, IFeedSnapshotDAL
	{
		public FeedSnapshotDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<IEnumerable<string>> GetLatestSnapshotAsync(int idAppUser, bool isAgent)
		{
			var idListings = (await QueryAsync<string>("usp_CRM_MediaCarouselSync_GetLatestSnapshot", new
			{
				IdAppUser = idAppUser,
				IsAgent = isAgent,
				SnapshotDate = DateTime.UtcNow.Date
			})).ToList();

			// No rows at all means no snapshot has ever been taken for this user - the caller must
			// treat that as a first run. A snapshot that exists but was empty comes back as a single
			// NULL marker row, which filters down to an empty (but not null) collection.
			if (!idListings.Any())
			{
				return null;
			}

			return idListings.Where(idListing => !string.IsNullOrWhiteSpace(idListing)).ToList();
		}

		public async Task<int> SaveSnapshotAsync(int idAppUser, bool isAgent,
			DateTime snapshotDate, IEnumerable<string> idListings)
		{
			var snapshotInfos = (idListings ?? new List<string>())
				.Where(idListing => !string.IsNullOrWhiteSpace(idListing))
				.Distinct(StringComparer.OrdinalIgnoreCase)
				.Select(idListing => new FeedSnapshotInfo { IdListing = idListing })
				.ToList();

			return await ExecuteAsync("usp_CRM_MediaCarouselSync_SaveSnapshot", new
			{
				IdAppUser = idAppUser,
				IsAgent = isAgent,
				SnapshotDate = snapshotDate.Date,
				IdListings = snapshotInfos.AsTableValuedParameter(
					TVPType.FeedSnapshot, TVPColumnDefinition.FeedSnapshot)
			});
		}

		public async Task<int> PurgeSnapshotsAsync(DateTime cutoffDate)
			=> await ExecuteAsync("usp_CRM_MediaCarouselSync_PurgeSnapshots", new
			{
				CutoffDate = cutoffDate.Date
			});
	}
}
