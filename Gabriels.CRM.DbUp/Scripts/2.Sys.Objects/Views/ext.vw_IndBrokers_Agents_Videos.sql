SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [ext].[vw_IndBrokers_Agents_Videos]
AS
	SELECT Id
	,IdAgent
	,IdAccountGroup
	,VideoURL
	,IdAccount
	,PosterURL
	,STATUS
	,LastUpdatedDate
	FROM [CRM_AffinityData].[facade].[vw_IndBrokers_Agents_Videos];


GO

