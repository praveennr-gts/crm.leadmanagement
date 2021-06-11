SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--EXEC [usp_CRM_GetContactTagsForDrip] @IdAppUserContext=10122
CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetContactTagsForDrip] @IdAppUserContext INT
	,@IncludePredefined BIT = 1
	,@IncludeCompany BIT = 1
	,@IncludeCreatedByInfo BIT = 0
	,@IncludeCompanySendOnly BIT = 1
	,@IdAgents NVarCharTVP READONLY
	,@OnBehalfOfMultipleAgents BIT = 0
	WITH RECOMPILE
AS
BEGIN
	DECLARE @IdAccount INT
		,@IdAccountgroup INT
		,@IdAgentAppUser INT = NULL
		,@IdAgent VARCHAR(50) = NULL
		,@AccountHierarchy VARCHAR(200)
		,@IdWebsite INT
		,@IdRole INT
		,@IdRoleAgent INT
		,@IdAppUser INT
		,@RecordType INT
		,@ContextIdAgent VARCHAR(30)
		,@FeatureConfiguration VARCHAR(MAX)
		,@UserFeatureConfiguration VARCHAR(MAX)
		,@ReturnContactCount BIT = 0
		,@AppFeature NVARCHAR(4)
		,@UserFeature NVARCHAR(4)
	DECLARE @ContactCount TABLE (
		IdTag INT
		,NumberOfContacts INT
		)
	DECLARE @Configuration_Tags TABLE (
		IdTag INT
		,NAME VARCHAR(500)
		,IsPredefined BIT
		,IsCompany BIT
		,NumberOfContacts INT
		,UserName VARCHAR(200)
		,IsRestricted BIT
		,[Key] VARCHAR(200)
		,IsCompanySendOnly BIT
		)

	SELECT @IdAccount = dbo.[udf_CRM_GetPrimaryAccount](IdAccountgroup, IdAccount)
		,@IdAccountgroup = IdAccountgroup
		,@AccountHierarchy = AccountHierarchy
		,@IdAppUser = IdAppUser
		,@RecordType = RecordType
		,@ContextIdAgent = IdAgent
	FROM vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdRole = ACR.IdRole
	FROM AppUser_Context_Roles ACR
	INNER JOIN AppUser_Contexts AC ON ACR.IdAppUserContext = AC.IdAppUserContext
		AND AC.IsDefault = 1
	WHERE AC.IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountgroup
		AND IdAccount = @IdAccount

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

	SELECT @IdAgent = Value
	FROM @IdAgents

	SELECT @IdAgentAppUser = IdAppUser
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.AppUser_Contexts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAgent = @IdAgent

	SELECT @IdRoleAgent = ACR.IdRole
	FROM AppUser_Context_Roles ACR WITH (NOLOCK)
	INNER JOIN AppUser_Contexts AC WITH (NOLOCK) ON ACR.IdAppUserContext = AC.IdAppUserContext
		AND AC.IsDefault = 1
	WHERE AC.IdAppUser = @IdAgentAppUser

	SELECT @IncludeCompanySendOnly = dbo.udf_IsUserAuthorized(@IdAppUser, 'send-email-company-send-only-tag')

	INSERT INTO @Configuration_Tags (
		IdTag
		,[NAME]
		,IsPredefined
		,IsCompany
		,NumberOfContacts
		,UserName
		,IsRestricted
		,[Key]
		,IsCompanySendOnly
		)
	SELECT DISTINCT co.IdTag
		,co.NAME AS NAME
		,co.IsPredefined
		,co.IsCompany
		,0 AS 'NumberOfContacts'
		,au.FirstName + ' ' + au.LastName AS 'UserName'
		,co.IsRestricted
		,co.[Key] AS 'Key'
		,co.IsCompanySendOnly
	FROM Configuration_Tags Co WITH (NOLOCK)
	LEFT JOIN Configuration_TagRole CT WITH (NOLOCK) ON CO.IdTag = CT.IdTag
		AND (
			CT.IdRole = @IdRole
			OR CT.IdRole = @IdRoleAgent
			)
	LEFT JOIN AppUser au WITH (NOLOCK) ON @IncludeCreatedByInfo = 1
		AND Co.IdAppUser = au.IdAppUser
	LEFT JOIN Cache_ParentAccounts CP ON Co.IdAccountGroup = CP.IdAccountGroup
		AND Co.IdAccount = CP.IdAccount
	WHERE CP.IdWebsite = @IdWebsite
		AND co.IdAccountGroup = @IdAccountGroup
		AND (
			co.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR co.IdAccount = 0
			OR co.AccountHierarchy LIKE @AccountHierarchy + '%'
			OR @AccountHierarchy LIKE co.AccountHierarchy + '%'
			)
		AND (
			(
				@OnBehalfOfMultipleAgents = 0
				AND (
					co.IdAppUser = ISNULL(@IdAgentAppUser, @IdAppUser)
					OR (
						@IncludePredefined = 1
						AND co.IsPredefined = 1
						)
					OR (
						@IncludeCompany = 1
						AND co.IsCompany = 1
						)
					OR (
						@IncludeCompanySendOnly = 1
						AND co.IsCompanySendOnly = 1
						)
					)
				)
			OR (
				@OnBehalfOfMultipleAgents = 1
				AND co.IsPredefined = 1
				)
			)
		AND (
			ISNULL(CO.IsRoleTag, 0) = 0
			OR CT.IdTag IS NOT NULL
			)

	IF @ReturnContactCount = 1
		AND @RecordType = 2
	BEGIN
		INSERT INTO @ContactCount (
			IdTag
			,NumberOfContacts
			)
		SELECT IdTag
			,Count(*)
		FROM ContactTag a
		INNER JOIN Contact b ON a.IdContact = b.IdContact
			AND a.Active = 1
		INNER JOIN ContactEmails c ON b.IdContact = c.IdContact
			AND c.[Primary] = 1
		LEFT JOIN Configuration_UnsubscribedEmails d ON c.Email = d.Email
			AND d.IdWebsite = @IdWebsite
			AND (
				d.IdAgent = @ContextIdAgent
				OR ISNULL(d.IdAgent, '') = ''
				)
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount
			AND b.IdAgent = @ContextIdAgent
			AND b.Active = 1
			AND SubscribedToEmails = 1
			AND d.Email IS NULL
		GROUP BY IdTag

		SELECT a.IdTag
			,[NAME]
			,IsPredefined
			,IsCompany
			,ISNULL(b.NumberOfContacts, a.NumberOfContacts) AS NumberOfContacts
			,UserName
			,IsRestricted
			,[Key]
			,IsCompanySendOnly
		FROM @Configuration_Tags a
		LEFT JOIN @ContactCount b ON a.IdTag = b.IdTag
		ORDER BY NAME
	END
	ELSE
		SELECT IdTag
			,[NAME]
			,IsPredefined
			,IsCompany
			,NumberOfContacts
			,UserName
			,IsRestricted
			,[Key]
			,IsCompanySendOnly
		FROM @Configuration_Tags
		ORDER BY NAME
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetContactTagsForDrip
	TO [crm]