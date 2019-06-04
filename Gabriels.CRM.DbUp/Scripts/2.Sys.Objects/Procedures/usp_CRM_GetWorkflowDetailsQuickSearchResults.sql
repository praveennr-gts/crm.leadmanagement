SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetWorkflowDetailsQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetWorkflowDetailsQuickSearchResults
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetWorkflowDetailsQuickSearchResults] ---3,'irina',50
	@IdAppUser INT
	,@SearchTerm VARCHAR(30)
	,@ResultCount INT = 5
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN Recordtype = 2
				THEN IdRecord
			ELSE NULL
			END
	FROM AppUser WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser

	SELECT TOP (@ResultCount) a.NAME AS Title
		,a.Description AS Subtitle
		,a.IdDripMarketingWorkflow AS Id
	FROM DripMarketingWorkflow a WITH (NOLOCK)
	WHERE (
			(
				(
					IdAccount = @IdAccount
					OR IdAccount = 0
					)
				AND IdAccountGroup = @IdAccountGroup
				AND (
					IdAgent = @IdAgent
					OR IdAgent = ''
					)
				)
			OR (
				IdAccount = 0
				AND IdAccountGroup = 0
				)
			)
		AND Active = 'Y'
		AND (
			a.NAME LIKE '%' + @SearchTerm + '%'
			OR a.Description LIKE '%' + @SearchTerm + '%'
			)
END

GRANT EXEC
	ON [dbo].usp_CRM_GetWorkflowDetailsQuickSearchResults
	TO [crm]