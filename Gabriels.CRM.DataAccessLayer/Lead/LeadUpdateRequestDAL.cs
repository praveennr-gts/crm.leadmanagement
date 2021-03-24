using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using Gabriels.CRM.DataAccessLayerContracts.Lead;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Lead
{
	class LeadUpdateRequestDAL : BaseDataAccessLayer, ILeadUpdateRequestDAL
	{
		public LeadUpdateRequestDAL(ISqlConfigurationProvider sqlConfigurationProvider, IQueryStatsMessageProvider queryStatsMessageProvider)
				: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public async Task<int> RequestLeadUpdateAsync(int idAppUser, int idLead, string comments)
		{
			return await ExecuteAsync("usp_CRM_RequestLeadUpdate", new { 
				IdLead = idLead,
				IdAppUser = idAppUser,
				Comments = comments
			});
		}
		public async Task<int> ReplyToLeadUpdateRequestAsync(int idAppUser, int idLead, int idLeadActivity, string comments)
		{
			return await ExecuteAsync("usp_CRM_ReplyToLeadUpdateRequest", new
			{
				IdLead = idLead,
				IdAppUser = idAppUser,
				Comments = comments,
				IdLeadActivity = idLeadActivity

			});
		}
	}
}
