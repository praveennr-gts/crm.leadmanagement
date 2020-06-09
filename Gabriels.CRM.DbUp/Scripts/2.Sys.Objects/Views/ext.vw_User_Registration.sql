SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('ext.vw_User_Registration') IS NOT NULL
	DROP VIEW ext.[vw_User_Registration]
GO

CREATE VIEW [ext].[vw_User_Registration]
AS
	SELECT
		IdUser,
		IdClient,
		IdWebsite,
		LastLogin,
		EmailAlert,
		AgentAssociationId,
		DateCreated,
		[Provider],
		EmailHash,
		UserName_Encrypted,
		Email_Encrypted,
		Phone_Encrypted
	FROM [CRM_AffinityData].[facade].[vw_User_Registration];


GO


