SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('vw_Personalization_User_Registration') IS NOT NULL
	DROP VIEW [vw_Personalization_User_Registration]
GO

CREATE VIEW [dbo].[vw_Personalization_User_Registration]
AS
SELECT IdUser
	,IdWebsite
	,LastLogin
	,Username_Encrypted
	,Email_Encrypted
	,Phone_Encrypted
	,EmailAlert
	,AgentAssociationId
	,AgentAssociationEmail
	,DateCreated
	,Provider
FROM [ext].[vw_User_Registration]
GO