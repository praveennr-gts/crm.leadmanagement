SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_CRM_GetContactTags] @IdAppUserContext INT
	,@IncludePredefined BIT = 1
	,@IncludeCompany BIT = 1
	,@IncludeCreatedByInfo BIT = 0
	,@IncludeCompanySendOnly BIT = 0
	WITH RECOMPILE
AS
BEGIN
	SET @IncludeCompanySendOnly = 1

	DECLARE @IdAccount INT
		,@IdAccountgroup INT
		,@IdAgent VARCHAR(50) = NULL
		,@AccountHierarchy VARCHAR(200)
		,@DisplayCompanySendOnly BIT = 0
		,@IdRole INT
		,@IdWebsite INT
		,@PrimaryAccountClient BIT = 0
		,@IdAppUser INT
		,@DisplayBothCompanySendOnlyTagsforAgents BIT = 0
		,@RecordType INT
		,@IsAgentsOfNNJandWHV BIT = 0

	SELECT @IdAccount = dbo.[udf_CRM_GetPrimaryAccount](IdAccountgroup, IdAccount)
		,@IdAccountgroup = IdAccountgroup
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			ELSE NULL
			END
		,@AccountHierarchy = AccountHierarchy
		,@RecordType = RecordType
		,@IdAppUser = IdAppUser
	FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountgroup
		AND IdAccount = @IdAccount

	IF EXISTS (
			SELECT 1
			FROM Configuration_WebsitePrimaryAccount
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		SET @PrimaryAccountClient = 1
	END

	SELECT @IdRole = r.IdRole
	FROM Roles r
	INNER JOIN AppUser_Context_Roles c ON r.IdRole = c.IdRole
	INNER JOIN AppUser_Contexts ac ON c.IdAppUserContext = ac.IdAppUserContext
		AND ac.IsDefault = 1
	WHERE ac.IdAppUser = @IdAppUser

	IF @IdWebsite = 170
	BEGIN
		IF EXISTS (
				SELECT TOP 1 1
				FROM Cache_ParentAccounts
				WHERE IdAccount = @IdAccount
					AND IdAccountGroup = @IdAccountgroup
					AND ClientIdWebSite IN (
						600
						,607
						)
				)
		BEGIN
			SET @DisplayBothCompanySendOnlyTagsforAgents = 1
		END
	END

	IF @DisplayBothCompanySendOnlyTagsforAgents = 1
		SET @IsAgentsOfNNJandWHV = 1

	IF (dbo.udf_IsUserAuthorized(@IdAppUser, 'associate-company-send-only-tag') = 1)
		AND (dbo.udf_IsUserAuthorized(@IdAppUser, 'manage-company-send-only-tag') = 1)
		AND @IncludeCompanySendOnly = 1
		SET @DisplayCompanySendOnly = 1

	SELECT co.IdTag
		,Co.NAME AS NAME
		,co.IsPredefined
		,co.IsCompany
		,au.FirstName + ' ' + au.LastName AS 'UserName'
		,co.IsRestricted
		,co.[Key] AS 'Key'
		,co.IsCompanySendOnly
	FROM Configuration_Tags Co WITH (NOLOCK)
	LEFT JOIN AppUser au ON @IncludeCreatedByInfo = 1
		AND Co.IdAppUser = au.IdAppUser
	LEFT JOIN Configuration_TagRole cr ON co.IdTag = cr.IdTag
		AND cr.IdRole = @IdRole
	WHERE co.IdAccountGroup = @IdAccountGroup
		AND (
			co.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR co.IdAccount = 0
			OR co.AccountHierarchy LIKE @AccountHierarchy + '%'
			OR (
				@AccountHierarchy LIKE co.AccountHierarchy + '%'
				AND @PrimaryAccountClient = 0
				)
			)
		AND (
			co.IdAppUser = @IdAppUser
			OR (
				@IncludePredefined = 1
				AND co.IsPredefined = 1
				)
			OR (
				@IncludeCompany = 1
				AND co.IsCompany = 1
				)
			OR (
				co.IsCompanySendOnly = 1
				AND (
					@DisplayCompanySendOnly = 1
					OR @DisplayBothCompanySendOnlyTagsforAgents = 1
					)
				)
			)
		AND (
			ISNULL(Co.IsRoleTag, 0) = 0
			OR cr.IdTag IS NOT NULL
			)
		AND 1 = CASE 
			WHEN @RecordType = 3
				AND @IdAccount = 170
				AND @IdWebsite = 170
				AND @IsAgentsOfNNJandWHV = 0
				THEN 1
			WHEN @IsAgentsOfNNJandWHV = 0
				AND Co.Name IN (
					'Company Send Only List - Westchester'
					,'Company Send Only List - Northern New Jersey'
					)
				THEN 0
			ELSE 1
			END
	ORDER BY NAME
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetContactTags
	TO [crm]