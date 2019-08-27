using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Gabriels.CRM.Common.Enums;

namespace ListingService.Models
{
	public interface IListings
	{
		Task<ProcessResult> GetListings(int idAccountGroup, int idWebsite, Dictionary<string, object> filters, string[] fields, ElasticSearchType type);
	}
}
