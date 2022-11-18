SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Report_GetReportById]
	@IdReport INT
AS
BEGIN
	SELECT IdReport ,
	        ReportName ,
	        StoredProcedureName ,
	        StoredProcedureParams,
			AutoPopulate
	FROM dbo.Report_Configuration
	WHERE IdReport = @IdReport
END
GO

GRANT EXECUTE
	ON [dbo].[usp_Report_GetReportById]
	TO [crm]