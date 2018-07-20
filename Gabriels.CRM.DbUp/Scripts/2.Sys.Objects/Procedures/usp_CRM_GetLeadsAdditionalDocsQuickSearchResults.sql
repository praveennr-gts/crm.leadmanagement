SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetLeadsAdditionalDocsQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetLeadsAdditionalDocsQuickSearchResults
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetLeadsAdditionalDocsQuickSearchResults] @IdAppUser INT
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
	FROM AppUser
	WHERE IdAppUser = @IdAppUser

	SELECT TOP (@ResultCount) a.NAME + '(' + ISNULL(b.Email, '') + ')</br>Document: ' + fp.FileName AS Title
		,'' AS Subtitle
		,a.IdContact AS Id
	FROM GTS_CustomerDocument gt
	INNER JOIN Lead l ON gt.Idlead = l.IdLead
	INNER JOIN File_Protected fp ON gt.IdFile = fp.IdFile
		AND fp.Active = 'Y'
	INNER JOIN Contact a ON a.Idcontact = l.IdContact
	LEFT JOIN ContactEmails b ON a.Idcontact = b.IdContact
		AND b.[Primary] = 1
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccount
			OR @IdAccount = 0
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