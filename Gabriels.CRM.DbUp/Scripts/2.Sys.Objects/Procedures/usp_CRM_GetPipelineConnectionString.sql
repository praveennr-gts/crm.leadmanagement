SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetPipelineConnectionString') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetPipelineConnectionString
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetPipelineConnectionString]
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT IdWebsite, Host + ':' + Port AS ConnectionString,
	'172.20.55.40:11010' AS ConnectionString_ExpiredListings,
	'172.20.55.40:10770' AS ConnectionString_OfflineListings
	FROM dbo.Cache_PipelineInfo
	UNION SELECT 434, '172.20.55.40:10980', '172.20.55.40:11010', '172.20.55.40:10770' -- FOR GTS ONLY
	UNION SELECT 480, '172.20.55.40:10980', '172.20.55.40:11010', '172.20.55.40:10770' -- FOR Halstead ONLY

END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetPipelineConnectionString
	TO [crm]