SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAgentTeams') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAgentTeams
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetAgentTeams] @IdAppUserContext INT
	,@RecordsFrom INT = 0
	,@RecordsTo INT = NULL
	,@SearchTerm VARCHAR(128) = NULL
	,@OrderBy NVARCHAR(64) = NULL
	,@OrderAscending BIT = 0
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50) = NULL
		,@ChildRole NVARCHAR(200) = NULL
		,@IdWebsite INT
		,@AccountHierarchy VARCHAR(400)
		,@MaxAllowedRecords INT = 100
	DECLARE @Teams TABLE (
		IdTeam NVARCHAR(400)
		,[Name] VARCHAR(500)
		,[Description] VARCHAR(2000)
		,RowNumber INT
		)

	SELECT @ChildRole = CASE 
			WHEN dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-city-realty-manager-behavior') = 1
				THEN 'City Realty Consultant'
			ELSE CASE 
					WHEN dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-clearing-center-manager-behavior') = 1
						THEN 'Clearing Center Consultant'
					END
			END

	SELECT @IdAccountGroup = a.IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(a.IdAccountGroup, a.IdAccount)
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			ELSE NULL
			END
		,@IdWebsite = cp.ClientIdWebSite
		,@AccountHierarchy = a.AccountHierarchy
	FROM dbo.vw_AppUser_AppUserContexts a WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts CP WITH (NOLOCK) ON a.IdAccount = CP.IdAccount
		AND a.IdAccountGroup = CP.IdAccountGroup
	WHERE IdAppUserContext = @IdAppUserContext

	SET @RecordsTo = ISNULL(@RecordsTo, @RecordsFrom + @MaxAllowedRecords - 1);

	WITH CTEResults
	AS (
		SELECT DISTINCT t.IdTeam
			,t.[Name]
			,t.[Description]
		FROM Team t
		INNER JOIN dbo.TeamAgentAssociation a ON t.IdTeam = a.IdTeam
		LEFT JOIN Configuration_CorpRegionWebsiteMapping CC WITH (NOLOCK) ON CC.CorpIdWebsite = @IdWebsite
		LEFT JOIN Cache_Agent CA ON a.IdAgent = CA.IdAgent
			AND (
				CA.IdWebsite = @IdWebsite
				OR CA.IdWebsite = CC.RegionIdWebsite
				)
		LEFT JOIN AppUser_Contexts auc ON a.IdAgent = auc.IdAgent
			AND auc.IdAccountGroup = @IdAccountGroup
			AND auc.IsDefault = 1
		LEFT JOIN AppUser_Context_Roles aucr ON aucr.IdAppUserContext = auc.IdAppUserContext
		LEFT JOIN Roles r WITH (NOLOCK) ON aucr.IdRole = r.IdRole
			AND r.IdWebsite = @IdWebsite
			AND r.RoleName = @ChildRole
		WHERE a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
			AND (
				t.IdAccount = @IdAccount
				OR @IdAccount = 0
				OR CA.AccountHierarchy LIKE @AccountHierarchy + '%'
				OR auc.AccountHierarchy LIKE @AccountHierarchy + '%'
				)
			AND t.IdAccountGroup = @IdAccountGroup
			AND (
				@ChildRole IS NULL
				OR R.IdRole IS NOT NULL
				)
			AND t.Active = 'Y'
		)
	INSERT INTO @Teams
	SELECT IdTeam
		,[Name]
		,[Description]
		,ROW_NUMBER() OVER (
			ORDER BY CASE 
					WHEN @OrderAscending = 1
						THEN CASE 
								WHEN @OrderBy = 'Name'
									THEN [Name]
								ELSE CAST(IdTeam AS VARCHAR)
								END
					END ASC
				,CASE 
					WHEN @OrderAscending = 0
						THEN CASE 
								WHEN @OrderBy = 'Name'
									THEN [Name]
								ELSE CAST(IdTeam AS VARCHAR)
								END
					END DESC
			) AS RowNumber
	FROM CTEResults
	WHERE 1 = CASE 
			WHEN ISNULL(@SearchTerm, '') = ''
				THEN 1
			WHEN [Name] LIKE '%' + @SearchTerm + '%'
				THEN 1
			ELSE 0
			END

	SELECT IdTeam
		,[Name]
		,[Description]
	FROM @Teams
	WHERE RowNumber BETWEEN @RecordsFrom
			AND @RecordsTo
	ORDER BY RowNumber;

	SELECT ISNULL(MAX(RowNumber), 0) AS TotalResults
	FROM @Teams
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAgentTeams
	TO [crm]