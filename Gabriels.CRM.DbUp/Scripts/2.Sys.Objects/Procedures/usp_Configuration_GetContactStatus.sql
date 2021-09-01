SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--EXEC [usp_Configuration_GetContactStatus] @IdAppUserContext=10122
CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Configuration_GetContactStatus] @IdAppUserContext INT = NULL
AS
BEGIN
	DECLARE @Configuration_ContactStatus TABLE (
		IdContactStatus INT
		,[Name] NVARCHAR(400)
		,[Key] NVARCHAR(400)
		)
	DECLARE @ContactCount TABLE (
		IdContactStatus INT
		,NumberOfContacts INT
		)
	DECLARE @FeatureConfiguration VARCHAR(MAX)
		,@UserFeatureConfiguration VARCHAR(MAX)
		,@ReturnContactCount BIT = 0
		,@AppFeature NVARCHAR(4)
		,@UserFeature NVARCHAR(4)

	IF (@IdAppUserContext IS NULL)
	BEGIN
		INSERT INTO @Configuration_ContactStatus (
			IdContactStatus
			,[Name]
			,[Key]
			)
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
			,@IdAppUser INT
			,@IdAgent VARCHAR(30)
			,@RecordType INT
			,@IdAccountGroup INT
			,@IdAccount INT

		SELECT @IdWebsite = IdWebsite
			,@IdAppUser = AC.IdAppUser
			,@IdAgent = AC.IdAgent
			,@RecordType = AC.RecordType
			,@IdAccountGroup = AC.IdAccountGroup
			,@IdAccount = AC.IdAccount
		FROM AppUser_Contexts AC
		INNER JOIN dbo.Cache_ParentAccounts CP WITH (NOLOCK) ON AC.IdAccountGroup = CP.IdAccountGroup
			AND AC.IdAccount = CP.IdAccount
		WHERE AC.IdAppUserContext = @IdAppUserContext

		SELECT @FeatureConfiguration = Configuration
		FROM Configuration_Feature a
		LEFT JOIN Configuration_WebsitePrimaryAccount b ON a.IdAccount = b.IdAccountPrimary
			AND b.IdWebsite = @IdWebsite
		WHERE a.IdAccountGroup = @IdAccountGroup
			AND (
				a.IdAccount = @IdAccount
				OR (
					a.IdAccount = 0
					AND b.IdWebsite IS NULL
					)
				)

		SELECT @UserFeatureConfiguration = Features
		FROM AppUser_Features
		WHERE IdAppUser = @IdAppUser

		SET @AppFeature = [dbo].[udf_CRM_GetConfigurationInfoKeyValue](@FeatureConfiguration, 'enableEmailSendingCountLimit')
		SET @UserFeature = [dbo].[udf_CRM_GetConfigurationInfoKeyValue](@UserFeatureConfiguration, 'enableEmailSendingCountLimit')

		IF (
				@AppFeature = 'true'
				AND ISNULL(@UserFeature, 'true') <> 'false'
				)
			OR @UserFeature = 'true'
			SET @ReturnContactCount = 1

		SELECT @IdRole = r.IdRole
		FROM Roles r
		INNER JOIN AppUser_Context_Roles c ON r.IdRole = c.IdRole
		INNER JOIN AppUser_Contexts ac ON c.IdAppUserContext = ac.IdAppUserContext
		WHERE ac.IdAppUserContext = @IdAppUserContext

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
			INSERT INTO @Configuration_ContactStatus (
				IdContactStatus
				,[Name]
				,[Key]
				)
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
			INSERT INTO @Configuration_ContactStatus (
				IdContactStatus
				,[Name]
				,[Key]
				)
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
			INSERT INTO @Configuration_ContactStatus (
				IdContactStatus
				,[Name]
				,[Key]
				)
			SELECT IdContactStatus
				,[Name]
				,[Key] AS 'Key'
			FROM dbo.Configuration_ContactStatus WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
				AND IsCommon = 1
			ORDER BY [Name]
		END
	END

	IF @ReturnContactCount = 1
		AND @RecordType = 2
	BEGIN
		INSERT INTO @ContactCount (
			IdContactStatus
			,NumberOfContacts
			)
		SELECT IdContactStatus
			,Count(*)
		FROM Contact a
		INNER JOIN ContactEmails b ON a.IdContact = b.IdContact
			AND b.[Primary] = 1
		LEFT JOIN Configuration_UnsubscribedEmails c ON b.Email = c.Email
			AND c.IdWebsite = @IdWebsite
			AND (
				c.IdAgent = @IdAgent
				OR ISNULL(c.IdAgent, '') = ''
				)
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount
			AND a.IdAgent = @IdAgent
			AND Active = 1
			AND SubscribedToEmails = 1
			AND c.Email IS NULL
		GROUP BY IdContactStatus

		SELECT a.IdContactStatus
			,[Name]
			,[Key]
			,ISNULL(NumberOfContacts, 0) AS NumberOfContacts
		FROM @Configuration_ContactStatus a
		LEFT JOIN @ContactCount b ON a.IdContactStatus = b.IdContactStatus
	END
	ELSE
		SELECT IdContactStatus
			,[Name]
			,[Key]
			,0 AS NumberOfContacts
		FROM @Configuration_ContactStatus
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetContactStatus
	TO [crm]