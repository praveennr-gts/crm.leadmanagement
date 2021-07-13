SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetContactsNotes') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactsNotes
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetContactsNotes] @IdContact INT
	,@RecordsFrom INT = 0
	,@RecordsTo INT = NULL
	,@IdAppUserContext INT
AS
BEGIN
	DECLARE @MaxAllowedRecords INT = 100, @IdAppuser INT, @AppuserName VARCHAR(300)

	SET @RecordsTo = ISNULL(@RecordsTo, @RecordsFrom + @MaxAllowedRecords - 1)
	SET @IdAppuser  = (SELECT IdAppuser FROM AppUser_Contexts WHERE IdAppUserContext = @IdAppUserContext)
	SET @AppuserName = (SELECT TOP 1 FirstName + ' ' + LastName FROM vw_AppUser_AppUserContexts WHERE IdAppuser = @IdAppuser)

	SELECT a.IdContactNote
		,a.Note
		,a.DateCreated
		,a.IdUser
		,COALESCE(b.FirstName + ' ' + b.LastName,@AppuserName,'') AS CreatedBy
		,ROW_NUMBER() OVER (
			ORDER BY IdContactNote DESC
			) AS RowNumber
	INTO #Results
	FROM Contact_Note a
	LEFT JOIN AppUser b ON a.IdUser = b.IdAppUser
	LEFT JOIN Contact_Users c ON a.IdContact=c.IdContact AND c.SharedIdAppUser= @IdAppUser
	WHERE a.IdContact = @IdContact
		AND (
			a.IdUser = @IdAppUser
			OR dbo.udf_IsUserAuthorized(@IdAppUser, 'view-all-notes') = 1
			OR ISNULL(a.IdUser, '') = ''
			OR c.IdContact IS NOT NULL
			)

	SELECT IdContactNote
		,Note
		,DateCreated
		,IdUser
		,CreatedBy
	FROM #Results WITH (NOLOCK)
	WHERE RowNumber BETWEEN @RecordsFrom
			AND @RecordsTo
	ORDER BY RowNumber

	SELECT COUNT(*) AS TotalResults
	FROM #Results
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetContactsNotes
	TO [crm]