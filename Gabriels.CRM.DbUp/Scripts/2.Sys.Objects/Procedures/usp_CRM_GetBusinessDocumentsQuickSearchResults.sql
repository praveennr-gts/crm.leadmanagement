SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetBusinessDocumentsQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetBusinessDocumentsQuickSearchResults
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetBusinessDocumentsQuickSearchResults] ---3,'irina',50
	@IdAppUserContext INT
	,@SearchTerm VARCHAR(30)
	,@ResultCount INT = 5
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)
		,@AccountHierarchy NVARCHAR(200)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN Recordtype = 2
				THEN IdAgent
			ELSE NULL
			END
		,@AccountHierarchy = AccountHierarchy	
	FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT TOP (@ResultCount) f.FileName AS Title
		,'' AS Subtitle
		,f.IdFile AS Id
	FROM File_Public f WITH (NOLOCK)
	WHERE f.IdAccountGroup = @IdAccountGroup
		AND (
			f.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR f.AccountHierarchy LIKE @AccountHierarchy+'%'
			)
		AND f.IdAgent = ISNULL(@IdAgent, f.IdAgent)
		AND f.FileName LIKE '%' + @SearchTerm + '%'
		AND Active = 'Y'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetBusinessDocumentsQuickSearchResults
	TO [crm]