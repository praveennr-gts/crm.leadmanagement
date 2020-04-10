using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using Gabriels.CRM.LeadCore.Utilities;
using LeadCore.Utilities.EndecaSort;

namespace Gabriels.CRM.DataAccessLayer.Base
{
	abstract partial class BaseDataAccessLayer
	{
		public async Task<IEnumerable<Dictionary<string, string>>> GetEndecaRecordsAsync(int idWebsite, IEnumerable<string> ids, IEnumerable<string> attributes, PipelineType pipelineType)
		{
			List<string> recordAttributes = null;
			if (attributes != null)
				recordAttributes = attributes.ToList();

			return await Task.FromResult(EndecaUtility.GetRecords(idWebsite, ids.ToList(), recordAttributes, pipelineType));
		}

		public async Task<Tuple<IEnumerable<Dictionary<string, string>>, long>> GetEndecaFilteredListingsAsync(int idWebsite, string accountHierarchy, int listingsQueryAccountFilterType, decimal? minPrice, decimal? maxPrice, int? bedrooms, int? bathrooms, IEnumerable<long> refinements, IEnumerable<string> attributes, int recordsFrom, int recordsTo, IEnumerable<IEndecaSort> sorts = null)
		{
			const int endecaMaxValue = 999000000;

			long totalRecords;
			var listings = EndecaUtility.GetFilteredListings(idWebsite, new List<string>{ accountHierarchy }, listingsQueryAccountFilterType, refinements, null, null, null, out totalRecords,
												minPrice.HasValue ? (double)minPrice.Value : 0, maxPrice.HasValue ? (double)maxPrice.Value : endecaMaxValue,
												0, endecaMaxValue,
												bedrooms ?? 0, bathrooms ?? 0, attributes.ToList(),
												navERecsOffset: recordsFrom, navNumERecs: recordsTo - recordsFrom,
												sorts: sorts);

			return await Task.FromResult(new Tuple<IEnumerable<Dictionary<string, string>>, long>(listings, totalRecords));
		}
	}
}
