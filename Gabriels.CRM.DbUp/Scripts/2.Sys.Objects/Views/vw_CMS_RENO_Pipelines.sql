SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('vw_CMS_RENO_Pipelines') IS NOT NULL
	DROP VIEW [vw_CMS_RENO_Pipelines]
GO

CREATE VIEW [dbo].[vw_CMS_RENO_Pipelines]
AS
SELECT IdWebsite
	,IdPipelineType
	,Port
	,MaxPerPage
	,Host
	,CertificatePath
FROM [ext].[vw_RENO_Pipelines]
GO