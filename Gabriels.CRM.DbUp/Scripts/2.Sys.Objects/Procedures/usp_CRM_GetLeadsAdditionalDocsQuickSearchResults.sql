SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetLeadsAdditionalDocsQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetLeadsAdditionalDocsQuickSearchResults
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetLeadsAdditionalDocsQuickSearchResults] @IdAppUserContext INT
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

	SELECT TOP (@ResultCount) ISNULL(a.FirstName, '') + ' ' + ISNULL(a.LastName, '') AS Title
		,'Document:' + fp.FileName AS Subtitle
		,a.IdContact AS Id
	FROM GTS_CustomerDocument gt WITH (NOLOCK)
	INNER JOIN Lead l ON gt.Idlead = l.IdLead
	INNER JOIN File_Protected fp ON gt.IdFile = fp.IdFile
		AND fp.Active = 'Y'
	INNER JOIN Contact a ON a.Idcontact = l.IdContact
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
		AND fp.[FileName] LIKE '%' + @SearchTerm + '%'
		AND fp.Active = 'Y'
		AND a.Active = 1
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetLeadsAdditionalDocsQuickSearchResults
	TO [crm]