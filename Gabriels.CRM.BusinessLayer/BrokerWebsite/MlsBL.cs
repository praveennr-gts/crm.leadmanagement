using Gabriels.CRM.BusinessLayer.Base;
using Gabriels.CRM.BusinessLayer.Entities.Account;
using Gabriels.CRM.BusinessLayer.Entities.BrokerWebsite;
using Gabriels.CRM.BusinessLayer.Entities.Common;
using Gabriels.CRM.Common.Authorization;
using Gabriels.CRM.DataAccessLayer.Entities.Common;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.BrokerWebsite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.BusinessLayer.BrokerWebsite
{
	public class MlsBL : BaseBL, IMlsBL
	{
		private readonly IMlsDAL _mlsDAL;
		private readonly ApplicationUser _user;
		private readonly IBrokerProxyBL _brokerProxyBL;
		private readonly IElasticSearchConfigurationProvider _elasticSearchConfigurationProvider;

		public MlsBL(IMlsDAL mlsDAL, IApplicationUserProvider applicationUserProvider, IBrokerProxyBL brokerProxyBL,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider)
		{
			_mlsDAL = mlsDAL;
			_user = applicationUserProvider.GetApplicationUser();
			_brokerProxyBL = brokerProxyBL;
			_elasticSearchConfigurationProvider = elasticSearchConfigurationProvider;
		}

		public async Task<bool> AddOfficeAsync(int idMLS, List<StringValue> idOffices)
			=> await _mlsDAL.SaveOfficeAsync(_user.IdAppUser, idMLS, 
				Mapper.Map<List<StringValueInfo>>(idOffices), true) > 0;

		public async Task<bool> DeleteOfficeAsync(string idOffice)
		{
			var idOffices = new List<StringValueInfo>
			{
				new StringValueInfo { Value = idOffice }
			};

			return await _mlsDAL.SaveOfficeAsync(_user.IdAppUser, null, idOffices, null, true) > 0;
		}

		public async Task<bool> UpdateOfficeAsync(int idMLS, string idOffice, bool officeStatus)
		{
			var idOffices = new List<StringValueInfo>
			{
				new StringValueInfo { Value = idOffice }
			};

			return await _mlsDAL.SaveOfficeAsync(_user.IdAppUser, idMLS, idOffices, officeStatus) > 0;
		}

		public async Task<bool> UpdateOfficeStatusAsync(string idOffice, bool officeStatus)
		{
			var idOffices = new List<StringValueInfo>
			{
				new StringValueInfo { Value = idOffice }
			};

			return await _mlsDAL.SaveOfficeAsync(_user.IdAppUser, null, idOffices, officeStatus) > 0;
		}

		public async Task<bool> SaveMlsAsync(int idMls, string mlsName, bool isNewMls)
			=> await _mlsDAL.SaveMlsAsync(_user.Website.IdWebsite, idMls, mlsName, isNewMls) > 0 &&
			   _elasticSearchConfigurationProvider.ClearCache();

		public async Task<bool> DeleteMlsAsync(int idMls)
			=> await _mlsDAL.DeleteMlsAsync(_user.Website.IdWebsite, idMls) > 0 &&
			   _elasticSearchConfigurationProvider.ClearCache();

		public async Task<bool> SetMlsActiveStatusAsync(int idMls, bool isActive)
			=> await _mlsDAL.SetMlsActiveStatusAsync(_user.Website.IdWebsite, idMls, isActive) > 0 &&
			   _elasticSearchConfigurationProvider.ClearCache();

		public async Task<bool> SetMlsAsApprovedAsync(string adminAPIUrl, int idWebsite, int idMls)
			=> await IsMlsApproved(adminAPIUrl, idWebsite, idMls) &&
			   await _mlsDAL.SetMlsAsApprovedAsync(idWebsite, idMls) > 0 &&
			   _elasticSearchConfigurationProvider.ClearCache();

		/// <summary>
		/// Check Admin API if (idWebsite, idMLS) return an approved MLS
		/// </summary>
		/// <param name="adminAPIUrl"></param>
		/// <param name="idWebsite"></param>
		/// <param name="idMls"></param>
		/// <returns></returns>
		/// <exception cref="NotImplementedException"></exception>
		public async Task<bool> IsMlsApproved(string adminAPIUrl, int idWebsite, int idMls)
			=> string.Equals(await _brokerProxyBL.GetMlsApprovalStatusAsync(adminAPIUrl, idWebsite, idMls),
				"Approved", StringComparison.InvariantCultureIgnoreCase);

		public async Task<IEnumerable<Mls>> GetMLSWithoutSelectedOfficesAsync()
		{
			var mlsInfo = await _mlsDAL.GetMLSWithoutSelectedOfficesAsync(_user.IdAppUser);
			return Mapper.Map<IEnumerable<Mls>>(mlsInfo);
		}
	}
}
