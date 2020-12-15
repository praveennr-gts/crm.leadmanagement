SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetTemplatesQuickSearchResults] @IdAppUserContext INT
	,@SearchTerm VARCHAR(30)
	,@ResultCount INT = 5
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)
		,@IdWebsite INT
		,@AccountHierarchy NVARCHAR(200)
		,@IdRole INT
		,@EnableMyTemplates BIT = 0
		,@EnableListingMarketingTemplates BIT = 0

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN Recordtype = 2
				THEN IdAgent
			ELSE NULL
			END
		,@AccountHierarchy = AccountHierarchy
		,@IdRole = B.IdRole
	FROM dbo.vw_AppUser_AppUserContexts A
	INNER JOIN AppUser_Context_Roles B ON A.IdAppUserContext = B.IdAppUserContext
	WHERE A.IdAppUserContext = @IdAppUserContext

	IF EXISTS (
			SELECT TOP 1 1
			FROM Permissions P
			INNER JOIN RolePermissions RP ON RP.IdPermission = P.IdPermission
			WHERE P.[Key] = 'view-mytemplates-option'
				AND RP.IdRole = @IdRole
			)
	BEGIN
		SET @EnableMyTemplates = 1
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM Permissions P
			INNER JOIN RolePermissions RP ON RP.IdPermission = P.IdPermission
			WHERE P.[Key] = 'view-listing-marketing'
				AND RP.IdRole = @IdRole
			)
	BEGIN
		SET @EnableListingMarketingTemplates = 1
	END

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT TOP (@ResultCount) ISNULL(e.NAME, '') AS Title
		,'' AS Subtitle
		,e.IdEmailTemplate AS Id
	FROM EmailTemplate e WITH (NOLOCK)
	WHERE (
			(
				(
					CreatedBy = ISNULL(@IdAgent, '')
					OR IsShared = 1
					)
				AND IdAccountGroup = @IdAccountGroup
				AND (
					(
						IdAccount = @IdAccount
						OR AccountHierarchy LIKE @AccountHierarchy + '%'
						)
					OR (
						IdAccount = 0
						AND IsShared = 1
						)
					)
				)
			OR (
				IdAccountGroup = 0
				AND IdAccount = 0
				)
			)
		AND (
			(
				IdEmailTemplateType = 20
				AND @EnableMyTemplates = 1
				)
			OR (
				IdEmailTemplateType = 25
				AND @EnableListingMarketingTemplates = 1
				)
			)
		AND Active = 'Y'
		AND e.NAME LIKE '%' + @SearchTerm + '%'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetTemplatesQuickSearchResults
	TO [crm]