SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetContactStatus') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetContactStatus
GO

CREATE PROCEDURE [dbo].[usp_Configuration_GetContactStatus] @IdAppUser INT = NULL
AS
BEGIN
	IF (@IdAppUser IS NULL)
	BEGIN
		SELECT DISTINCT IdContactStatus
			,[Name]
			,[Key] AS 'Key'
		FROM dbo.Configuration_ContactStatus WITH (NOLOCK)
		ORDER BY [Name]
	END
	ELSE
	BEGIN
		DECLARE @IdWebsite INT = 0
			,@IdRole INT

		SELECT @IdWebsite = IdWebsite
		FROM AppUser_Contexts AC
		INNER JOIN dbo.Cache_ParentAccounts CP WITH (NOLOCK) ON AC.IdAccountGroup = CP.IdAccountGroup
			AND AC.IdAccount = CP.IdAccount
		WHERE AC.IdAppUser = @IdAppUser AND AC.IsDefault = 1

		SELECT @IdRole = r.IdRole
		FROM Roles r
		INNER JOIN AppUser_Context_Roles c ON r.IdRole = c.IdRole
		INNER JOIN AppUser_Contexts ac ON c.IdAppUserContext = ac.IdAppUserContext
		WHERE ac.IdAppUser = @IdAppUser AND ac.IsDefault = 1

		IF NOT EXISTS (
				SELECT TOP 1 1
				FROM Configuration_ContactStatus CL WITH (NOLOCK)
				WHERE IdWebsite = @IdWebsite
				)
			SET @IdWebsite = 0

		IF EXISTS (
				SELECT TOP 1 1
				FROM Configuration_ContactStatus_AppUser
				WHERE IdAppuser = @IdAppUser
				)
		BEGIN
			SELECT CL.IdContactStatus
				,CL.[Name]
				,CL.[Key] AS 'Key'
			FROM dbo.Configuration_ContactStatus CL WITH (NOLOCK)
			INNER JOIN dbo.Configuration_ContactStatus_AppUser CLA WITH (NOLOCK) ON CL.IdContactStatus = CLA.IdContactStatus
			WHERE IdWebsite = @IdWebsite
				AND CLA.IdAppuser = @IdAppUser
			UNION 
			SELECT CL.IdContactStatus
				,CL.[Name]
				,CL.[Key] AS 'Key'
			FROM dbo.Configuration_ContactStatus CL WITH (NOLOCK)
			INNER JOIN dbo.Configuration_ContactStatus_Role CCR WITH (NOLOCK) ON CL.IdContactStatus = CCR.IdContactStatus
			WHERE IdWebsite = @IdWebsite
				AND CCR.IdRole = @IdRole
			ORDER BY [Name]

		END
		ELSE IF EXISTS (
				SELECT TOP 1 1
				FROM Configuration_ContactStatus_Role
				WHERE IdRole = @IdRole
				)
		BEGIN
			SELECT CL.IdContactStatus
				,CL.[Name]
				,CL.[Key] AS 'Key'
			FROM dbo.Configuration_ContactStatus CL WITH (NOLOCK)
			INNER JOIN dbo.Configuration_ContactStatus_Role CCR WITH (NOLOCK) ON CL.IdContactStatus = CCR.IdContactStatus
			WHERE IdWebsite = @IdWebsite
				AND CCR.IdRole = @IdRole
			ORDER BY [Name]
		END
		ELSE
		BEGIN
			SELECT IdContactStatus
				,[Name]
				,[Key] AS 'Key'
			FROM dbo.Configuration_ContactStatus WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
				AND IsCommon = 1
			ORDER BY [Name]
		END
	END
END

GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetContactStatus
	TO [crm]