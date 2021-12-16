SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--EXEC [usp_CRM_GetTemplateById]  @IdTemplate = 608,  @IdAppUserContext = 10020

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetTemplateById] @IdTemplate INT
	,@IdAppUserContext INT
AS
BEGIN
	DECLARE @IdWebsite INT
		,@IdAppUser INT
		,@IdAgent VARCHAR(50)
		,@IdAccountGroup INT
		,@IdAccount INT
		,@IdRole INT
		,@IdRegion INT
		,@AccountHierarchy NVARCHAR(300)
		,@DefaultContext BIT = 1

	SELECT @IdWebsite = c.IdWebsite
		,@IdAppUser = a.IdAppUser
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN a.IdAgent
			ELSE NULL
			END
		,@IdAccountGroup = a.IdAccountGroup
		,@IdAccount = a.IdAccount
		,@AccountHierarchy = a.AccountHierarchy
		,@DefaultContext = IsDefault
	FROM dbo.AppUser_Contexts a WITH (NOLOCK)
	INNER JOIN dbo.Cache_ParentAccounts c WITH (NOLOCK) ON a.IdAccountGroup = c.IdAccountGroup
		AND a.IdAccount = c.IdAccount
	WHERE a.IdAppUserContext = @IdAppUserContext

	SELECT @IdRole = IdRole
	FROM AppUser_Context_Roles
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdRegion = IdRegion
	FROM Regions
	WHERE RegionIdWebsite = @IdWebsite

	SELECT a.*
	FROM Templates a WITH (NOLOCK)
	INNER JOIN Templates_TemplateTags b WITH (NOLOCK) ON a.IdTemplate = b.IdTemplate
	LEFT JOIN (
		SELECT IdTemplate
			,IdAppUser
			,ROW_NUMBER() OVER (
				PARTITION BY IdTemplate ORDER BY CASE 
						WHEN IdAppUser = @IdAppUser
							THEN 1
						ELSE 2
						END
				) AS RowNo
		FROM Template_Users
		) c ON a.IdTemplate = b.IdTemplate
		AND c.RowNo = 1
	LEFT JOIN TemplateShare ETS WITH (NOLOCK) ON a.IdTemplate = ETS.IdTemplate
	LEFT JOIN RegionAccountsLink RAL WITH (NOLOCK) ON RAL.IdRegion = ETS.IdRegion
	LEFT JOIN Cache_ParentAccounts CPA WITH (NOLOCK) ON RAL.IdAccountGroup = CPA.IdAccountGroup
		AND RAL.IdAccount = CPA.IdAccount
	WHERE a.IdTemplate = @IdTemplate
		AND (
			(
				(
					a.IdAccount = @IdAccount
					OR a.IdAccount = 0
					OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
					OR @AccountHierarchy LIKE a.AccountHierarchy + '%'
					OR (
						1 = CASE 
							WHEN ISNULL(ETS.IdAccount, '') <> ''
								AND ISNULL(ETS.IdRole, '') <> ''
								AND ISNULL(ETS.IdRegion, '') <> ''
								AND ETS.IdAccount = @IdAccount
								AND ETS.IdRole = @IdRole
								THEN 1
							WHEN ISNULL(ETS.IdAccount, '') <> ''
								AND ISNULL(ETS.IdRole, '') <> ''
								AND ISNULL(ETS.IdRegion, '') = ''
								AND ETS.IdAccount = @IdAccount
								AND ETS.IdRole = @IdRole
								THEN 1
							WHEN ISNULL(ETS.IdAccount, '') <> ''
								AND ISNULL(ETS.IdRole, '') = ''
								AND ISNULL(ETS.IdRegion, '') <> ''
								AND ETS.IdAccount = @IdAccount
								THEN 1
							WHEN ISNULL(ETS.IdAccount, '') = ''
								AND ISNULL(ETS.IdRole, '') <> ''
								AND ISNULL(ETS.IdRegion, '') <> ''
								AND ETS.IdRole = @IdRole
								AND @AccountHierarchy LIKE CPA.AccountHierarchy + '%'
								THEN 1
							WHEN ISNULL(ETS.IdAccount, '') = ''
								AND ISNULL(ETS.IdRole, '') <> ''
								AND ISNULL(ETS.IdRegion, '') = ''
								AND ETS.IdRole = @IdRole
								THEN 1
							WHEN ISNULL(ETS.IdAccount, '') <> ''
								AND ISNULL(ETS.IdRole, '') = ''
								AND ISNULL(ETS.IdRegion, '') = ''
								AND ETS.IdAccount = @IdAccount
								THEN 1
							WHEN ISNULL(ETS.IdAccount, '') = ''
								AND ISNULL(ETS.IdRole, '') = ''
								AND ISNULL(ETS.IdRegion, '') <> ''
								AND @AccountHierarchy LIKE CPA.AccountHierarchy + '%'
								THEN 1
							ELSE 0
							END
						)
					OR c.IdAppUser = @IdAppUser
					)
				AND a.IdAccountGroup = @IdAccountGroup
				AND (
					b.IdTemplateTag NOT IN (
						3
						,4
						)
					OR (
						b.IdTemplateTag IN (
							3
							,4
							)
						AND (
							a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
							OR IdAgent = ''
							OR c.IdAppUser = @IdAppUser
							OR CreatedBy = @IdAppUser
							OR IsShared = 1
							OR ETS.IdTemplate = a.IdTemplate
							OR (
								c.IdAppUser = @IdAppUser
								AND @DefaultContext = 1
								)
							)
						)
					)
				)
			OR (
				a.IdAccount = 0
				AND a.IdAccountGroup = 0
				)
			OR a.CreatedBy = @IdAppUser
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetTemplateById
	TO [crm]