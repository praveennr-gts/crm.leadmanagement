using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.Account;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayer.Utilities;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.AgentWebsite
{
	public class NavigationManagementDAL : BaseDataAccessLayer, INavigationManagementDAL
	{
		public NavigationManagementDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public NavigationManagementDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider,
			IElasticSearchClientProvider elasticSearchClientProvider,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider,
				elasticSearchConfigurationProvider)
		{
		}


		public async Task<string> GetNavigationAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<string>("usp_CRM_AgentWebsiteNavigation_GetNavigation", new
			{
				IdAppUser = idAppUser
			});

		public async Task<int?> AreServiceAreaNodesValidAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<int?>("usp_CRM_AgentWebsiteNavigation_AreServiceAreaNodesValid", new
			{
				IdAppUser = idAppUser
			});

		public async Task<IEnumerable<ServiceAreaInfo>> GetServiceAreasAsync(int idAppUser)
			=> await QueryAsync<ServiceAreaInfo>("usp_CRM_AgentWebsiteNavigation_GetServiceAreas", new
			{
				IdAppUser = idAppUser
			});

		public async Task<int> SaveNavigationAsync(int idAppUser, string currentPages)
			=> await ExecuteAsync("usp_CRM_AgentWebsiteNavigation_SaveNavigation", new
			{
				IdAppUser = idAppUser,
				CurrentPages = currentPages
			});

		public async Task<string> GetBrokersDefaultNavigationAsync(int idAppUser)
			=> await QueryFirstOrDefaultAsync<string>("usp_CRM_BrokerWebsiteNavigation_GetDefaultNavigation", new
			{
				IdAppUser = idAppUser
			});

        public async Task<string> GetAgentDefaultNavigationAsync(int idAppUser)
            => await QueryFirstOrDefaultAsync<string>("usp_CRM_AgentWebsiteNavigation_GetDefaultNavigation", new
            {
                IdAppUser = idAppUser
            });


        public async Task<IEnumerable<TestimonialInfo>> GetTestimonialsAsync(int idAppUser, int? testimonialId)
		{
			if (testimonialId.HasValue)
			{
				return await QueryAsync<TestimonialInfo>("usp_CRM_AgentWebsiteNavigation_GetTestimonials", new
				{
					IdAppUser = idAppUser,
					TestimonialId = testimonialId
				});
			}

			return await QueryAsync<TestimonialInfo>("usp_CRM_AgentWebsiteNavigation_GetTestimonials", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> SaveTestimonialAsync(int idAppUser, TestimonialInfo testimonialInfo)
		{
			var list = new List<TestimonialInfo>();
			if (testimonialInfo != null)
			{
				list.Add(testimonialInfo);
			}

			return await ExecuteAsync("usp_CRM_AgentWebsiteContent_SaveTestimonials", new
			{
				IdAppUser = idAppUser,
				Testimonials = (list).AsTableValuedParameter(TVPType.Testimonial, TVPColumnDefinition.TestimonialType)
			});
		}

		public async Task<int> RemoveTestimonialAsync(int idAppUser, int testimonialId)
			=> await ExecuteAsync("usp_CRM_AgentWebsiteContent_RemoveTestimonial", new
			{
				IdAppUser = idAppUser,
				TestimonialId = testimonialId
			});


		public async Task<IEnumerable<PressInfo>> GetPressAsync(int idAppUser, int? pressId)
		{
			if (pressId.HasValue)
			{
				return await QueryAsync<PressInfo>("usp_CRM_AgentWebsiteNavigation_GetPress", new
				{
					IdAppUser = idAppUser,
					PressId = pressId
				});
			}

			return await QueryAsync<PressInfo>("usp_CRM_AgentWebsiteNavigation_GetPress", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> SavePressAsync(int idAppUser, PressInfo pressInfo)
		{
			var list = new List<PressInfo>();
			if (pressInfo != null)
			{
				list.Add(pressInfo);
			}

			return await ExecuteAsync("usp_CRM_AgentWebsiteContent_SavePress", new
			{
				IdAppUser = idAppUser,
				Press = (list).AsTableValuedParameter(TVPType.Press, TVPColumnDefinition.PressType)
			});
		}

		public async Task<int> RemovePressAsync(int idAppUser, int pressId)
			=> await ExecuteAsync("usp_CRM_AgentWebsiteContent_RemovePress", new
			{
				IdAppUser = idAppUser,
				PressId = pressId
			});

        public async Task<int> SaveAllCustomPagesAsync(
            int idAppUser, List<CustomPageInfo> customPagesInfo, bool isAgent = true)
        {
            var storedProcedure = isAgent
                ? "usp_CRM_AgentWebsiteContent_SaveCustomPages"
                : "usp_CRM_BrokerWebsiteContent_SaveCustomPages";
            return await ExecuteAsync(storedProcedure, new
            {
                IdAppUser = idAppUser,
                CustomPages = (customPagesInfo).AsTableValuedParameter(
                    TVPType.CustomPage, TVPColumnDefinition.CustomPageType)
            });
        }

        public async Task<int> EnableCustomPageAsync(int idAppUser, int pageId, bool enable)
			=> await ExecuteAsync("usp_CRM_BrokerWebsiteContent_EnableCustomPage", new
			{
				IdAppUser = idAppUser,
				PageId = pageId,
				Enable = enable
			});

		public async Task<IEnumerable<VendorPageSourceInfo>> GetLibrarySourcesAsync(int idAppUser, bool isAgent = true)
		{
			var storedProcedure = isAgent
				? "usp_CRM_AgentWebsiteContent_GetCustomPagesLibrary_Source  "
				: "usp_CRM_BrokerWebsiteContent_GetCustomPagesLibrary_Source";
			return await QueryAsync<VendorPageSourceInfo>(storedProcedure,
				new
				{
					IdAppUser = idAppUser
				});
		}
	}
}
