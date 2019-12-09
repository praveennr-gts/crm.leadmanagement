using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.Enums;
using LeadCore.Utilities.EndecaSort;

namespace Gabriels.CRM.DataAccessLayer.Base.Contracts
{
	internal interface IEndecaDataAccessLayer
	{
		Task<IEnumerable<Dictionary<string, string>>> GetEndecaRecordsAsync(int idWebsite, IEnumerable<string> ids, IEnumerable<string> attributes, PipelineType pipelineType);

		Task<Tuple<IEnumerable<Dictionary<string, string>>, long>> GetEndecaFilteredListingsAsync(int idWebsite, string accountHierarchy, ListingsQueryType listingsQueryAccountFilterType, decimal? minPrice, decimal? maxPrice, int? bedrooms, int? bathrooms, IEnumerable<long> refinements, IEnumerable<string> attributes, int recordsFrom, int recordsTo, IEnumerable<IEndecaSort> sorts = null);
	}
}