SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('dbo.vw_Afterloading_Internal_AccountWebsiteLink') IS NOT NULL
	DROP VIEW [dbo].[vw_Afterloading_Internal_AccountWebsiteLink]
GO

CREATE VIEW [dbo].[vw_Afterloading_Internal_AccountWebsiteLink]
AS

	SELECT IdAccountGroup, IdAccount, IdWebsite, IsGLS, IsSpecialtySite
	FROM [ext].[vw_Admin_Internal_AccountWebsiteLink]

GO


