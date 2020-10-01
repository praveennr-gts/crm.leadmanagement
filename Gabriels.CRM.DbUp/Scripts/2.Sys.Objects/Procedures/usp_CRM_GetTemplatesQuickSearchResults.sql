SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetTemplatesQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetTemplatesQuickSearchResults
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetTemplatesQuickSearchResults] 
	@IdAppUserContext INT
	,@SearchTerm VARCHAR(30)
	,@ResultCount INT = 5
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)
		,@IdWebsite INT
		,@AccountHierarchy NVARCHAR(200)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN Recordtype = 2
				THEN IdAgent
			ELSE NULL
			END
		,@AccountHierarchy=AccountHierarchy
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext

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
					(IdAccount = @IdAccount OR AccountHierarchy LIKE @AccountHierarchy+'%')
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
		AND IdEmailTemplateType IN (
			20
			,25
			)
		AND Active = 'Y'
		AND e.NAME LIKE '%' + @SearchTerm + '%'
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetTemplatesQuickSearchResults
	TO [crm]