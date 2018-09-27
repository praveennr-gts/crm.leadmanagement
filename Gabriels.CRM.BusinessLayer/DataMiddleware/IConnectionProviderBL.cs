using System;
using System.Threading.Tasks;
using Gabriels.CRM.BusinessLayer.Entities.DataMiddleware;
using Gabriels.CRM.BusinessLayer.Entities.Enums;

namespace Gabriels.CRM.BusinessLayer.DataMiddleware
{
	public interface IConnectionProviderBL
	{
		Task<ConnectionDetails> GetConnectionInfoAsync(Int32 idWebsite, PipelineType pipelineType);
	}
}
