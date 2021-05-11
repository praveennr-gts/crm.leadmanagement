SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [ext].[vw_IndBrokersG2_Agents_Videos_LangTran]
AS
	SELECT Id
	,IdVideo
	,IdLanguage
	,Description
	,LastUpdatedDate
	,idagent
	,IdAccountGroup
	FROM [CRM_AffinityData].[facade].[vw_IndBrokersG2_Agents_Videos_LangTran];


GO
