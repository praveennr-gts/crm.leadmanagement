using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Billing;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.Billing
{
	public class CustomerInvoiceDAL : BaseDataAccessLayer
	{
		public CustomerInvoiceDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider) 
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}



		/// <summary>
		/// To get all the invoices for the client
		/// </summary>
		/// <param name="idWebsite"></param>
		/// <returns></returns>
		public async Task<IEnumerable<InvoiceInfo>> GetCustomerInvoicesAsync(int idWebsite)
		{
			return await QueryAsync<InvoiceInfo>("usp_GTS_GetCustomerInvoices", new
			{
				IdWebsite = idWebsite
			});
		}

		/// <summary>
		/// To delete an invoice
		/// </summary>
		/// <param name="invoiceId"></param>
		/// <returns></returns>
		public async Task<int> DeleteCustomerInvoiceAsync(int invoiceId)
		{
			return await ExecuteAsync("usp_GTS_DeleteCustomerInvoice", new
			{
				InvoiceId = invoiceId
			});
		}

		/// <summary>
		/// To add an invoice
		/// </summary>
		/// <param name="idWebsite"></param>
		/// <param name="invoiceDate"></param>
		/// <param name="invoiceNo"></param>
		/// <param name="agentsCount"></param>
		/// <param name="notes"></param>
		/// <returns></returns>
		public async Task<int> AddCustomerInvoiceAsync(int idWebsite, DateTime invoiceDate, int invoiceNo,
			int agentsCount, string notes)
		{
			return await ExecuteAsync("usp_GTS_AddCustomerInvoice", new
			{
				IdWebsite = idWebsite,
				InvoiceDate = invoiceDate,
				InvoiceNo = invoiceNo,
				AgentsCount = agentsCount,
				Notes = notes
			});
		}

		/// <summary>
		/// To update an invoice
		/// </summary>
		/// <param name="invoiceId"></param>
		/// <param name="invoiceDate"></param>
		/// <param name="invoiceNo"></param>
		/// <param name="agentsCount"></param>
		/// <param name="notes"></param>
		/// <returns></returns>
		public async Task<int> UpdateCustomerInvoiceAsync(int invoiceId, DateTime invoiceDate, int invoiceNo,
			int agentsCount, string notes)
		{
			return await ExecuteAsync("usp_GTS_UpdateCustomerInvoice", new
			{
				InvoiceId = invoiceId,
				InvoiceDate = invoiceDate,
				InvoiceNo = invoiceNo,
				AgentsCount = agentsCount,
				Notes = notes
			});
		}



		/// <summary>
		/// To get specific invoice header details
		/// </summary>
		/// <param name="invoiceId"></param>
		/// <returns></returns>
		public async Task<InvoiceHeaderDetailInfo> GetCustomerInvoiceByIdAsync(int invoiceId)
		{
			return await QueryFirstOrDefaultAsync<InvoiceHeaderDetailInfo>("usp_GTS_GetCustomerInvoiceById", new
			{
				InvoiceId = invoiceId
			});
		}



		/// <summary>
		/// To add specific invoice details
		/// </summary>
		/// <param name="invoiceId"></param>
		/// <param name="invoiceDetailsType">INT(1-AFFINITY POWERING,2-AFFINITY DEVELOPMENT,3-VELOCITY POWERING,4-VELOCITY DEVELOPMENT,5-DATA MANAGEMENT)</param>
		/// <param name="entryType"></param>
		/// <param name="billingType"></param>
		/// <param name="count"></param>
		/// <param name="cost"></param>
		/// <param name="notes"></param>
		/// <returns></returns>
		public async Task<int> AddCustomerInvoiceDetailsAsync(int invoiceId, int invoiceDetailsType, string entryType,
			string billingType, string count, decimal cost, string notes)
		{
			return await ExecuteAsync("usp_GTS_AddCustomerInvoiceDetails", new
			{
				InvoiceId = invoiceId,
				InvoiceDetailsType = invoiceDetailsType,
				EntryType=entryType,
				BillingType = billingType,
				Count = count,
				Cost = cost,
				Notes = notes
			});
		}

		/// <summary>
		/// To update specific invoice details
		/// </summary>
		/// <param name="invoiceDetailsId"></param>
		/// <param name="entryType"></param>
		/// <param name="billingType"></param>
		/// <param name="count"></param>
		/// <param name="cost"></param>
		/// <param name="notes"></param>
		/// <returns></returns>
		public async Task<int> UpdateCustomerInvoiceDetailsAsync(int invoiceDetailsId, string entryType,
			string billingType, string count, decimal cost, string notes)
		{
			return await ExecuteAsync("usp_GTS_UpdateCustomerInvoiceDetails", new
			{
				InvoiceDetailsId = invoiceDetailsId,
				EntryType = entryType,
				BillingType = billingType,
				Count = count,
				Cost = cost,
				Notes = notes
			});
		}

		/// <summary>
		/// To delete specific invoice details
		/// </summary>
		/// <param name="invoiceDetailsId"></param>
		/// <returns></returns>
		public async Task<int> DeleteCustomerInvoiceDetailsAsync(int invoiceDetailsId)
		{
			return await ExecuteAsync("usp_GTS_DeleteCustomerInvoiceDetails ", new
			{
				InvoiceDetailsId = invoiceDetailsId
			});
		}

		/// <summary>
		/// To get all the invoice details of a type
		/// 1-AFFINITY POWERING
		/// 2-AFFINITY DEVELOPMENT
		/// 3-VELOCITY POWERING
		/// 4-VELOCITY DEVELOPMENT
		/// 5-DATA MANAGEMENT
		/// </summary>
		/// <param name="invoiceId"></param>
		/// <param name="invoiceDetailsType"></param>
		/// <returns></returns>
		public async Task<IEnumerable<InvoiceDetailInfo>> GetCustomerInvoiceDetailsByTypeAsync(int invoiceId, int invoiceDetailsType)
		{
			return await QueryAsync<InvoiceDetailInfo>("usp_GTS_GetCustomerInvoiceDetailsByType", new
			{
				InvoiceId = invoiceId,
				InvoiceDetailsType = invoiceDetailsType
			});
		}

		/// <summary>
		/// To get specific details entry of a invoice
		/// </summary>
		/// <param name="invoiceDetailsId"></param>
		/// <returns></returns>
		public async Task<InvoiceDetailInfo> GetCustomerInvoiceDetailsByIdAsync(int invoiceDetailsId)
		{
			return await QueryFirstOrDefaultAsync<InvoiceDetailInfo>("usp_GTS_GetCustomerInvoiceDetailsById", new
			{
				InvoiceDetailsId = invoiceDetailsId
			});
		}



		/// <summary>
		/// To get the invoice recipient details during send email
		/// </summary>
		/// <param name="idWebsite"></param>
		/// <returns></returns>
		public async Task<IEnumerable<InvoiceEmailRecipientInfo>> GetCustomerInvoiceEmailRecipientsAsync(int idWebsite)
		{
			return await QueryAsync<InvoiceEmailRecipientInfo>("usp_GTS_GetCustomerInvoiceEmailRecipients", new
			{
				IdWebsite = idWebsite
			});
		}

		/// <summary>
		/// To update specific invoice details
		/// </summary>
		/// <param name="invoiceId"></param>
		/// <returns></returns>
		public async Task<int> UpdateCustomerInvoiceEmailSentStatusAsync(int invoiceId)
		{
			return await ExecuteAsync("usp_GTS_UpdateCustomerInvoiceEmailSentStatus", new
			{
				InvoiceId = invoiceId
			});
		}

	}
}
