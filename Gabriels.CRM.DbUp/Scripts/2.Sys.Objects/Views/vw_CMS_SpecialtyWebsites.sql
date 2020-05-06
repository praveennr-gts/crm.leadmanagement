SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('vw_CMS_SpecialtyWebsites') IS NOT NULL
	DROP VIEW [dbo].[vw_CMS_SpecialtyWebsites]
GO

CREATE VIEW [dbo].[vw_CMS_SpecialtyWebsites]
AS

	SELECT IdAccountGroup, IdWebsite
	FROM [ext].[vw_Config_Website_Specialty]
	WHERE IsSpecialtySite = 1

GO


