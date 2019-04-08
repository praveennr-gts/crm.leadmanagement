SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('ext.vw_Personalization_User_Deletion') IS NOT NULL
	DROP VIEW [ext].vw_Personalization_User_Deletion
GO

CREATE VIEW [ext].[vw_Personalization_User_Deletion]
AS
SELECT IdClient
	,Email_Encrypted
	,DeletedDate
FROM [$RenoPersonalizationDBServer$].$RenoPersonalizationDBName$.dbo.User_Registration_Deleted
GO

