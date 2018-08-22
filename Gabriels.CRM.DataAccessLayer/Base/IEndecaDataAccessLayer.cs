using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.LeadCore.Utilities;

namespace Gabriels.CRM.DataAccessLayer.Base
{
	internal interface IEndecaDataAccessLayer
	{
		Task<IEnumerable<Dictionary<string, string>>> GetEndecaRecordsAsync(int idWebsite, IEnumerable<string> ids, IEnumerable<string> attributes, Pipeline pipeline);

		Task<Tuple<IEnumerable<Dictionary<string, string>>, long>> GetEndecaFilteredListingsAsync(int idWebsite, decimal? minPrice, decimal? maxPrice, int? bedrooms, int? bathrooms, IEnumerable<long> refinements, IEnumerable<string> attributes, int recordsFrom, int recordsTo);
	}
}