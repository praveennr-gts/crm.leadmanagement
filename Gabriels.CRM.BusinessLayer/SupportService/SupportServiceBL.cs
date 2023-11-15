using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.SupportService;
using Gabriels.CRM.DataAccessLayer.Entities.SupportService;
using Gabriels.CRM.DataAccessLayerContracts.SupportService;
using Nest;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.SupportService
{
	public class SupportServiceBL : BaseBL, ISupportServiceBL
	{
		private readonly ISupportServiceDAL _supportServiceDAL;

		public SupportServiceBL(ISupportServiceDAL supportServiceDAL)
		{
			_supportServiceDAL = supportServiceDAL;
		}

		private static Dictionary<string, string> MapTypeInfoToDictionary(IEnumerable<TypeInfo> typeInfos)
		{
			var infos = typeInfos?.ToList();
			if (infos?.Any() != true)
			{
				return new Dictionary<string, string>();
			}

			var types = new Dictionary<string, string>();
			foreach (var type in infos)
			{
				if (!types.ContainsKey(type.Id))
				{
					types.Add(type.Id, type.Value);
				}
			}

			return types;
		}

		public async Task<TicketsConfiguration> GetTicketsConfigurationAsync(int idAppUser)
		{
			var ticketConfiguration = Mapper.Map<TicketsConfiguration>(
				await _supportServiceDAL.GetTicketsManagerAsync(idAppUser));

			var typeInfos = Mapper.Map<IEnumerable<TypeInfo>>(
				(await _supportServiceDAL.GetProductTypesAsync(idAppUser)).ToList());
			ticketConfiguration.ProductTypes = MapTypeInfoToDictionary(typeInfos);

			typeInfos = Mapper.Map<IEnumerable<TypeInfo>>(
				(await _supportServiceDAL.GetTicketTypesAsync(idAppUser)).ToList());
			ticketConfiguration.TicketTypes = MapTypeInfoToDictionary(typeInfos);

			typeInfos = Mapper.Map<IEnumerable<TypeInfo>>(
				(await _supportServiceDAL.GetTicketStatusTypesAsync(idAppUser)).ToList());
			ticketConfiguration.StatusTypes = MapTypeInfoToDictionary(typeInfos);

			typeInfos = Mapper.Map<IEnumerable<TypeInfo>>(
				(await _supportServiceDAL.GetTicketCostTypesAsync(idAppUser)).ToList());
			ticketConfiguration.CostTypes = MapTypeInfoToDictionary(typeInfos);

			return ticketConfiguration;
		}

		public async Task<bool> SetTicketsConfigurationAsync(TicketsConfiguration ticketConfiguration)
		{
			var ticketConfigurationInfo = Mapper.Map<TicketsConfigurationInfo>(ticketConfiguration);
			return await _supportServiceDAL.SetTicketsManagerAsync(ticketConfigurationInfo) > 0;
		}

		public async Task<IEnumerable<Ticket>> GetTicketsAsync(int idAppUser, int start, int count, string type,
			string sortColumn, string sortMode, string searchKey)
		{
			var result = await _supportServiceDAL.GetTicketsAsync(idAppUser, start, count, type,
				sortColumn, sortMode, searchKey);
			return Mapper.Map<IEnumerable<Ticket>>(result);
		}

		public async Task<object> GetTicketAsync(int idAppUser, int idTicket)
		{
			var result = await _supportServiceDAL.GetTicketByIdAsync(idAppUser, idTicket);
			throw new System.NotImplementedException();
		}

		public async Task<object> SearchTicket(int idAppUser, string searchKey)
		{
			var result = await _supportServiceDAL.GetTicketByIdAsync(idAppUser, idAppUser);
			throw new System.NotImplementedException();
		}

		public async Task<bool> CreateTicket(int idAppUser, string idProduct, string idType, string title, string comment, string attachName,
			string attachUrl)
		{
			var result = await _supportServiceDAL.GetTicketByIdAsync(idAppUser, idAppUser);
			throw new System.NotImplementedException();
		}
	}                                                                                                                                                                                                              
}
