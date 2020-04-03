SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GetEmailSubjectInvalidTerms') IS NOT NULL
	DROP PROCEDURE usp_GetEmailSubjectInvalidTerms
GO

CREATE PROCEDURE usp_GetEmailSubjectInvalidTerms @IdAppUserContext INT
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@AccountHierarchy NVARCHAR(200)

	SELECT @IdAccountGroup = b.IdAccountGroup
		,@IdAccount = b.IdAccount
		,@AccountHierarchy = b.AccountHierarchy
	FROM AppUser_Contexts a
	INNER JOIN AppUser b ON a.IdAppUser = b.IdAppUser
	WHERE a.IdAppUserContext = @IdAppUserContext

	SELECT Term
	FROM Configuration_EmailSubjectInvalidTerms
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			OR @AccountHierarchy LIKE IdAccountHierarchy + '%'
			)
END


GO

GRANT EXEC
	ON [dbo].usp_GetEmailSubjectInvalidTerms
	TO [crm]