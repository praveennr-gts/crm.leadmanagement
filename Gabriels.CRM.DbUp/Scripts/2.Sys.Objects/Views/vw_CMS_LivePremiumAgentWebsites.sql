SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('vw_CMS_LivePremiumAgentWebsites') IS NOT NULL
	DROP VIEW [vw_CMS_LivePremiumAgentWebsites]
GO

CREATE VIEW [dbo].[vw_CMS_LivePremiumAgentWebsites]
AS
SELECT urls.IdWebsite
	,urls.IdAgent
	,'http://' + urls.AgentDomain AS [AgentDomain]
FROM [ext].[vwPremiumAgentWebsites] urls WITH (NOLOCK)
WHERE urls.IsLive = 1
GO