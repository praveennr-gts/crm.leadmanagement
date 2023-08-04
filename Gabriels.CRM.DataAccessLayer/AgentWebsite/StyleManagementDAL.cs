using Gabriels.CRM.DataAccessLayer.Base;
using Gabriels.CRM.DataAccessLayer.Entities.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.AgentWebsite;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.ElasticSearch;
using Gabriels.CRM.DataAccessLayerContracts.Base.Configuration.Sql;
using Gabriels.CRM.DataAccessLayerContracts.Instrumentation;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Gabriels.CRM.DataAccessLayer.AgentWebsite
{
	public class StyleManagementDAL : BaseDataAccessLayer, IStyleManagementDAL
	{
		public StyleManagementDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider)
		{
		}

		public StyleManagementDAL(ISqlConfigurationProvider sqlConfigurationProvider,
			IQueryStatsMessageProvider queryStatsMessageProvider,
			IElasticSearchClientProvider elasticSearchClientProvider,
			IElasticSearchConfigurationProvider elasticSearchConfigurationProvider)
			: base(sqlConfigurationProvider, queryStatsMessageProvider, elasticSearchClientProvider,
				elasticSearchConfigurationProvider)
		{
		}

		public async Task<List<FontOptionInfo>> GetFontOptions(int idAppUser)
		{
			// TODO: this should replace the hardcoded options
			//var result = await QueryFirstOrDefaultAsync<FontOption>("usp_CRM_AgentWebsiteStyle_GetFonOptionsByIdAppUser", new
			//{
			//	IdAppUser = idAppUser
			//});

			var r = await QueryFirstOrDefaultAsync<string>("usp_CRM_AgentWebsiteStyle_GetPresetsByIdAppUser", new
			{
				IdAppUser = idAppUser
			});

			var result = new List<FontOptionInfo>
			{
				new FontOptionInfo
				{
					Name = "Arial"
				},
				new FontOptionInfo
				{
					Name = "Montserrat",
					SourceList = new List<FontSourceInfo>
					{
						new FontSourceInfo
						{
							Url = "https://fonts.googleapis.com/css?family=Montserrat:300,400,600,700&display=swap",
							Type = "swap"
						},
						new FontSourceInfo
						{
							Url = "https://fonts.gstatic.com/Montserrat.woff2",
							Type = "woff2"
						},
						new FontSourceInfo
						{
							Url = "https://fonts.gstatic.com/Montserrat.ttf",
							Type = "ttf"
						}
					}
				},
				new FontOptionInfo
				{
					Name = "Open Sans",
					SourceList = new List<FontSourceInfo>
					{
						new FontSourceInfo
						{
							Url = "https://fonts.googleapis.com/css?family=Open Sans:300,400,600,700&display=swap",
							Type = "swap"
						},
						new FontSourceInfo
						{
							Url =
								"https://fonts.gstatic.com/s/opensans/v35/memvYaGs126MiZpBA-UvWbX2vVnXBbObj2OVTS-muw.woff2",
							Type = "woff2"
						},
						new FontSourceInfo
						{
							Url =
								"https://fonts.gstatic.com/s/opensans/v35/memvYaGs126MiZpBA-UvWbX2vVnXBbObj2OVTS-muw.ttf",
							Type = "ttf"
						}
					}
				},
				new FontOptionInfo
				{
					Name = "Roboto",
					SourceList = new List<FontSourceInfo>
					{
						new FontSourceInfo
						{
							Url = "https://fonts.googleapis.com/css?family=Roboto:300,400,600,700&display=swap",
							Type = "swap"
						}
					}
				},
				new FontOptionInfo
				{
					Name = "Tahoma",
					SourceList = new List<FontSourceInfo>
					{
						new FontSourceInfo
						{
							Url = "https://fonts.googleapis.com/css?family=Tahoma:300,400,600,700&display=swap",
							Type = "swap"
						}

					}
				},
				new FontOptionInfo
				{
					Name = "Times New Roman",
					SourceList = new List<FontSourceInfo>
					{
						new FontSourceInfo
						{
							Url =
								"https://fonts.googleapis.com/css?family=Times New Roman:300,400,600,700&display=swap",
							Type = "swap"
						}
					}
				},
				new FontOptionInfo
				{
					Name = "Verdana",
					SourceList = new List<FontSourceInfo>
					{
						new FontSourceInfo
						{
							Url = "https://fonts.googleapis.com/css?family=Verdana:300,400,600,700&display=swap",
							Type = "swap"
						}
					}
				},
				new FontOptionInfo
				{
					Name = "Gothic A1",
					SourceList = new List<FontSourceInfo>
					{
						new FontSourceInfo
						{

							Url = "https://fonts.googleapis.com/css?family=Verdana:300,400,600,700&display=swap",
							Type = "swap"
						}
					}
				},
				new FontOptionInfo
				{
					Name = "Playfair Display",
					SourceList = new List<FontSourceInfo>
					{
						new FontSourceInfo
						{
							Url = "https://fonts.googleapis.com/css?family=Verdana:300,400,600,700&display=swap",
							Type = "swap"

						}
					}
				}
			};

			return result;
		}

		public async Task<string> GetPresets(int idAppUser)
		{
			return await QueryFirstOrDefaultAsync<string>("usp_CRM_AgentWebsiteStyle_GetPresetsByIdAppUser", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<string> GetColorSet(int idAppUser)
		{
			return await QueryFirstOrDefaultAsync<string>("usp_CRM_AgentWebsiteStyle_GetColorSetByIdAppUser", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> SetColorSet(int idAppUser, string colorSet, ColorSetInfo colorSetLabels)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteStyle_SetColorSetByIdAppUser", new
			{
				IdAppUser = idAppUser,
				ColorSet = colorSet,
				colorSetLabels.PrimaryColor,
				colorSetLabels.SecondaryColor,
				colorSetLabels.BackgroundAccent,
				colorSetLabels.SectionTitle,
				colorSetLabels.HeaderText,
				colorSetLabels.HeaderBackground
			});
		}

		public async Task<string> GetFonts(int idAppUser)
		{
			return await QueryFirstOrDefaultAsync<string>("usp_CRM_AgentWebsiteStyle_GetFontsByIdAppUser", new
			{
				IdAppUser = idAppUser
			});
		}

		public async Task<int> SetFonts(int idAppUser, string fonts)
		{
			return await ExecuteAsync("usp_CRM_AgentWebsiteStyle_SetFontsByIdAppUser", new
			{
				IdAppUser = idAppUser,
				Fonts = fonts
			});
		}
	}
}
