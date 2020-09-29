SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GetEmailSubjectInvalidTerms') IS NOT NULL
	DROP PROCEDURE usp_GetEmailSubjectInvalidTerms
GO

CREATE PROCEDURE [dbo].[usp_GetEmailSubjectInvalidTerms] 
	@IdAppUserContext INT
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@AccountHierarchy NVARCHAR(200)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.vw_AppUser_AppUserContexts	
	WHERE IdAppUserContext = @IdAppUserContext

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