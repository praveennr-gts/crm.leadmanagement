using AutoMapper;
using Gabriels.CRM.BusinessLayer.Entities.Reports;
using Gabriels.CRM.DataAccessLayer.Entities.Reports;

namespace Gabriels.CRM.BusinessLayer.Reports
{
	public class ReportsMapperProfile: Profile
	{
		public ReportsMapperProfile()
		{
			CreateMap<ReportConfigInfo, ReportConfig>()
				.ForMember(dst => dst.IdReport, map => map.MapFrom(src => src.IdReport ?? 0))
				.ForMember(dst => dst.ReportName, map => map.MapFrom(src => src.ReportName ?? ""))
				.ForMember(dst => dst.ReportGroupName, map => map.MapFrom(src => src.ReportGroupName ?? ""))
				.ForMember(dst => dst.StoredProcedureName, map => map.MapFrom(src => src.StoredProcedureName ?? ""))
				.ForMember(dst => dst.StoredProcedureParams, map => map.MapFrom(
					(src, dest, result) =>
					{
						var fields = src.StoredProcedureParams ?? "";
						return fields == "" ? new string[] { } : fields.Split(',');
					}))
				.ForMember(dst => dst.AutoPopulate,
					map => map.MapFrom(src => src.AutoPopulate.HasValue ? false : src.AutoPopulate));

			CreateMap<WidgetConfigInfo, WidgetConfig>()
				.ForMember(dst => dst.IdChartWidget, map => map.MapFrom(src => src.IdChartWidget ?? 0))
				.ForMember(dst => dst.Title, map => map.MapFrom(src => src.Title ?? ""))
				.ForMember(dst => dst.ToolbarConfiguration, map => map.MapFrom(src => src.ToolbarConfiguration ?? ""))
				.ForMember(dst => dst.IdChartType, map => map.MapFrom(src => src.IdChartType ?? 0));

			CreateMap<WidgetDataInfo, WidgetData>();
		}
	}
}
