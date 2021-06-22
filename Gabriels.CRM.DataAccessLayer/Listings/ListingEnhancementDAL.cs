using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Listings;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Listings;

namespace Gabriels.CRM.DataAccessLayer.Listings
{
	public class ListingEnhancementDAL : BaseDataAccessLayer, IListingEnhancementDAL
	{
		public ListingEnhancementDAL(ICRMListingsSqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<int> EnhanceListingAsync(string idListing, string ipAddress, IEnumerable<TypeMultimediaInfo> multimedia, string commentsLong, string idAccount, int idAccountGroup, int idAppUser)
		{
			return await ExecuteAsync("usp_EnhanceListing_Multimedia", new
			{
				IdAppUser = idAppUser,
				IpAddress = ipAddress,
				IdAccountgroup = idAccountGroup,
				IdAccount = idAccount,
				IdListing = idListing,
				CommentsLong = commentsLong,
				LM =
					(multimedia ?? new List<TypeMultimediaInfo>()).AsTableValuedParameter(TVPType.TypeMultimedia,
						TVPColumnDefinition.TypeMultimedia)
			});
		}

	}
}
