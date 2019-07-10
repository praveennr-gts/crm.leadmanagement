SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetLeadStatus') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetLeadStatus
GO

CREATE PROCEDURE [dbo].[usp_Configuration_GetLeadStatus] @IdAppUser INT = NULL
AS
BEGIN
	IF(@IdAppUser IS NULL)
	BEGIN 
		SELECT DISTINCT IdLeadStatus
			,[Name]
			,[Key] AS 'Key'
		FROM dbo.Configuration_LeadStatus WITH (NOLOCK)
		ORDER BY [Name]
	END
	ELSE
	BEGIN

		DECLARE @IdWebsite INT = 0

		SELECT @IdWebsite = IdWebsite
		FROM AppUser_Contexts AC
		INNER JOIN dbo.Cache_ParentAccounts CP WITH (NOLOCK) ON AC.IdAccountGroup = CP.IdAccountGroup
			AND AC.IdAccount = CP.IdAccount
		WHERE AC.IdAppUser = @IdAppUser

		IF NOT EXISTS (
				SELECT TOP 1 1
				FROM Configuration_LeadStatus CL WITH (NOLOCK)
				WHERE IdWebsite = @IdWebsite
				)
			SET @IdWebsite = 0

		IF EXISTS (
				SELECT TOP 1 1
				FROM Configuration_LeadStatus_AppUser
				WHERE IdAppuser = @IdAppUser
				)
		BEGIN
			SELECT CL.IdLeadStatus
				,CL.[Name]
				,CL.[Key] AS 'Key'
			FROM dbo.Configuration_LeadStatus CL WITH (NOLOCK)
			INNER JOIN dbo.Configuration_LeadStatus_AppUser CLA WITH (NOLOCK) ON CL.IdLeadStatus = CLA.IdLeadStatus
			WHERE IdWebsite = @IdWebsite
				AND CLA.IdAppuser = @IdAppUser
			ORDER BY [Name]
		END
		ELSE
		BEGIN
			SELECT IdLeadStatus
				,[Name]
				,[Key] AS 'Key'
			FROM dbo.Configuration_LeadStatus WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
				AND IsCommon = 1
			ORDER BY [Name]
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetLeadStatus
	TO [crm]