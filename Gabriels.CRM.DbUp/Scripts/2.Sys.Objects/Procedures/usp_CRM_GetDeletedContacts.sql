SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetDeletedContacts] @IdAppUserContext INT
	,@IdAgent VARCHAR(50) = NULL
    ,@StartDateModified DATETIME
    ,@EndDateModified DATETIME = NULL
AS
BEGIN
	DECLARE @IdAccountGroup INT

	SELECT @IdAccountGroup = IdAccountGroup
	FROM vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT c.IdAgent
		,c.IdAccount
		,c.IdAccountGroup
		,c.IdContact
		,ISNULL(c.Firstname, '') + ' ' + ISNULL(c.LastName, '') AS Name
		,'' AS ContactEmail
		,'' AS Phone
		,c.Active
		,CONVERT(VARCHAR, c.DateCreated, 20) AS DateCreated
		,ISNULL(c.DateModified, '') AS DateModified
	FROM dbo.Contact c WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts auc WITH (NOLOCK) ON c.IdAccount = auc.IdAccount
		AND (auc.IdAgent = c.IdAgent AND auc.RecordType = 2)
	WHERE c.Active = 0
		AND auc.DefaultContext = 1
		AND auc.IdAccountGroup = @IdAccountGroup
		AND (@IdAgent IS NULL OR c.IdAgent = @IdAgent)
		AND (c.DateModified is NULL OR c.DateModified = '' OR @StartDateModified < c.DateModified)
		AND (c.DateModified is NULL OR c.DateModified = '' OR @EndDateModified is NULL OR @EndDateModified < c.DateModified)
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_GetDeletedContacts]
	TO [crm]
GO